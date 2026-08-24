using Bi.Sss.Modernisasi.Library.Model.Messages.Response;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

public static class RepositoryPagedExtensions
{
    public static async Task<PagedResponse<TEntity>> GetPagedAsync<TEntity>(
        this IQueryable<TEntity> query,
        Expression<Func<TEntity, bool>>? filter = null,
        int pageNumber = 1,
        int pageSize = 10,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null) where TEntity : class
    {
        // 1. Mencegah error paging
        pageNumber = pageNumber < 1 ? 1 : pageNumber;
        pageSize = pageSize < 1 ? 10 : pageSize;

        // 2. Terapkan Filter di awal (Membentuk SQL WHERE)
        if (filter != null)
        {
            query = query.Where(filter);
        }

        // 3. Matikan Tracking EF Core secara internal jika query mendukungnya (Membuat GET 2x Lebih Cepat)
        if (query is DbSet<TEntity> || query.Provider is System.Linq.IQueryProvider)
        {
            query = query.AsNoTracking();
        }

        // 4. Hitung Total Data yang SUDAH TER-FILTER (SQL SELECT COUNT(*) WHERE ...)
        var totalRecords = await query.CountAsync();

        // 5. Terapkan Sorting
        if (orderBy != null)
        {
            query = orderBy(query);
        }

        // 6. Ambil data halaman saja (SQL OFFSET ... FETCH NEXT ...)
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResponse<TEntity>(
            items: items,
            totalRecords: totalRecords,
            pageNumber: pageNumber,
            pageSize: pageSize
        );
    }

}
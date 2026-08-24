using Bi.Sss.Modernisasi.EFRepository.Extensions;
using Bi.Sss.Modernisasi.Library.Model.Messages.Request;
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Common;


namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Extensions
{
    public static class PagedRequestSortHelper
    {
        #region Methods

        public static IQueryable<TEntity> NormalizeAndApplyDefaultCreatedDateSort<TEntity, TDto>(
            IQueryable<TEntity> query,
            PagedRequest request,
            IReadOnlyDictionary<string, string>? aliases = null)
            where TEntity : BaseEntity
        {
            IQueryableExtensions.NormalizeSortBy<TDto>(request, aliases);

            return ApplyDefaultCreatedDateSort(query, request);
        }

        public static IQueryable<TEntity> ApplyDefaultCreatedDateSort<TEntity>(
            IQueryable<TEntity> query,
            PagedRequest request)
            where TEntity : BaseEntity
        {
            if (request == null)
                return query;

            if (!string.IsNullOrWhiteSpace(request.SortBy) &&
                !string.Equals(request.SortBy, nameof(BaseEntity.CreatedDate), StringComparison.OrdinalIgnoreCase))
                return query;

            query = request.Descending || string.Equals(request.SortDir, "desc", StringComparison.OrdinalIgnoreCase)
                ? query.OrderBy(x => x.CreatedDate == null ? 1 : 0).ThenByDescending(x => x.CreatedDate)
                : query.OrderBy(x => x.CreatedDate == null ? 1 : 0).ThenBy(x => x.CreatedDate);

            request.SortBy = null;

            return query;
        }

        #endregion
    }
}

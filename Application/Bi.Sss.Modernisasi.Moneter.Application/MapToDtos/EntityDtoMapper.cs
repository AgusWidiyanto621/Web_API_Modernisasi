using Bi.Sss.Modernisasi.Library.Mappers;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Administration.Request.Menu;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Administration.Response.Departemen;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Administration.Response.Menu;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Moneter.Response;
using Bi.Sss.Modernisasi.Moneter.Domain.Entities;
using Bi.Sss.Modernisasi.Moneter.Infrastructure;

namespace Bi.Sss.Modernisasi.Moneter.Application.MapToDtos
{
    public static class EntityDtoMapper
    {
        private static readonly ISimpleMapper _mapper = new SimpleMapper();

        public static TTarget Map<TSource, TTarget>(TSource source) where TTarget : new()
        {
            return _mapper.Map<TSource, TTarget>(source);
        }

        public static List<TTarget> MapList<TSource, TTarget>(IEnumerable<TSource> source) where TTarget : new()
        {
            return _mapper.MapList<TSource, TTarget>(source);
        }

 
    }
}

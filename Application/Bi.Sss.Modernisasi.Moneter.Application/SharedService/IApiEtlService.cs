using System;
using System.Collections.Generic;
using System.Text;

namespace Bi.Sss.Modernisasi.Moneter.Application.SharedService
{
    public interface IApiEtlService
    {
        Task<TResponse?> PostEtlAsync<TRequest, TResponse>(
            string url,
            TRequest request);
    }
}

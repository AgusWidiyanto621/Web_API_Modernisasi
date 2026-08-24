using System;
using System.Collections.Generic;
using System.Text;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Extensions
{
    public static class SearchPatternHelper
    {
        #region Methods
        public static string ToContainsLikePattern(string search)
        {
            return $"%{search.Trim().ToLower()}%";
        }
        #endregion
    }
}

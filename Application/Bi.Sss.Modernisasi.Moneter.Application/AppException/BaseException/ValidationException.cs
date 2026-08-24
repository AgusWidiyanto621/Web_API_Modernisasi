namespace Bi.Sss.Modernisasi.Moneter.Application.AppException.BaseException
{
    public class ValidationException : GlobalException
    {
        public override int StatusCode => 400;
        public Dictionary<string, string[]> Errors { get; }

        public ValidationException(Dictionary<string, string[]> errors)
            : base("Terjadi kesalahan validasi")
        {
            Errors = errors;
        }

        public ValidationException(string field, string message)
            : base("Validasi gagal")
        {
            Errors = new Dictionary<string, string[]>
            {
                { field, new[] { message } }
            };
        }
    }
}

namespace PracticaProgramada01BLL.Dtos
{
    public class CustomResponse<T>
    {
        public bool EsError { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public T? Data { get; set; }

        public static CustomResponse<T> Error(string mensaje)
            => new() { EsError = true, Mensaje = mensaje };

        public static CustomResponse<T> Ok(T? data = default)
            => new() { Data = data };
    }
}

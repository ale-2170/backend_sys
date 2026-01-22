namespace backend_sys.DTOs
{
    public class SystemLoginRespond
    {
        public string token { get; set; }
        public string name { get; set; }
        public bool? IsAdmin { get; set; }
        public DateTime expiracion { get; set; }
    }
}

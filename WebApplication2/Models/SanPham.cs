namespace WebApplication2.Models
{
    public class SanPham
    {
        public int Id { get; set; }
        public string? San { get; set; }
        public string? TenSanPham { get; set; }
        public string? HinhAnh { get; set; }
        public string? PhanTramGiam { get; set; }
        public string? GiaMoi { get; set; }
        public string? GiaCu { get; set; }
        public string? LinkAffiliate { get; set; }
        public int LuotClick { get; set; } = 0;
    }
}

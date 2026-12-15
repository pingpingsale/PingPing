namespace WebApplication2.Models
{
    public class Deal
    {
        public int Id { get; set; }
        public string? San { get; set; }
        public string? TieuDe { get; set; }
        public string? MoTa { get; set; }
        public string? MaGiamGia { get; set; }
        public string? LinkAffiliate { get; set; }
        public int LuotClick { get; set; } = 0;
    }
}
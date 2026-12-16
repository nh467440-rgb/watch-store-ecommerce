namespace webBanHang.Models.ViewModels
{
    public class RevenueViewModel
    {
        public DateTime Ngay { get; set; }
        public int SoDon { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class RevenueSummary
    {
        public decimal TongDoanhThu { get; set; }
    }

    public class RevenueToday
    {
        public decimal DoanhThuHomNay { get; set; }
    }
}
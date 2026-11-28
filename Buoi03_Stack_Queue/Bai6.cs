using System;
using System.Collections.Generic;
using System.Text;
class KhachHang
{
    public int SoThuTu { get; set; }
    public string HoTen { get; set; }
    public string LoaiDichVu { get; set; }
    public DateTime ThoiGianDen { get; set; }
    public KhachHang(int stt, string hoTen, string dichVu)
    {
        SoThuTu = stt;
        HoTen = hoTen;
        LoaiDichVu = dichVu;
        ThoiGianDen = DateTime.Now;
    }
}
class Bai6_NganHang
{
    static Queue<KhachHang> hangDoiKH = new Queue<KhachHang>();
    static int demSTT = 1;
    static void KhachDen(string ten, string dichVu)
    {
        KhachHang kh = new KhachHang(demSTT++, ten, dichVu);
        hangDoiKH.Enqueue(kh);
        Console.WriteLine($"[+] Khách hàng {kh.HoTen} (STT: {kh.SoThuTu}) đăng ký '{kh.LoaiDichVu}' lúc {kh.ThoiGianDen:HH:mm:ss}");
    }
    static void PhucVuKhach()
    {
        if (hangDoiKH.Count == 0)
        {
            Console.WriteLine("[!] Hàng đợi trống.");
            return;
        }
        KhachHang kh = hangDoiKH.Dequeue();
        Console.WriteLine($"[->] Mời số {kh.SoThuTu} - {kh.HoTen} đến quầy thực hiện: {kh.LoaiDichVu}");
    }
    static void HienThiTrangThai()
    {
        Console.WriteLine($"--- Số khách đang chờ: {hangDoiKH.Count} ---");
        foreach (var kh in hangDoiKH)
        {
            Console.WriteLine($"   STT {kh.SoThuTu}: {kh.HoTen} ({kh.LoaiDichVu})");
        }
    }
    static void Main()
    {
        KhachDen("Nguyễn Văn An", "Mở tài khoản");
        KhachDen("Trần Thị Bình", "Gửi tiết kiệm");
        KhachDen("Lê Hoàng Cường", "Chuyển tiền");
        HienThiTrangThai();
        PhucVuKhach();
        PhucVuKhach();
        HienThiTrangThai();
    }
}
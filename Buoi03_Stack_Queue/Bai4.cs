using System;
using System.Collections.Generic;
using System.Text;
class YeuCauIn
{
    public int MaLenh { get; set; }
    public string TenTaiLieu { get; set; }
    public int SoTrang { get; set; }

    public YeuCauIn(int ma, string ten, int soTrang)
    {
        MaLenh = ma;
        TenTaiLieu = ten;
        SoTrang = soTrang;
    }
}
class Bai4_HeThongIn
{
    static void Main()
    {
        Queue<YeuCauIn> hangDoiIn = new Queue<YeuCauIn>();

        hangDoiIn.Enqueue(new YeuCauIn(1, "BaoCao_CTDL.pdf", 15));
        hangDoiIn.Enqueue(new YeuCauIn(2, "DeCuong_OnTap.docx", 8));
        hangDoiIn.Enqueue(new YeuCauIn(3, "HoaDon.xlsx", 2));

        Console.WriteLine("=== BẮT ĐẦU IN TÀI LIỆU ===");
        while (hangDoiIn.Count > 0)
        {
            YeuCauIn lenh = hangDoiIn.Dequeue();
            Console.WriteLine($"Đang in lệnh #{lenh.MaLenh}: {lenh.TenTaiLieu} ({lenh.SoTrang} trang)");
        }
    }
}
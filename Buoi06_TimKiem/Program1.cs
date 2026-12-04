using System;
using System.Collections.Generic;

namespace QuanLyDanhBa
{
    public class NguoiDung
    {
        public string Ten;
        public string SoDienThoai;

        public NguoiDung(string ten, string soDienThoai)
        {
            Ten = ten;
            SoDienThoai = soDienThoai;
        }

        public void HienThi()
        {
            Console.WriteLine($"Tên: {Ten,-15} | SĐT: {SoDienThoai}");
        }
    }

    class Program
    {
        public static void HienThiDanhSach(List<NguoiDung> danhBa)
        {
            if (danhBa.Count == 0)
            {
                Console.WriteLine("Danh bạ trống.");
                return;
            }
            foreach (var nd in danhBa)
            {
                nd.HienThi();
            }
        }

        public static int TimKiemTuanTu(List<NguoiDung> danhBa, string tuKhoa)
        {
            for (int i = 0; i < danhBa.Count; i++)
            {
                if (danhBa[i].Ten.Equals(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                    danhBa[i].SoDienThoai == tuKhoa)
                {
                    return i;
                }
            }
            return -1;
        }

        public static void SapXepTheoTen(List<NguoiDung> danhBa)
        {
            danhBa.Sort((a, b) => string.Compare(a.Ten, b.Ten, StringComparison.OrdinalIgnoreCase));
        }

        public static int TimKiemNhiPhanTheoTen(List<NguoiDung> danhBa, string tenCanTim)
        {
            int trai = 0;
            int phai = danhBa.Count - 1;

            while (trai <= phai)
            {
                int giua = (trai + phai) / 2;
                int soSanh = string.Compare(danhBa[giua].Ten, tenCanTim, StringComparison.OrdinalIgnoreCase);

                if (soSanh == 0) return giua;
                if (soSanh < 0) trai = giua + 1;
                else phai = giua - 1;
            }
            return -1;
        }

        public static void ThemNguoiDung(List<NguoiDung> danhBa, string ten, string sdt)
        {
            danhBa.Add(new NguoiDung(ten, sdt));
        }

        public static bool XoaNguoiDungTheoTen(List<NguoiDung> danhBa, string ten)
        {
            int viTri = TimKiemTuanTu(danhBa, ten);
            if (viTri != -1)
            {
                danhBa.RemoveAt(viTri);
                return true;
            }
            return false;
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            List<NguoiDung> danhBa = new List<NguoiDung>();
            ThemNguoiDung(danhBa, "Minh", "0901234567");
            ThemNguoiDung(danhBa, "An", "0912345678");
            ThemNguoiDung(danhBa, "Lan", "0987654321");
            ThemNguoiDung(danhBa, "Bình", "0933445566");

            Console.WriteLine("=== DANH BẠ BAN ĐẦU ===");
            HienThiDanhSach(danhBa);

            Console.WriteLine("\n=== TÌM KIẾM TUẦN TỰ (0987654321) ===");
            int kqTuanTu = TimKiemTuanTu(danhBa, "0987654321");
            if (kqTuanTu != -1) danhBa[kqTuanTu].HienThi();
            else Console.WriteLine("Không tìm thấy.");

            Console.WriteLine("\n=== DANH BẠ SAU KHI SẮP XẾP THEO TÊN ===");
            SapXepTheoTen(danhBa);
            HienThiDanhSach(danhBa);

            Console.WriteLine("\n=== TÌM KIẾM NHỊ PHÂN (Minh) ===");
            int kqNhiPhan = TimKiemNhiPhanTheoTen(danhBa, "Minh");
            if (kqNhiPhan != -1) danhBa[kqNhiPhan].HienThi();
            else Console.WriteLine("Không tìm thấy.");

            Console.WriteLine("\n=== XÓA 'An' VÀ HIỂN THỊ LẠI ===");
            XoaNguoiDungTheoTen(danhBa, "An");
            HienThiDanhSach(danhBa);
        }
    }
}
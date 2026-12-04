using System;

namespace QuanLySinhVienBST
{
    public class SinhVien
    {
        public string MaSV;
        public string TenSV;
        public double DiemTB;

        public SinhVien(string maSV, string tenSV, double diemTB)
        {
            MaSV = maSV;
            TenSV = tenSV;
            DiemTB = diemTB;
        }
    }

    public class NutCay
    {
        public SinhVien DuLieu;
        public NutCay Trai;
        public NutCay Phai;

        public NutCay(SinhVien sv)
        {
            DuLieu = sv;
            Trai = null;
            Phai = null;
        }
    }

    class Program
    {
        public static NutCay ThemSinhVien(NutCay goc, SinhVien sv)
        {
            if (goc == null)
            {
                return new NutCay(sv);
            }

            int soSanh = string.Compare(sv.MaSV, goc.DuLieu.MaSV, StringComparison.OrdinalIgnoreCase);
            if (soSanh < 0)
            {
                goc.Trai = ThemSinhVien(goc.Trai, sv);
            }
            else if (soSanh > 0)
            {
                goc.Phai = ThemSinhVien(goc.Phai, sv);
            }

            return goc;
        }

        public static NutCay TimKiemSinhVien(NutCay goc, string maSV)
        {
            if (goc == null) return null;

            int soSanh = string.Compare(maSV, goc.DuLieu.MaSV, StringComparison.OrdinalIgnoreCase);
            if (soSanh == 0) return goc;
            if (soSanh < 0) return TimKiemSinhVien(goc.Trai, maSV);
            return TimKiemSinhVien(goc.Phai, maSV);
        }

        public static NutCay TimNutNhoNhat(NutCay goc)
        {
            NutCay hienTai = goc;
            while (hienTai != null && hienTai.Trai != null)
            {
                hienTai = hienTai.Trai;
            }
            return hienTai;
        }

        public static NutCay XoaSinhVien(NutCay goc, string maSV)
        {
            if (goc == null) return null;

            int soSanh = string.Compare(maSV, goc.DuLieu.MaSV, StringComparison.OrdinalIgnoreCase);
            if (soSanh < 0)
            {
                goc.Trai = XoaSinhVien(goc.Trai, maSV);
            }
            else if (soSanh > 0)
            {
                goc.Phai = XoaSinhVien(goc.Phai, maSV);
            }
            else
            {
                if (goc.Trai == null) return goc.Phai;
                if (goc.Phai == null) return goc.Trai;

                NutCay nutTheMang = TimNutNhoNhat(goc.Phai);
                goc.DuLieu = nutTheMang.DuLieu;
                goc.Phai = XoaSinhVien(goc.Phai, nutTheMang.DuLieu.MaSV);
            }

            return goc;
        }

        public static void HienThiTangDan(NutCay goc)
        {
            if (goc == null) return;
            HienThiTangDan(goc.Trai);
            Console.WriteLine($"Mã SV: {goc.DuLieu.MaSV,-8} | Họ tên: {goc.DuLieu.TenSV,-18} | Điểm TB: {goc.DuLieu.DiemTB}");
            HienThiTangDan(goc.Phai);
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            NutCay goc = null;
            goc = ThemSinhVien(goc, new SinhVien("SV03", "Nguyễn Văn C", 8.2));
            goc = ThemSinhVien(goc, new SinhVien("SV01", "Trần Thị A", 7.5));
            goc = ThemSinhVien(goc, new SinhVien("SV04", "Lê Văn D", 9.0));
            goc = ThemSinhVien(goc, new SinhVien("SV02", "Phạm Thị B", 6.8));

            Console.WriteLine("=== DANH SÁCH SINH VIÊN (TĂNG DẦN THEO MÃ SV) ===");
            HienThiTangDan(goc);

            Console.WriteLine("\n=== TÌM KIẾM SINH VIÊN MÃ 'SV02' ===");
            NutCay timThay = TimKiemSinhVien(goc, "SV02");
            if (timThay != null)
            {
                Console.WriteLine($"Tìm thấy: {timThay.DuLieu.MaSV} - {timThay.DuLieu.TenSV} - Điểm: {timThay.DuLieu.DiemTB}");
            }
            else
            {
                Console.WriteLine("Không tìm thấy sinh viên.");
            }

            Console.WriteLine("\n=== XÓA SINH VIÊN 'SV03' VÀ HIỂN THỊ LẠI ===");
            goc = XoaSinhVien(goc, "SV03");
            HienThiTangDan(goc);
        }
    }
}

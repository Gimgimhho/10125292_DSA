using System;
using System.Text;
namespace BaiTapSapXepSinhVien
{
    public class SinhVien
    {
        public string MaSV;
        public string HoTen;
        public double DiemMon1;
        public double DiemMon2;
        public double DiemMon3;
        public SinhVien(string maSV, string hoTen, double m1, double m2, double m3)
        {
            MaSV = maSV;
            HoTen = hoTen;
            DiemMon1 = m1;
            DiemMon2 = m2;
            DiemMon3 = m3;
        }
        public double TinhDiemTrungBinh()
        {
            return (DiemMon1 + DiemMon2 + DiemMon3) / 3.0;
        }
        public void HienThi()
        {
            Console.WriteLine($"Mã: {MaSV,-6} | Họ tên: {HoTen,-18} | M1: {DiemMon1,-4} | M2: {DiemMon2,-4} | M3: {DiemMon3,-4} | ĐTB: {TinhDiemTrungBinh():F2}");
        }
    }
    class Program
    {
        public static void HienThiDanhSach(SinhVien[] ds)
        {
            foreach (var sv in ds)
            {
                sv.HienThi();
            }
        }
        public static void Bai1_SapXepTheoDiemTBGiamDan(SinhVien[] ds)
        {
            int n = ds.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int viTriMax = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (ds[j].TinhDiemTrungBinh() > ds[viTriMax].TinhDiemTrungBinh())
                    {
                        viTriMax = j;
                    }
                }
                if (viTriMax != i)
                {
                    SinhVien tam = ds[i];
                    ds[i] = ds[viTriMax];
                    ds[viTriMax] = tam;
                }
            }
        }
        public static void Bai2_SapXepTheoHoTenTangDan(SinhVien[] ds)
        {
            int n = ds.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (ds[j].HoTen.CompareTo(ds[j + 1].HoTen) > 0)
                    {
                        SinhVien tam = ds[j];
                        ds[j] = ds[j + 1];
                        ds[j + 1] = tam;
                    }
                }
            }
        }
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            SinhVien[] danhSach = new SinhVien[]
            {
                new SinhVien("SV01", "Nguyễn Văn C", 7.5, 8.0, 7.0),
                new SinhVien("SV02", "Trần Thị A", 9.0, 8.5, 9.5),
                new SinhVien("SV03", "Lê Văn D", 6.0, 6.5, 7.0),
                new SinhVien("SV04", "Phạm Thị B", 8.0, 8.5, 8.0)
            };
            Console.WriteLine("=== DANH SÁCH SINH VIÊN BAN ĐẦU ===");
            HienThiDanhSach(danhSach);
            Console.WriteLine("\n=== BÀI 1: SẮP XẾP ĐIỂM TRUNG BÌNH TỪ CAO XUỐNG THẤP ===");
            Bai1_SapXepTheoDiemTBGiamDan(danhSach);
            HienThiDanhSach(danhSach);
            Console.WriteLine("\n=== BÀI 2: SẮP XẾP THEO HỌ TÊN (A -> Z) ===");
            Bai2_SapXepTheoHoTenTangDan(danhSach);
            HienThiDanhSach(danhSach);
        }
    }
}
using System;

namespace BaiTapCayNhiPhan
{
    public class Nut
    {
        public int DuLieu;
        public Nut Trai;
        public Nut Phai;

        public Nut(int duLieu)
        {
            DuLieu = duLieu;
            Trai = null;
            Phai = null;
        }
    }

    class Program
    {
        public static int Bai1_DemSoNut(Nut goc)
        {
            if (goc == null) return 0;
            return 1 + Bai1_DemSoNut(goc.Trai) + Bai1_DemSoNut(goc.Phai);
        }

        public static int Bai2_TinhTongGiaTri(Nut goc)
        {
            if (goc == null) return 0;
            return goc.DuLieu + Bai2_TinhTongGiaTri(goc.Trai) + Bai2_TinhTongGiaTri(goc.Phai);
        }

        public static void Bai3_HienThiTatCaNut(Nut goc)
        {
            if (goc == null) return;
            Console.Write(goc.DuLieu + " ");
            Bai3_HienThiTatCaNut(goc.Trai);
            Bai3_HienThiTatCaNut(goc.Phai);
        }

        public static void Bai4_HienThiNutChan(Nut goc)
        {
            if (goc == null) return;
            if (goc.DuLieu % 2 == 0)
            {
                Console.Write(goc.DuLieu + " ");
            }
            Bai4_HienThiNutChan(goc.Trai);
            Bai4_HienThiNutChan(goc.Phai);
        }

        public static int Bai5_DemSoNutChan(Nut goc)
        {
            if (goc == null) return 0;
            int dem = (goc.DuLieu % 2 == 0) ? 1 : 0;
            return dem + Bai5_DemSoNutChan(goc.Trai) + Bai5_DemSoNutChan(goc.Phai);
        }

        public static int Bai6_DemSoCon(Nut nut)
        {
            if (nut == null) return 0;
            int soCon = 0;
            if (nut.Trai != null) soCon++;
            if (nut.Phai != null) soCon++;
            return soCon;
        }

        public static void Bai7_HienThiCayConTrai(Nut goc)
        {
            if (goc == null || goc.Trai == null)
            {
                Console.Write("Cây con trái rỗng");
                return;
            }
            Bai3_HienThiTatCaNut(goc.Trai);
        }

        public static void Bai8_DuyetTienTu_NLR(Nut goc)
        {
            if (goc == null) return;
            Console.Write(goc.DuLieu + " ");
            Bai8_DuyetTienTu_NLR(goc.Trai);
            Bai8_DuyetTienTu_NLR(goc.Phai);
        }

        public static void Bai8_DuyetTrungTu_LNR(Nut goc)
        {
            if (goc == null) return;
            Bai8_DuyetTrungTu_LNR(goc.Trai);
            Console.Write(goc.DuLieu + " ");
            Bai8_DuyetTrungTu_LNR(goc.Phai);
        }

        public static void Bai8_DuyetHauTu_LRN(Nut goc)
        {
            if (goc == null) return;
            Bai8_DuyetHauTu_LRN(goc.Trai);
            Bai8_DuyetHauTu_LRN(goc.Phai);
            Console.Write(goc.DuLieu + " ");
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Nut goc = new Nut(10);
            goc.Trai = new Nut(4);
            goc.Phai = new Nut(7);
            goc.Trai.Trai = new Nut(2);
            goc.Trai.Phai = new Nut(5);
            goc.Phai.Phai = new Nut(8);

            Console.WriteLine("Bài 1 - Tổng số nút trên cây: " + Bai1_DemSoNut(goc));
            Console.WriteLine("Bài 2 - Tổng giá trị các nút: " + Bai2_TinhTongGiaTri(goc));

            Console.Write("Bài 3 - Giá trị các nút trên cây: ");
            Bai3_HienThiTatCaNut(goc);
            Console.WriteLine();

            Console.Write("Bài 4 - Các nút có giá trị chẵn: ");
            Bai4_HienThiNutChan(goc);
            Console.WriteLine();

            Console.WriteLine("Bài 5 - Số lượng nút có giá trị chẵn: " + Bai5_DemSoNutChan(goc));
            Console.WriteLine("Bài 6 - Số con của nút gốc (10): " + Bai6_DemSoCon(goc));
            Console.WriteLine("Bài 6 - Số con của nút (7): " + Bai6_DemSoCon(goc.Phai));

            Console.Write("Bài 7 - Các nút trên cây con trái: ");
            Bai7_HienThiCayConTrai(goc);
            Console.WriteLine();

            Console.WriteLine("Bài 8 - Duyệt cây theo 3 thứ tự:");
            Console.Write("  + Tiền tự (NLR): ");
            Bai8_DuyetTienTu_NLR(goc);
            Console.WriteLine();

            Console.Write("  + Trung tự (LNR): ");
            Bai8_DuyetTrungTu_LNR(goc);
            Console.WriteLine();

            Console.Write("  + Hậu tự (LRN): ");
            Bai8_DuyetHauTu_LRN(goc);
            Console.WriteLine();
        }
    }
}
using System;
using System.Collections.Generic;
using System.Text;
class GoiTin
{
    public int Id { get; set; }
    public string NoiDung { get; set; }

    public GoiTin(int id, string noiDung)
    {
        Id = id;
        NoiDung = noiDung;
    }
}
class Bai5_TruyenDuLieu
{
    static void Main()
    {
        Queue<GoiTin> boDemMang = new Queue<GoiTin>();
        Random rd = new Random();

        for (int i = 1; i <= 5; i++)
        {
            boDemMang.Enqueue(new GoiTin(i, $"Packet_Data_{i}"));
            Console.WriteLine($"Đã gửi gói tin #{i} vào hàng đợi.");
        }

        Console.WriteLine("\n=== XỬ LÝ NHẬN GÓI TIN ===");
        while (boDemMang.Count > 0)
        {
            GoiTin pkt = boDemMang.Dequeue();
            int doTre = rd.Next(10, 100);
            Console.WriteLine($"Nhận gói tin #{pkt.Id} [{pkt.NoiDung}] - Độ trễ: {doTre}ms");
        }
    }
}
using System;
using System.Collections.Generic;
using System.Text;
class KhungNganXep
{
    public string TenHam { get; set; }
    public string ThamSo { get; set; }
    public int DiaChiTraVe { get; set; }
    public KhungNganXep(string tenHam, string thamSo, int diaChiTraVe)
    {
        TenHam = tenHam;
        ThamSo = thamSo;
        DiaChiTraVe = diaChiTraVe;
    }
    public override string ToString()
    {
        return $"{TenHam}({ThamSo}) [Return Addr: {DiaChiTraVe}]";
    }
}
class Bai3_CallStack
{
    static Stack<KhungNganXep> callStack = new Stack<KhungNganXep>();

    static void GoiHam(string tenHam, string thamSo, int diaChiTraVe)
    {
        KhungNganXep frame = new KhungNganXep(tenHam, thamSo, diaChiTraVe);
        callStack.Push(frame);
        Console.WriteLine($"-> Gọi hàm: {frame}");
    }
    static void KetThucHam()
    {
        if (callStack.Count > 0)
        {
            KhungNganXep frame = callStack.Pop();
            Console.WriteLine($"<- Trả về từ: {frame.TenHam}, quay lại dòng {frame.DiaChiTraVe}");
        }
    }
    static void Main()
    {
        GoiHam("Main", "", 0);
        GoiHam("TinhTong", "a=5, b=3", 12);
        GoiHam("KiemTraSo", "x=5", 25);
        KetThucHam();
        KetThucHam();
        KetThucHam();
    }
}
using System;
using System.Collections.Generic;
using System.Text;
class TrinhDuyetWeb
{
    private Stack<string> stackBack = new Stack<string>();
    private Stack<string> stackForward = new Stack<string>();
    private string trangHienTai;
    public TrinhDuyetWeb(string trangChu)
    {
        trangHienTai = trangChu;
        Console.WriteLine($"Đang ở: {trangHienTai}");
    }
    public void TruyCap(string url)
    {
        stackBack.Push(trangHienTai);
        trangHienTai = url;
        stackForward.Clear();
        Console.WriteLine($"Truy cập: {trangHienTai}");
    }
    public void Back()
    {
        if (stackBack.Count == 0)
        {
            Console.WriteLine("Không thể Back!");
            return;
        }
        stackForward.Push(trangHienTai);
        trangHienTai = stackBack.Pop();
        Console.WriteLine($"Back -> Đang ở: {trangHienTai}");
    }
    public void Forward()
    {
        if (stackForward.Count == 0)
        {
            Console.WriteLine("Không thể Forward!");
            return;
        }
        stackBack.Push(trangHienTai);
        trangHienTai = stackForward.Pop();
        Console.WriteLine($"Forward -> Đang ở: {trangHienTai}");
    }
}
class Bai2_TrinhDuyet
{
    static void Main()
    {
        TrinhDuyetWeb browser = new TrinhDuyetWeb("google.com");
        browser.TruyCap("github.com");
        browser.TruyCap("leetcode.com");
        browser.Back();
        browser.Back();
        browser.Forward();
    }
}
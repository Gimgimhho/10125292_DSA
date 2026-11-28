using System;
using System.Collections.Generic;
using System.Text;
class Bai1_KiemTraNgoac
{
    static bool KiemTraBieuThuc(string bieuThuc)
    {
        Stack<char> nganXep = new Stack<char>();

        foreach (char kyTu in bieuThuc)
        {
            if (kyTu == '(' || kyTu == '[' || kyTu == '{')
            {
                nganXep.Push(kyTu);
            }
            else if (kyTu == ')' || kyTu == ']' || kyTu == '}')
            {
                if (nganXep.Count == 0) return false;

                char dinh = nganXep.Pop();
                if ((kyTu == ')' && dinh != '(') ||
                    (kyTu == ']' && dinh != '[') ||
                    (kyTu == '}' && dinh != '{'))
                {
                    return false;
                }
            }
        }
        return nganXep.Count == 0;
    }
    static void Main()
    {
        string bt1 = "{[a + (b * c)] - d}";
        string bt2 = "([a + b)]";
        Console.WriteLine($"{bt1} -> {(KiemTraBieuThuc(bt1) ? "Hợp lệ" : "Không hợp lệ")}");
        Console.WriteLine($"{bt2} -> {(KiemTraBieuThuc(bt2) ? "Hợp lệ" : "Không hợp lệ")}");
    }
}

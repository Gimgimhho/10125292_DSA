using System;
using System.Collections.Generic;
using System.Text;
namespace BaiTapThucHanhStackQueue
{
    class Program
    {
        static void Bai4()
        {
            Console.WriteLine("\n=== BÀI 4: MÔ PHỎNG LỊCH SỬ TRÌNH DUYỆT ===");
            Stack<string> backStack = new Stack<string>();
            Stack<string> forwardStack = new Stack<string>();
            string currentPage = "";

            void Visit(string url)
            {
                if (!string.IsNullOrEmpty(currentPage))
                {
                    backStack.Push(currentPage);
                }
                currentPage = url;
                forwardStack.Clear();
                Console.WriteLine($"Đang truy cập: {currentPage}");
            }

            void Back()
            {
                if (backStack.Count > 0)
                {
                    forwardStack.Push(currentPage);
                    currentPage = backStack.Pop();
                    Console.WriteLine($"Quay lại: {currentPage}");
                }
                else
                {
                    Console.WriteLine("Không thể quay lại!");
                }
            }

            void Forward()
            {
                if (forwardStack.Count > 0)
                {
                    backStack.Push(currentPage);
                    currentPage = forwardStack.Pop();
                    Console.WriteLine($"Tiến lên: {currentPage}");
                }
                else
                {
                    Console.WriteLine("Không thể tiến lên!");
                }
            }

            void ShowCurrentPage()
            {
                Console.WriteLine(string.IsNullOrEmpty(currentPage)
                    ? "Chưa truy cập trang nào."
                    : $"Trang hiện tại: {currentPage}");
            }

            Visit("google.com");
            Visit("youtube.com");
            Back();
            Forward();
            ShowCurrentPage();
        }

        static void Bai5()
        {
            Console.WriteLine("\n=== BÀI 5: KIỂM TRA CHUỖI NGOẶC () ĐÚNG ===");
            Console.Write("Nhập xâu chỉ chứa các ký tự '(' và ')': ");
            string xau = Console.ReadLine();

            Stack<char> stack = new Stack<char>();
            bool hopLe = true;

            foreach (char c in xau)
            {
                if (c == '(')
                {
                    stack.Push(c);
                }
                else if (c == ')')
                {
                    if (stack.Count == 0)
                    {
                        hopLe = false;
                        break;
                    }
                    stack.Pop();
                }
                else
                {
                    hopLe = false;
                    break;
                }
            }

            if (hopLe && stack.Count == 0)
                Console.WriteLine("Kết quả: Xâu đúng");
            else
                Console.WriteLine("Kết quả: Xâu sai");
        }

        static void Bai6()
        {
            Console.WriteLine("\n=== BÀI 6: MÔ PHỎNG HỆ THỐNG IN ===");
            Queue<string> hangDoiIn = new Queue<string>();

            void ThemYeuCauIn(string taiLieu)
            {
                hangDoiIn.Enqueue(taiLieu);
                Console.WriteLine($"Đã thêm '{taiLieu}' vào hàng đợi.");
            }

            void XuLyYeuCauIn()
            {
                if (hangDoiIn.Count > 0)
                {
                    Console.WriteLine($"Đang in tài liệu: {hangDoiIn.Dequeue()}");
                }
                else
                {
                    Console.WriteLine("Không có yêu cầu in nào!");
                }
            }

            void HienThiHangDoi()
            {
                if (hangDoiIn.Count == 0)
                {
                    Console.WriteLine("Hàng đợi trống.");
                }
                else
                {
                    Console.WriteLine("Danh sách chờ in:");
                    foreach (var item in hangDoiIn)
                    {
                        Console.WriteLine($"- {item}");
                    }
                }
            }

            ThemYeuCauIn("BaoCao_CTDL.pdf");
            ThemYeuCauIn("BaiTap_StackQueue.docx");
            ThemYeuCauIn("Slide_ThuyetTrinh.pptx");
            HienThiHangDoi();
            XuLyYeuCauIn();
            HienThiHangDoi();
        }

        static void Bai7()
        {
            Console.WriteLine("\n=== BÀI 7: MÔ PHỎNG ĐƯỜNG TRUYỀN DỮ LIỆU ===");
            Queue<string> hangDoiDuLieu = new Queue<string>();

            void GuiDuLieu(string goiTin)
            {
                hangDoiDuLieu.Enqueue(goiTin);
                Console.WriteLine($"Đã gửi gói tin: {goiTin}");
            }

            void NhanDuLieu()
            {
                if (hangDoiDuLieu.Count > 0)
                {
                    Console.WriteLine($"Đã nhận và xử lý gói tin: {hangDoiDuLieu.Dequeue()}");
                }
                else
                {
                    Console.WriteLine("Không có dữ liệu để nhận!");
                }
            }

            void HienThiDuLieu()
            {
                if (hangDoiDuLieu.Count == 0)
                {
                    Console.WriteLine("Đường truyền trống.");
                }
                else
                {
                    Console.WriteLine("Các gói dữ liệu đang chờ xử lý:");
                    foreach (var pkt in hangDoiDuLieu)
                    {
                        Console.WriteLine($"- {pkt}");
                    }
                }
            }

            GuiDuLieu("Packet_01");
            GuiDuLieu("Packet_02");
            GuiDuLieu("Packet_03");
            HienThiDuLieu();
            NhanDuLieu();
            HienThiDuLieu();
        }

        static void Bai8()
        {
            Console.WriteLine("\n=== BÀI 8: MÔ PHỎNG DỊCH VỤ KHÁCH HÀNG ===");
            Queue<string> hangDoiKhach = new Queue<string>();

            void ThemKhachHang(string khach)
            {
                hangDoiKhach.Enqueue(khach);
                Console.WriteLine($"Đã thêm khách hàng '{khach}' vào hàng đợi.");
            }

            void PhucVuKhachHang()
            {
                if (hangDoiKhach.Count > 0)
                {
                    Console.WriteLine($"Đang phục vụ khách hàng: {hangDoiKhach.Dequeue()}");
                }
                else
                {
                    Console.WriteLine("Không có khách hàng nào trong hàng đợi!");
                }
            }

            void HienThiKhachHang()
            {
                if (hangDoiKhach.Count == 0)
                {
                    Console.WriteLine("Không có khách hàng đang chờ.");
                }
                else
                {
                    Console.WriteLine("Danh sách khách hàng đang chờ:");
                    foreach (var kh in hangDoiKhach)
                    {
                        Console.WriteLine($"- {kh}");
                    }
                }
            }

            ThemKhachHang("STT 01 - Nguyễn Văn An");
            ThemKhachHang("STT 02 - Trần Thị Bình");
            ThemKhachHang("STT 03 - Lê Hoàng Cường");
            HienThiKhachHang();
            PhucVuKhachHang();
            HienThiKhachHang();
        }

        static bool IsOperand(string s)
        {
            return float.TryParse(s, out _);
        }

        static bool IsOperator(string s)
        {
            return s == "+" || s == "-" || s == "*" || s == "/";
        }

        static bool LaToanTu(char c)
        {
            return c == '+' || c == '-' || c == '*' || c == '/';
        }

        static int Pri(string s)
        {
            if (s == "*" || s == "/") return 2;
            if (s == "+" || s == "-") return 1;
            return 0;
        }

        static float TinhGiaTriHauTo(string postfix)
        {
            Stack<float> stack = new Stack<float>();
            IEnumerable<string> enumer = postfix.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string s in enumer)
            {
                if (IsOperand(s))
                {
                    stack.Push(float.Parse(s));
                }
                else
                {
                    float a = stack.Pop();
                    float b = stack.Pop();
                    float r = 0;

                    if (s == "+") r = b + a;
                    else if (s == "-") r = b - a;
                    else if (s == "*") r = b * a;
                    else if (s == "/") r = b / a;

                    stack.Push(r);
                }
            }
            return stack.Pop();
        }

        static void Bai9()
        {
            Console.WriteLine("\n=== BÀI 9: TÍNH GIÁ TRỊ BIỂU THỨC HẬU TỐ ===");
            Console.Write("Nhập biểu thức hậu tố (các phần tử cách nhau bởi dấu cách, VD: 3 4 2 * +): ");
            string postfix = Console.ReadLine();
            Console.WriteLine($"Giá trị của biểu thức hậu tố là: {TinhGiaTriHauTo(postfix)}");
        }

        static bool KiemTraTrungToHopLe(string bieuThuc)
        {
            string s = bieuThuc.Replace(" ", "");
            if (string.IsNullOrEmpty(s)) return false;

            if (LaToanTu(s[0]) || LaToanTu(s[s.Length - 1]))
            {
                return false;
            }

            Stack<char> stack = new Stack<char>();

            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];

                if (c == '(' || c == '[' || c == '{')
                {
                    stack.Push(c);
                }
                else if (c == ')' || c == ']' || c == '}')
                {
                    if (stack.Count == 0) return false;
                    char top = stack.Pop();
                    if ((c == ')' && top != '(') ||
                        (c == ']' && top != '[') ||
                        (c == '}' && top != '{'))
                    {
                        return false;
                    }
                    if (i > 0 && LaToanTu(s[i - 1])) return false;
                }
                else if (LaToanTu(c))
                {
                    if (i > 0 && LaToanTu(s[i - 1])) return false;
                    if (i > 0 && (s[i - 1] == '(' || s[i - 1] == '[' || s[i - 1] == '{')) return false;
                }
            }

            return stack.Count == 0;
        }

        static void Bai10()
        {
            Console.WriteLine("\n=== BÀI 10: KIỂM TRA TÍNH HỢP LỆ BIỂU THỨC TRUNG TỐ ===");
            Console.Write("Nhập công thức toán học trung tố: ");
            string bieuThuc = Console.ReadLine();

            if (KiemTraTrungToHopLe(bieuThuc))
                Console.WriteLine("Kết quả: Biểu thức hợp lệ");
            else
                Console.WriteLine("Kết quả: Biểu thức không hợp lệ");
        }

        static string ChuyenTrungToSangHauToTheoSach(string E)
        {
            Stack<string> St = new Stack<string>();
            StringBuilder E1 = new StringBuilder();
            IEnumerable<string> enumer = E.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string s in enumer)
            {
                if (s == "(")
                {
                    St.Push(s);
                }
                else if (s == ")")
                {
                    while (St.Count > 0 && St.Peek() != "(")
                    {
                        E1.Append(St.Pop() + " ");
                    }
                    if (St.Count > 0) St.Pop();
                }
                else if (!IsOperator(s))
                {
                    E1.Append(s + " ");
                }
                else
                {
                    while (St.Count > 0 && Pri(St.Peek()) >= Pri(s))
                    {
                        E1.Append(St.Pop() + " ");
                    }
                    St.Push(s);
                }
            }

            while (St.Count > 0)
            {
                E1.Append(St.Pop() + " ");
            }

            return E1.ToString().Trim();
        }

        static void Bai11()
        {
            Console.WriteLine("\n=== BÀI 11: TÍNH GIÁ TRỊ BIỂU THỨC TRUNG TỐ ===");
            Console.Write("Nhập biểu thức trung tố (các phần tử cách nhau bởi dấu cách, VD: ( 3 + 4 ) * 2): ");
            string E = Console.ReadLine();

            if (!KiemTraTrungToHopLe(E))
            {
                Console.WriteLine("Lỗi: Biểu thức trung tố không hợp lệ!");
                return;
            }

            string hauTo = ChuyenTrungToSangHauToTheoSach(E);
            float ketQua = TinhGiaTriHauTo(hauTo);

            Console.WriteLine($"Biểu thức hậu tố E1: {hauTo}");
            Console.WriteLine($"Giá trị biểu thức: {ketQua}");
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Bai4();
            Bai5();
            Bai6();
            Bai7();
            Bai8();
            Bai9();
            Bai10();
            Bai11();

            Console.ReadKey();
        }
    }
}
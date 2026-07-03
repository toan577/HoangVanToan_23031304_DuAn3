using du_an_3;
using System;
using System.Collections.Generic;
using System.Text;

namespace OnThiOOP
{
    class Program
    {
        static void Main(string[] args)
        {
            //tieng viet 
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            List<TheThanhVien> danhSachThe = new List<TheThanhVien>();
            int luaChon;
            do
            {
                Console.WriteLine("\n--- HỆ THỐNG QUẢN LÝ THẺ THÀNH VIÊN ---");
                Console.WriteLine("1. Thêm mới Thẻ Vàng");
                Console.WriteLine("2. Thêm mới Thẻ Tiêu Chuẩn");
                Console.WriteLine("3. Xuất danh sách thẻ và kiểm tra quyền lợi");
                Console.WriteLine("4. Check-in tăng lượt tập (Thẻ Tiêu Chuẩn) - Toán tử ++");
                Console.WriteLine("5. Tính tổng doanh thu trung tâm");
                Console.WriteLine("0. Thoát");
                Console.Write("Nhập lựa chọn của bạn: ");

                if (!int.TryParse(Console.ReadLine(), out luaChon)) continue;

                switch (luaChon)
                {
                    case 1:
                        Console.Write("Nhập mã thẻ: "); string maV = Console.ReadLine();
                        Console.Write("Nhập tên hội viên: "); string tenV = Console.ReadLine();
                        Console.Write("Nhập mức giảm giá (ví dụ 0.1 cho 10%): "); double giam = double.Parse(Console.ReadLine());

                        danhSachThe.Add(new TheVang(maV, tenV, giam));
                        Console.WriteLine("Thêm Thẻ Vàng thành công!");
                        break;

                    case 2:
                        Console.Write("Nhập mã thẻ: "); string maTC = Console.ReadLine();
                        Console.Write("Nhập tên hội viên: "); string tenTC = Console.ReadLine();
                        Console.Write("Nhập số lượt tập ban đầu: "); int luot = int.Parse(Console.ReadLine());

                        danhSachThe.Add(new TheTieuChuan(maTC, tenTC, luot));
                        Console.WriteLine("Thêm Thẻ Tiêu Chuẩn thành công!");
                        break;

                    case 3:
                        Console.WriteLine("\n--- DANH SÁCH THÀNH VIÊN ---");
                        foreach (var the in danhSachThe)
                        {
                            Console.WriteLine($"Mã: {the.MaThe} | Tên: {the.TenHoiVien} | Tiền thẻ: {the.TinhTienThe():N0} VND");
                            the.KiemTraQuyenLoi();
                            Console.WriteLine("-----------------------------------");
                        }
                        break;

                    case 4:
                        Console.Write("Nhập mã thẻ Tiêu Chuẩn cần check-in: ");
                        string maTim = Console.ReadLine();
                        bool timThay = false;

                        foreach (var the in danhSachThe)
                        {
                            if (the.MaThe == maTim && the is TheTieuChuan)
                            {
                                TheTieuChuan tc = (TheTieuChuan)the;
                                tc++;
                                Console.WriteLine($"Check-in thành công! Số lượt tập hiện tại của {tc.TenHoiVien} là: {tc.SoLuotTap}");
                                timThay = true;
                                break;
                            }
                        }
                        if (!timThay) Console.WriteLine("Không tìm thấy thẻ tiêu chuẩn phù hợp!");
                        break;

                    case 5:
                        double tongDoanhThu = 0;
                        foreach (var the in danhSachThe)
                        {
                            tongDoanhThu += the.TinhTienThe();
                        }
                        Console.WriteLine($"\nTổng doanh thu của trung tâm là: {tongDoanhThu:N0} VND");
                        break;

                    case 0:
                        Console.WriteLine("Tạm biệt");
                        break;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ!");
                        break;
                }
            } while (luaChon != 0);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace BaiTapBuoi1
{
    internal class BT3
    {
        abstract class Employee
        {
            public string Id { get; set; }
            public string FullName { get; set; }
            public double BaseSalary { get; set; }

            public abstract double CalculateSalary();

            public virtual void Display()
            {
                Console.Write($"| Mã: {Id,-5} | Tên: {FullName,-15} | Lương: {CalculateSalary(),-12:N0} ");
            }
        }

        class FullTimeEmployee : Employee
        {
            public double Bonus { get; set; }

            public override double CalculateSalary()
            {
                return BaseSalary + Bonus;
            }

            public override void Display()
            {
                base.Display();
                Console.WriteLine($"| Loại: Full-time | Lương CB: {BaseSalary} | Thưởng: {Bonus} |");
            }
        }

        class PartTimeEmployee : Employee
        {
            public int WorkingHours { get; set; }
            public double HourlyRate { get; set; }

            public override double CalculateSalary()
            {
                return WorkingHours * HourlyRate;
            }

            public override void Display()
            {
                base.Display();
                Console.WriteLine($"| Loại: Part-time | Giờ làm: {WorkingHours} | Lương/Giờ: {HourlyRate} |");
            }
        }

        class InternEmployee : Employee
        {
            public double Allowance { get; set; }

            public override double CalculateSalary()
            {
                return Allowance;
            }

            public override void Display()
            {
                base.Display();
                Console.WriteLine($"| Loại: Intern    | Trợ cấp: {Allowance} |");
            }
        }

        class EmployeeService
        {
            private List<Employee> ds = new List<Employee>();

            private string NhapChuoi(string prompt)
            {
                while (true)
                {
                    Console.Write(prompt);
                    string input = Console.ReadLine()?.Trim();
                    if (!string.IsNullOrWhiteSpace(input)) return input;
                    Console.WriteLine("Lỗi: Dữ liệu không được để rỗng!");
                }
            }

            private double NhapSoThuc(string prompt)
            {
                while (true)
                {
                    Console.Write(prompt);
                    if (double.TryParse(Console.ReadLine(), out double value) && value >= 0) return value;
                    Console.WriteLine("Dữ liệu phải là số và không được âm!");
                }
            }

            private int NhapSoNguyen(string prompt)
            {
                while (true)
                {
                    Console.Write(prompt);
                    if (int.TryParse(Console.ReadLine(), out int value) && value >= 0) return value;
                    Console.WriteLine("Dữ liệu phải là số nguyên và không được âm!");
                }
            }

            public EmployeeService()
            {
                ds.Add(new FullTimeEmployee
                {
                    Id = "NV01",
                    FullName = "Nguyễn Văn A",
                    BaseSalary = 10000000,
                    Bonus = 2000000
                });

                ds.Add(new PartTimeEmployee
                {
                    Id = "NV02",
                    FullName = "Trần Thị B",
                    WorkingHours = 80,
                    HourlyRate = 50000
                });

                ds.Add(new InternEmployee
                {
                    Id = "NV03",
                    FullName = "Lê Văn C",
                    Allowance = 3000000
                });
            }

            public void ThemNhanVien()
            {
                Console.WriteLine("\n--- THÊM NHÂN VIÊN ---");
                Console.WriteLine("1. Full-time  |  2. Part-time  |  3. Intern");
                Console.Write("Chọn loại nhân viên: ");
                string type = Console.ReadLine();

                Employee nv = type switch
                {
                    "1" => new FullTimeEmployee(),
                    "2" => new PartTimeEmployee(),
                    "3" => new InternEmployee(),
                    _ => null
                };

                if (nv == null)
                {
                    Console.WriteLine("Chọn loại không hợp lệ!");
                    return;
                }

                while (true)
                {
                    string id = NhapChuoi("Nhập phần mã số (Hệ thống tự thêm 'NV'): ");
                    nv.Id = "NV" + id;

                    if (ds.Exists(e => e.Id == nv.Id))
                    {
                        Console.WriteLine("Mã nhân viên đã tồn tại!");
                    }
                    else break;
                }

                nv.FullName = NhapChuoi("Nhập họ tên: ");

                if (nv is FullTimeEmployee ft)
                {
                    ft.BaseSalary = NhapSoThuc("Nhập lương cơ bản: ");
                    ft.Bonus = NhapSoThuc("Nhập tiền thưởng: ");
                }
                else if (nv is PartTimeEmployee pt)
                {
                    pt.WorkingHours = NhapSoNguyen("Nhập số giờ làm: ");
                    pt.HourlyRate = NhapSoThuc("Nhập tiền công/giờ: ");
                }
                else if (nv is InternEmployee it)
                {
                    it.Allowance = NhapSoThuc("Nhập trợ cấp: ");
                }

                ds.Add(nv);
                Console.WriteLine("=> Thêm nhân viên thành công!");
            }

            public void HienThiDanhSach()
            {
                if (ds.Count == 0) { 
                    Console.WriteLine("Danh sách trống!"); 
                    return; 
                }
                Console.WriteLine("\n--- DANH SÁCH NHÂN VIÊN ---");
                foreach (var nv in ds) nv.Display();
            }

            public void TimTheoMa()
            {
                string id = NhapChuoi("Nhập mã nhân viên cần tìm: ");
                var nv = ds.FirstOrDefault(e => e.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
                if (nv != null) nv.Display();
                else Console.WriteLine("Không tìm thấy!");
            }

            public void TimTheoTen()
            {
                string ten = NhapChuoi("Nhập tên nhân viên cần tìm: ");
                var ketQua = ds.Where(e => e.FullName.Contains(ten, StringComparison.OrdinalIgnoreCase)).ToList();

                if (ketQua.Any())
                    foreach (var nv in ketQua) nv.Display();
                else
                    Console.WriteLine("Không tìm thấy!");
            }

            public void TinhTongLuong()
            {
                double total = ds.Sum(e => e.CalculateSalary());
                Console.WriteLine($"\n=> Tổng lương phải trả cho toàn bộ nhân sự: {total:N0} VND");
            }

            public void NhanVienLuongCaoNhat()
            {
                if (ds.Count == 0) { 
                    Console.WriteLine("Danh sách trống!"); 
                    return; 
                }
                double maxSalary = ds.Max(e => e.CalculateSalary());
                var dsnv = ds.Where(e => e.CalculateSalary() == maxSalary).ToList();

                Console.WriteLine("\n--- NHÂN VIÊN CÓ LƯƠNG CAO NHẤT ---");
                foreach (var nv in dsnv) nv.Display();
            }

            public void SapXepLuongGiamDan()
            {
                if (ds.Count == 0) { Console.WriteLine("Danh sách trống!"); return; }
                ds.Sort((nv1, nv2) => nv2.CalculateSalary().CompareTo(nv1.CalculateSalary()));
                Console.WriteLine("=> Đã sắp xếp xong!");
                HienThiDanhSach();
            }

            public void ThongKeTheoLoai()
            {
                Console.WriteLine("\n--- THỐNG KÊ NHÂN SỰ ---");
                Console.WriteLine($"- Full-time: {ds.OfType<FullTimeEmployee>().Count()}");
                Console.WriteLine($"- Part-time: {ds.OfType<PartTimeEmployee>().Count()}");
                Console.WriteLine($"- Intern   : {ds.OfType<InternEmployee>().Count()}");
            }

            public void CapNhatNhanVien()
            {
                string id = NhapChuoi("Nhập mã nhân viên cần cập nhật: ");
                var nv = ds.FirstOrDefault(e => e.Id.Equals(id, StringComparison.OrdinalIgnoreCase));

                if (nv == null)
                {
                    Console.WriteLine("Không tìm thấy nhân viên!");
                    return;
                }

                nv.FullName = NhapChuoi("Nhập họ tên mới: ");

                if (nv is FullTimeEmployee ft)
                {
                    ft.BaseSalary = NhapSoThuc("Nhập lương cơ bản mới: ");
                    ft.Bonus = NhapSoThuc("Nhập thưởng mới: ");
                }
                else if (nv is PartTimeEmployee pt)
                {
                    pt.WorkingHours = NhapSoNguyen("Nhập số giờ làm mới: ");
                    pt.HourlyRate = NhapSoThuc("Nhập tiền công/giờ mới: ");
                }
                else if (nv is InternEmployee it)
                {
                    it.Allowance = NhapSoThuc("Nhập trợ cấp mới: ");
                }
                Console.WriteLine("=> Cập nhật thành công!");
            }

            public void XoaNhanVien()
            {
                string id = NhapChuoi("Nhập mã nhân viên cần xóa: ");
                var nv = ds.FirstOrDefault(e => e.Id.Equals(id, StringComparison.OrdinalIgnoreCase));

                if (nv != null)
                {
                    ds.Remove(nv);
                    Console.WriteLine("=> Xóa thành công!");
                }
                else Console.WriteLine("Không tìm thấy nhân viên!");
            }
        }

        public static void Baitap3(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            EmployeeService service = new EmployeeService();
            int choice = -1;

            do
            {
                Console.WriteLine("\n===== QUẢN LÝ NHÂN SỰ =====");
                Console.WriteLine("1. Thêm nhân viên");
                Console.WriteLine("2. Hiển thị danh sách nhân viên");
                Console.WriteLine("3. Tìm nhân viên theo mã");
                Console.WriteLine("4. Tìm nhân viên theo tên");
                Console.WriteLine("5. Tính tổng lương phải trả");
                Console.WriteLine("6. Tìm nhân viên có lương cao nhất");
                Console.WriteLine("7. Sắp xếp nhân viên theo lương giảm dần");
                Console.WriteLine("8. Thống kê số lượng theo loại");
                Console.WriteLine("9. Cập nhật thông tin nhân viên");
                Console.WriteLine("10. Xóa nhân viên");
                Console.WriteLine("0. Thoát");

                Console.Write("Mời chọn chức năng: ");
                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Lựa chọn không hợp lệ, vui lòng nhập số!");
                    continue;
                }

                switch (choice)
                {
                    case 1: service.ThemNhanVien(); break;
                    case 2: service.HienThiDanhSach(); break;
                    case 3: service.TimTheoMa(); break;
                    case 4: service.TimTheoTen(); break;
                    case 5: service.TinhTongLuong(); break;
                    case 6: service.NhanVienLuongCaoNhat(); break;
                    case 7: service.SapXepLuongGiamDan(); break;
                    case 8: service.ThongKeTheoLoai(); break;
                    case 9: service.CapNhatNhanVien(); break;
                    case 10: service.XoaNhanVien(); break;
                    case 0: Console.WriteLine("Đã thoát chương trình!"); break;
                    default: Console.WriteLine("Chọn sai menu, vui lòng chọn lại!"); break;
                }
            } while (choice != 0);
        }
    }
}

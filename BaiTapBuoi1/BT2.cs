using System;
using System.Collections.Generic;
using System.Text;

namespace BaiTapBuoi1
{
    internal class BT2
    {
        class Product
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public string Category { get; set; }
            public long Price { get; set; }
            public int Quantity { get; set; }
            public DateTime CreatedAt { get; set; }
        }
        static List<Product> ds = new List<Product>();

        static void ThemSP()
        {
            Product sp = new Product();
            Console.WriteLine("Nhap thong tin san pham.");
            Console.WriteLine("Nhap ma san pham:");
            string Id = Console.ReadLine();
            while(Id == "")
            {
                Console.WriteLine("Ma san pham khong duoc de trong. Vui long nhap lai:");
                Id = Console.ReadLine();
            }
            sp.Id = "SP" + Id;
            bool checkId = ds.Exists(ds => ds.Id == sp.Id);
            while (checkId) { 
                Console.WriteLine("Ma san pham da ton tai. Vui Long nhap ma san pham khac:");
                Id = Console.ReadLine();
                sp.Id = "SP" + Id;
                checkId = ds.Exists(ds => ds.Id == sp.Id);
            }
            Console.WriteLine("Nhap ten san pham:");
            sp.Name = Console.ReadLine();
            while(sp.Name == "")
            {
                Console.WriteLine("Ten san pham khong duoc de trong. Vui long nhap lai:");
                sp.Name = Console.ReadLine();
            }
            Console.WriteLine("Nhap danh muc san pham:");
            sp.Category = Console.ReadLine();
            Console.WriteLine("Nhap gia san pham:");
            sp.Price = Convert.ToInt64(Console.ReadLine());
            Console.WriteLine("Nhap so luong san pham:");
            sp.Quantity = Convert.ToInt32(Console.ReadLine());
            sp.CreatedAt = DateTime.Now;
            ds.Add(sp);
            Console.WriteLine("Them san pham thanh cong.");
        }

        static void HienThiDS()
        {   
            if(ds.Count == 0)
            {
                Console.WriteLine("Danh sach san pham trong.");
                return;
            }
            Console.WriteLine("\nDanh sach san pham:");
            foreach(var sp in ds)
            {
                Console.WriteLine($"|Ma: {sp.Id,-15}|Ten: {sp.Name,-15}|Loai: {sp.Category,-15}|Gia: {sp.Price,-15}|SL: {sp.Quantity,-15}|");
            }
            Console.WriteLine("\n");
        }

        static void TimSPTheoTen()
        {
            Console.WriteLine("Nhap ten san pham can tim:");
            string ten = Console.ReadLine().ToLower();

            var findSP = ds.FindAll(sp => sp.Name.ToLower().Contains(ten));

            if(findSP.Count <= 0)
            {
                Console.WriteLine("Khong tim thay san pham nao cos ten" + ten);
                return;
            }


            Console.WriteLine("\nDanh sach san pham tim duoc:");
            foreach(var sp in findSP){
                Console.WriteLine($"|Ma: {sp.Id,-15}|Ten: {sp.Name,-15}|Loai: {sp.Category,-15}|Gia: {sp.Price,-15}|SL: {sp.Quantity,-15}|");
            }
            Console.WriteLine("\n");
        }

        static void CapNhatSP()
        {
            Console.WriteLine("Nhap ma san pham can cap nhat(Co dang SP + 'Id'. VD: SP1):");
            string Id = Console.ReadLine();
            Product sp = ds.Find(sp => sp.Id == Id);
            if (sp == null)
            {
                Console.WriteLine("Khong tim thay san pham co ma " + Id);
                return;
            }
            Console.WriteLine("Nhap thong tin san pham moi.");
            Console.WriteLine("Nhap ten san pham:");
            sp.Name = Console.ReadLine();
            while (sp.Name == "")
            {
                Console.WriteLine("Ten san pham khong duoc de trong. Vui long nhap lai:");
                sp.Name = Console.ReadLine();
            }
            Console.WriteLine("Nhap danh muc san pham:");
            sp.Category = Console.ReadLine();
            Console.WriteLine("Nhap gia san pham:");
            sp.Price = Convert.ToInt64(Console.ReadLine());
            Console.WriteLine("Nhap so luong san pham:");
            sp.Quantity = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Cap nhat san pham thanh cong.");
        }

        static void XoaSP()
        {
            Console.WriteLine("Nhap ma san pham can xoa(Co dang SP + 'Id'. VD: SP1):");
            string Id = Console.ReadLine();
            Product sp = ds.Find(sp => sp.Id == Id);
            if (sp == null)
            {
                Console.WriteLine("Khong tim thay san pham co ma " + Id);
                return;
            }
            ds.Remove(sp);
            Console.WriteLine("Xoa san pham thanh cong.");
        }

        static void TinhTongGiaTriKhoHang()
        {
            double total = ds.Sum(p => p.Price * p.Quantity);
            Console.WriteLine("Tong gia tri kho hang: " + total);
        }

        static void SapXepSPTheoGiaTangDan()
        {
            ds.Sort((sp1, sp2) => sp1.Price.CompareTo(sp2.Price));
            Console.WriteLine("Sap xep san pham theo gia tang dan thanh cong.\n");
        }

        static void LocSPSapHetHang()
        {
            var sapHetHang = ds.FindAll(sp => sp.Quantity < 5);
            if (sapHetHang.Count <= 0)
            {
                Console.WriteLine("Khong co san pham sap het hang.");
                return;
            }
            Console.WriteLine("\nDanh sach san pham sap het hang:");
            foreach (var sp in sapHetHang)
            {
                Console.WriteLine($"|Ma: {sp.Id,-15}|Ten: {sp.Name,-15}|Loai: {sp.Category,-15}|Gia: {sp.Price,-15}|SL: {sp.Quantity,-15}|");
            }
            Console.WriteLine("\n");
        }

        static void SPGiaCaoNhat()
        {
            if(ds.Count == 0)
            {
                Console.WriteLine("Danh sach san pham trong.\n");
                return;
            }
            var maxPrice = ds.Max(sp => sp.Price);
            var spMax = ds.FindAll(sp => sp.Price == maxPrice);
            Console.WriteLine("\nSan pham co gia cao nhat:");
            foreach(var sp in spMax)
            {
                Console.WriteLine($"|Ma: {sp.Id,-15}|Ten: {sp.Name,-15}|Loai: {sp.Category,-15}|Gia: {sp.Price,-15}|SL: {sp.Quantity,-15}|");
            }
            Console.WriteLine("\n");
        }



        public static void Baitap2(string[] args)
        {
            int choice2;
            do
            {
                Console.WriteLine("\n\n===== QUAN LY HANG HOA =====\r\n1. Them san pham\r\n2. Hien thi danh sach san pham\r\n3. Tim san pham theo ten\r\n4. Cap nhat san pham\r\n5. Xoa san pham\r\n6. Tinh tong gia tri kho hang\r\n7. Sap xep san pham theo gia tang dan\r\n8. Loc san pham sap het hang, so luong < 5\r\n9. Tim san pham co gia cao nhat\r\n0. Thoat\r\nChon chuc nang:");
                choice2 = Convert.ToInt16(Console.ReadLine());
                switch (choice2)
                {
                    case 1:
                        ThemSP();
                        break;
                    case 2:
                        HienThiDS();
                        break;
                    case 3:
                        TimSPTheoTen();
                        break;
                    case 4:
                        CapNhatSP();
                        break;
                    case 5:
                        XoaSP();
                        break;
                    case 6:
                        TinhTongGiaTriKhoHang();
                        break;
                    case 7:
                        SapXepSPTheoGiaTangDan();
                        break;
                    case 8:
                        LocSPSapHetHang();
                        break;
                    case 9:
                        SPGiaCaoNhat();
                        break;
                    case 0:
                        Console.WriteLine("Da thoat chuong trinh.");
                        break;
                    default:
                        Console.WriteLine("Lua chon khong hop le. Vui long chon lai.");
                        break;
                }
            } while (choice2 != 0);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace BaiTapBuoi1
{
    internal class BT1
    {
        class Student
        {
            public string Name { get; set; }
            public double Toan { get; set; }
            public double Van { get; set; }
            public double Anh { get; set; }
            public double Sinh { get; set; }
            public double Avg { get; set; }
            public string XepLoai { get; set; }
        }
        public static void Baitap1(string[] args)
        {
            Console.WriteLine("Nhap so sinh vien");
            int n = Convert.ToInt32(Console.ReadLine());
            Student[] a = new Student[n];
            for(int i = 0; i < n; i++) { 
                Console.WriteLine("Nhap ten:");
                string Name = Console.ReadLine();
                while(Name == "")
                {
                    Console.WriteLine("Ten khong duoc de trong");
                    Name = Console.ReadLine();
                }
                Console.WriteLine("Nhap diem toan:");
                double Toan = double.Parse(Console.ReadLine());
                while (Toan <0 || Toan >10)
                {
                    Console.WriteLine("Diem phai la so tu 0 den 10! Nhap lai:");
                    Toan = double.Parse(Console.ReadLine());
                }
                Console.WriteLine("Nhap diem van:");
                double Van = Convert.ToDouble(Console.ReadLine());
                while (Van < 0 || Van > 10)
                {
                    Console.WriteLine("Diem phai la so tu 0 den 10! Nhap lai:");
                    Van = double.Parse(Console.ReadLine());
                }
                Console.WriteLine("Nhap diem anh:");
                double Anh = Convert.ToDouble(Console.ReadLine());
                while (Anh < 0 || Anh > 10)
                {
                    Console.WriteLine("Diem phai la so tu 0 den 10! Nhap lai:");
                    Anh = double.Parse(Console.ReadLine());
                }
                Console.WriteLine("Nhap diem sinh");
                double Sinh = Convert.ToDouble(Console.ReadLine());
                while (Sinh < 0 || Sinh > 10)
                {
                    Console.WriteLine("Diem phai la so tu 0 den 10! Nhap lai:");
                    Sinh = double.Parse(Console.ReadLine());
                }
                double avg = (Toan + Van + Anh + Sinh) / 4;
                string xeploai = "";
                if (avg >= 8)
                {
                    xeploai = "Gioi";
                }
                else if(avg >= 6.5)
                {
                    xeploai = "Kha";
                }
                else if (avg >= 5)
                {
                    xeploai = "Trung binh";
                }
                else
                {
                    xeploai = "Yeu";
                }
                a[i] = new Student { Name = Name, Toan = Toan, Van = Van, Anh = Anh, Sinh = Sinh, Avg = avg, XepLoai = xeploai };
            }
            Console.WriteLine("\nDanh sach:");
            Console.WriteLine($"|{"Ten",-20} |{"Diem Toan",-10} |{"Diem Van",-10} |{"Dien Anh",-10} |{"Diem Sinh",-10} |{"Diem TB",-10} |{"XepLoai",-20}|");
            for (int i = 0; i< n; i++) {
                Console.WriteLine($"|{a[i].Name, -20} |{a[i].Toan, -10} |{a[i].Van, -10} |{a[i].Anh, -10} |{a[i].Sinh, -10} |{a[i].Avg, -10} |{a[i].XepLoai, -20}|");
                }
        }
    }
}

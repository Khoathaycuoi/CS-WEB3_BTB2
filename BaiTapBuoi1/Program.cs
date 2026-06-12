namespace BaiTapBuoi1
{
    class Program
    {
        static void Main(string[] args)
        {
            int choice;
            do
            {
                Console.WriteLine("Chon bai tap: \r\n1. Bai tap 1\r\n2. Bai tap 2\r\n3. Bai tap 3\r\n0. Thoat");
                choice = Convert.ToInt32(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        BT1.Baitap1(args);
                        break;
                    case 2:
                        BT2.Baitap2(args);
                        break;
                    case 3:
                        BT3.Baitap3(args);
                        break;
                    case 0:
                        Console.WriteLine("Da thoat chuong trinh.");
                        break;
                    default:
                        Console.WriteLine("Lua chon khong hop le. Vui long chon lai.");
                        break;
                }
            } while (choice != 0);
        }
    }
}
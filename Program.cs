using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Chào mừng đến với C#!");

        string ten = "Nguyễn Văn A";
        int tuoi = 20;
        double diem = 8.5;

        Console.WriteLine("Tên: " + ten);
        Console.WriteLine("Tuổi: " + tuoi);
        Console.WriteLine("Điểm: " + diem);

        Console.WriteLine($"Thông tin: {ten}, tuổi {tuoi}, điểm {diem}");
    }
}

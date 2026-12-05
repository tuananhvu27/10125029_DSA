using System;

class SinhVien
{
    public string MaSV;
    public string HoTen;
    public double Diem1;
    public double Diem2;
    public double Diem3;
    public double DiemTB { get { return (Diem1 + Diem2 + Diem3) / 3; } }

    public SinhVien(string masv, string hoten, double diem1, double diem2, double diem3)
    {
        MaSV = masv;
        HoTen = hoten;
        Diem1 = diem1;
        Diem2 = diem2;
        Diem3 = diem3;
    }

    public string ThongTin()
    {
        return $"Ma SV: {MaSV} " +
               $"Ho ten: {HoTen} " +
               $"Diem 1: {Diem1} " +
               $"Diem 2: {Diem2} " +
               $"Diem 3: {Diem3} " +
               $"Diem TB: {DiemTB:F2}";
    }
}

class DSSinhVien
{
    public SinhVien[] DS = new SinhVien[5];
    public int ViTri = 0;

    public void ThemSV(SinhVien a)
    {
        if (ViTri == 5)
            return;
        DS[ViTri] = a;
        ViTri++;
    }

    public void HienThi()
    {
        for (int i = 0; i < ViTri; i++)
            Console.WriteLine(DS[i].ThongTin());
    }

    public void SapXepDiemTB()
    {
        for (int i = 0; i < ViTri - 1; i++)
            for (int j = 0; j < ViTri - 1 - i; j++)
                if (DS[j].DiemTB < DS[j + 1].DiemTB)
                {
                    SinhVien tam = DS[j];
                    DS[j] = DS[j + 1];
                    DS[j + 1] = tam;
                }
    }

    public void SapXepHoTen()
    {
        for (int i = 0; i < ViTri - 1; i++)
            for (int j = 0; j < ViTri - 1 - i; j++)
                if (DS[j].HoTen.CompareTo(DS[j + 1].HoTen) > 0)
                {
                    SinhVien tam = DS[j];
                    DS[j] = DS[j + 1];
                    DS[j + 1] = tam;
                }
    }
}

class BT_Chuong7
{
    static DSSinhVien TaoDS()
    {
        DSSinhVien a = new DSSinhVien();
        a.ThemSV(new SinhVien("SV01", "Tran Van B", 7, 8, 9));
        a.ThemSV(new SinhVien("SV02", "Le Thi C", 6, 7, 5));
        a.ThemSV(new SinhVien("SV03", "Nguyen Van A", 9, 9, 8));
        a.ThemSV(new SinhVien("SV04", "Pham Van D", 5, 6, 8));
        a.ThemSV(new SinhVien("SV05", "Hoang Thi E", 8, 7, 7));
        return a;
    }

    static void Bai1()
    {
        Console.WriteLine("Bài 1:");
        DSSinhVien a1 = TaoDS();
        Console.WriteLine("Danh sách ban đầu: ");
        a1.HienThi();
        a1.SapXepDiemTB();
        Console.WriteLine("Danh sách sau khi sắp xếp điểm trung bình từ cao xuống thấp: ");
        a1.HienThi();
    }

    static void Bai2()
    {
        Console.WriteLine("Bài 2:");
        DSSinhVien a2 = TaoDS();
        Console.WriteLine("Danh sách ban đầu: ");
        a2.HienThi();
        a2.SapXepHoTen();
        Console.WriteLine("Danh sách sau khi sắp xếp theo họ tên: ");
        a2.HienThi();
    }

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Clear();
        Bai1();
        Console.ReadKey();

        Console.Clear();
        Bai2();
        Console.ReadKey();
    }
}

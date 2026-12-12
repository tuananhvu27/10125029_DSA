using System;

class NguoiDung
{
    public string Ten;
    public string SoDienThoai;

    public NguoiDung(string ten, string soDienThoai)
    {
        Ten = ten;
        SoDienThoai = soDienThoai;
    }
}

class DanhBa
{
    public NguoiDung[] DS;
    public int SoLuong;

    public DanhBa()
    {
        DS = new NguoiDung[100];
        SoLuong = 0;
    }

    public void Nhap()
    {
        Console.Write("Nhap so luong nguoi dung: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("Nguoi dung thu " + (i + 1) + ":");
            Console.Write("Nhap ten: ");
            string ten = Console.ReadLine();
            Console.Write("Nhap so dien thoai: ");
            string sdt = Console.ReadLine();
            Them(ten, sdt);
        }
    }

    public void Them(string ten, string sdt)
    {
        if (SoLuong == DS.Length)
        {
            Array.Resize(ref DS, DS.Length * 2);
        }

        DS[SoLuong] = new NguoiDung(ten, sdt);
        SoLuong++;
    }

    public void HienThi()
    {
        if (SoLuong == 0)
        {
            Console.WriteLine("Danh ba rong");
            return;
        }

        Console.WriteLine("{0,-5} {1,-25} {2,-15}", "STT", "Ten nguoi dung", "So dien thoai");
        for (int i = 0; i < SoLuong; i++)
        {
            Console.WriteLine("{0,-5} {1,-25} {2,-15}",
                i + 1, DS[i].Ten, DS[i].SoDienThoai);
        }
    }

    public int TimTuanTu(string tuKhoa)
    {
        for (int i = 0; i < SoLuong; i++)
        {
            if (string.Equals(DS[i].Ten, tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                DS[i].SoDienThoai == tuKhoa)
                return i;
        }
        return -1;
    }

    public void SapXepTheoTen()
    {
        for (int i = 0; i < SoLuong - 1; i++)
        {
            for (int j = i + 1; j < SoLuong; j++)
            {
                if (string.Compare(DS[i].Ten, DS[j].Ten,
                    StringComparison.OrdinalIgnoreCase) > 0)
                {
                    NguoiDung tam = DS[i];
                    DS[i] = DS[j];
                    DS[j] = tam;
                }
            }
        }
    }

    public int TimNhiPhan(string ten)
    {
        int left = 0;
        int right = SoLuong - 1;

        while (left <= right)
        {
            int mid = (left + right) / 2;
            int kq = string.Compare(DS[mid].Ten, ten,
                StringComparison.OrdinalIgnoreCase);

            if (kq == 0)
                return mid;
            if (kq < 0)
                left = mid + 1;
            else
                right = mid - 1;
        }

        return -1;
    }

    public bool Xoa(string sdt)
    {
        int vt = -1;

        for (int i = 0; i < SoLuong; i++)
        {
            if (DS[i].SoDienThoai == sdt)
            {
                vt = i;
                break;
            }
        }

        if (vt == -1)
            return false;

        for (int i = vt; i < SoLuong - 1; i++)
        {
            DS[i] = DS[i + 1];
        }

        SoLuong--;
        DS[SoLuong] = null;
        return true;
    }
}

class SinhVien
{
    public string MaSV;
    public string Ten;
    public double DiemTrungBinh;

    public SinhVien(string maSV, string ten, double diem)
    {
        MaSV = maSV;
        Ten = ten;
        DiemTrungBinh = diem;
    }
}

class nodeSinhVien
{
    public SinhVien Data;
    public nodeSinhVien Left;
    public nodeSinhVien Right;

    public nodeSinhVien(SinhVien data)
    {
        Data = data;
        Left = null;
        Right = null;
    }
}

class CayNhiPhanTimKiem
{
    public nodeSinhVien Goc;

    public CayNhiPhanTimKiem()
    {
        Goc = null;
    }

    public void Them(SinhVien sv)
    {
        Goc = Them(Goc, sv);
    }

    private nodeSinhVien Them(nodeSinhVien p, SinhVien sv)
    {
        if (p == null)
            return new nodeSinhVien(sv);

        int kq = string.Compare(sv.MaSV, p.Data.MaSV,
            StringComparison.OrdinalIgnoreCase);

        if (kq < 0)
            p.Left = Them(p.Left, sv);
        else if (kq > 0)
            p.Right = Them(p.Right, sv);
        else
            Console.WriteLine("Ma sinh vien da ton tai");

        return p;
    }

    public nodeSinhVien Tim(nodeSinhVien p, string maSV)
    {
        if (p == null)
            return null;

        int kq = string.Compare(maSV, p.Data.MaSV,
            StringComparison.OrdinalIgnoreCase);

        if (kq == 0)
            return p;
        if (kq < 0)
            return Tim(p.Left, maSV);

        return Tim(p.Right, maSV);
    }

    public nodeSinhVien Tim(string maSV)
    {
        return Tim(Goc, maSV);
    }

    public nodeSinhVien TimNutNhoNhat(nodeSinhVien p)
    {
        while (p != null && p.Left != null)
            p = p.Left;

        return p;
    }

    public nodeSinhVien Xoa(nodeSinhVien p, string maSV)
    {
        if (p == null)
            return null;

        int kq = string.Compare(maSV, p.Data.MaSV,
            StringComparison.OrdinalIgnoreCase);

        if (kq < 0)
            p.Left = Xoa(p.Left, maSV);
        else if (kq > 0)
            p.Right = Xoa(p.Right, maSV);
        else
        {
            if (p.Left == null)
                return p.Right;
            if (p.Right == null)
                return p.Left;

            nodeSinhVien tam = TimNutNhoNhat(p.Right);
            p.Data = tam.Data;
            p.Right = Xoa(p.Right, tam.Data.MaSV);
        }

        return p;
    }

    public void Xoa(string maSV)
    {
        Goc = Xoa(Goc, maSV);
    }

    public void LNR(nodeSinhVien p)
    {
        if (p == null)
            return;

        LNR(p.Left);
        Console.WriteLine("{0,-15} {1,-25} {2,-10}",
            p.Data.MaSV, p.Data.Ten, p.Data.DiemTrungBinh);
        LNR(p.Right);
    }

    public void HienThi()
    {
        if (Goc == null)
        {
            Console.WriteLine("Danh sach sinh vien rong");
            return;
        }

        Console.WriteLine("{0,-15} {1,-25} {2,-10}",
            "Ma sinh vien", "Ten sinh vien", "Diem TB");
        LNR(Goc);
    }
}

class BT_Buoi06_TimKiem
{
    static DanhBa DB = new DanhBa();
    static CayNhiPhanTimKiem Cay = new CayNhiPhanTimKiem();

    static void Bai1_1()
    {
        Console.WriteLine("Bai 1 - Nhap danh sach nguoi dung:");
        DB.Nhap();
        Console.WriteLine("\nDanh sach nguoi dung:");
        DB.HienThi();
    }

    static void Bai1_2()
    {
        Console.WriteLine("Bai 1 - Tim kiem tuan tu:");
        Console.Write("Nhap ten hoac so dien thoai can tim: ");
        string tuKhoa = Console.ReadLine();

        int vt = DB.TimTuanTu(tuKhoa);

        if (vt == -1)
            Console.WriteLine("Khong tim thay nguoi dung");
        else
        {
            Console.WriteLine("Tim thay nguoi dung:");
            Console.WriteLine("Ten: " + DB.DS[vt].Ten);
            Console.WriteLine("So dien thoai: " + DB.DS[vt].SoDienThoai);
        }
    }

    static void Bai1_3()
    {
        Console.WriteLine("Bai 1 - Sap xep danh sach theo ten:");
        DB.SapXepTheoTen();
        DB.HienThi();
    }

    static void Bai1_4()
    {
        Console.WriteLine("Bai 1 - Tim kiem nhi phan:");
        Console.Write("Nhap ten nguoi dung can tim: ");
        string ten = Console.ReadLine();

        int vt = DB.TimNhiPhan(ten);

        if (vt == -1)
            Console.WriteLine("Khong tim thay nguoi dung");
        else
        {
            Console.WriteLine("Tim thay nguoi dung:");
            Console.WriteLine("Ten: " + DB.DS[vt].Ten);
            Console.WriteLine("So dien thoai: " + DB.DS[vt].SoDienThoai);
        }
    }

    static void Bai1_5()
    {
        Console.WriteLine("Bai 1 - Them nguoi dung:");
        Console.Write("Nhap ten: ");
        string ten = Console.ReadLine();
        Console.Write("Nhap so dien thoai: ");
        string sdt = Console.ReadLine();

        DB.Them(ten, sdt);
        DB.SapXepTheoTen();
        Console.WriteLine("Da them nguoi dung");
        DB.HienThi();
    }

    static void Bai1_6()
    {
        Console.WriteLine("Bai 1 - Xoa nguoi dung:");
        Console.Write("Nhap so dien thoai can xoa: ");
        string sdt = Console.ReadLine();

        if (DB.Xoa(sdt))
            Console.WriteLine("Da xoa nguoi dung");
        else
            Console.WriteLine("Khong tim thay nguoi dung");

        DB.HienThi();
    }

    static void Bai1_7()
    {
        Console.WriteLine("Bai 1 - Hien thi danh sach:");
        DB.HienThi();
    }

    static SinhVien NhapSinhVien()
    {
        Console.Write("Nhap ma sinh vien: ");
        string ma = Console.ReadLine();
        Console.Write("Nhap ten sinh vien: ");
        string ten = Console.ReadLine();
        Console.Write("Nhap diem trung binh: ");
        double diem = double.Parse(Console.ReadLine());

        return new SinhVien(ma, ten, diem);
    }

    static void Bai2_1()
    {
        Console.WriteLine("Bai 2 - Nhap danh sach sinh vien:");
        Console.Write("Nhap so luong sinh vien: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("\nSinh vien thu " + (i + 1) + ":");
            Cay.Them(NhapSinhVien());
        }

        Console.WriteLine("\nDanh sach sinh vien theo ma tang dan:");
        Cay.HienThi();
    }

    static void Bai2_2()
    {
        Console.WriteLine("Bai 2 - Them sinh vien:");
        SinhVien sv = NhapSinhVien();
        Cay.Them(sv);
        Console.WriteLine("Danh sach sinh vien:");
        Cay.HienThi();
    }

    static void Bai2_3()
    {
        Console.WriteLine("Bai 2 - Tim kiem sinh vien:");
        Console.Write("Nhap ma sinh vien can tim: ");
        string ma = Console.ReadLine();

        nodeSinhVien p = Cay.Tim(ma);

        if (p == null)
            Console.WriteLine("Khong tim thay sinh vien");
        else
        {
            Console.WriteLine("Thong tin sinh vien:");
            Console.WriteLine("Ma sinh vien: " + p.Data.MaSV);
            Console.WriteLine("Ten sinh vien: " + p.Data.Ten);
            Console.WriteLine("Diem trung binh: " + p.Data.DiemTrungBinh);
        }
    }

    static void Bai2_4()
    {
        Console.WriteLine("Bai 2 - Xoa sinh vien:");
        Console.Write("Nhap ma sinh vien can xoa: ");
        string ma = Console.ReadLine();

        if (Cay.Tim(ma) == null)
            Console.WriteLine("Khong tim thay sinh vien");
        else
        {
            Cay.Xoa(ma);
            Console.WriteLine("Da xoa sinh vien");
        }

        Console.WriteLine("\nDanh sach sinh vien sau khi xoa:");
        Cay.HienThi();
    }

    static void Bai2_5()
    {
        Console.WriteLine("Bai 2 - Hien thi danh sach sinh vien:");
        Cay.HienThi();
    }

    static void Bai1()
    {
        int chon;
        do
        {
            Console.Clear();
            Console.WriteLine("Bai 1:");
            Console.WriteLine("1. Nhap danh sach nguoi dung");
            Console.WriteLine("2. Tim kiem tuan tu");
            Console.WriteLine("3. Sap xep danh sach theo ten");
            Console.WriteLine("4. Tim kiem nhi phan");
            Console.WriteLine("5. Them nguoi dung");
            Console.WriteLine("6. Xoa nguoi dung");
            Console.WriteLine("7. Hien thi danh sach");
            Console.WriteLine("0. Thoat");
            Console.Write("Nhap lua chon: ");
            chon = int.Parse(Console.ReadLine());

            Console.Clear();
            switch (chon)
            {
                case 1: Bai1_1(); break;
                case 2: Bai1_2(); break;
                case 3: Bai1_3(); break;
                case 4: Bai1_4(); break;
                case 5: Bai1_5(); break;
                case 6: Bai1_6(); break;
                case 7: Bai1_7(); break;
                case 0: break;
                default: Console.WriteLine("Lua chon khong hop le"); break;
            }

            if (chon != 0)
            {
                Console.WriteLine("\nNhan phim bat ky de tiep tuc...");
                Console.ReadKey();
            }
        } while (chon != 0);
    }

    static void Bai2()
    {
        int chon;
        do
        {
            Console.Clear();
            Console.WriteLine("Bai 2:");
            Console.WriteLine("1. Nhap danh sach sinh vien");
            Console.WriteLine("2. Them sinh vien");
            Console.WriteLine("3. Tim kiem sinh vien");
            Console.WriteLine("4. Xoa sinh vien");
            Console.WriteLine("5. Hien thi danh sach sinh vien");
            Console.WriteLine("0. Thoat");
            Console.Write("Nhap lua chon: ");
            chon = int.Parse(Console.ReadLine());

            Console.Clear();
            switch (chon)
            {
                case 1: Bai2_1(); break;
                case 2: Bai2_2(); break;
                case 3: Bai2_3(); break;
                case 4: Bai2_4(); break;
                case 5: Bai2_5(); break;
                case 0: break;
                default: Console.WriteLine("Lua chon khong hop le"); break;
            }

            if (chon != 0)
            {
                Console.WriteLine("\nNhan phim bat ky de tiep tuc...");
                Console.ReadKey();
            }
        } while (chon != 0);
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

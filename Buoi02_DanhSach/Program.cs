using System;

class NhanVien
{
    public string MaNV;
    public string HoTen;
    public int NamSinh;
    public string PhongBan;
    public int LuongCB;
    public int Thuong;
    public int ThucLinh { get { return LuongCB + Thuong; } private set; }

    public NhanVien(string manv, String hoten, int namsinh, string phongban, int luongcb, int thuong)
    {
        MaNV = manv;
        HoTen = hoten;
        NamSinh = namsinh;
        PhongBan = phongban;
        LuongCB = luongcb;
        Thuong = thuong;
    }

    public string ThongTin()
    {
        return $"Ma NV: {MaNV} " +
               $"Ho ten: {HoTen} " +
               $"Nam sinh: {NamSinh} " +
               $"Phong ban: {PhongBan} " +
               $"Luong co ban: {LuongCB} " +
               $"Thuong: {Thuong} " +
               $"Thuc linh: {ThucLinh}";
    }
}

class DSNhanVien
{
    public static NhanVien[] DS = new NhanVien[4];
    private static int ViTri = 0;

    public void ThemNV(NhanVien a)
    {
        if (ViTri == 4)
            return;
        DS[ViTri] = a;
        ViTri++;
    }

    public void HienThi()
    {
        foreach (NhanVien a in DS)
        {
            if (a != null)
                Console.WriteLine(a.ThongTin());
        }
    }

    public int TongTL()
    {
        int T = 0;
        foreach (NhanVien a in DS)
            T += a.ThucLinh;
        return T;
    }

    public int LuongCBThap()
    {
        int min = DS[0].LuongCB;
        foreach (NhanVien a in DS)
            min = a.LuongCB < min ? a.LuongCB : min;
        return min;
    }

    public int SLTheoThuong(int t)
    {
        int SL = 0;
        foreach (NhanVien a in DS)
            SL += a.Thuong >= 1200000 ? 1 : 0;
        return SL;
    }

    public void CapNhatLuong(int t)
    {
        foreach (NhanVien a in DS)
            a.LuongCB = (a.LuongCB * 105) / 100;
    }
}

class node
{
    public int Data;
    public node Next;

    public node(int data)
    {
        Data = data;
        Next = null;
    }
}

class LinkList
{
    public node Head;
    public node Tail;

    public LinkList()
    {
        Head = null;
        Tail = null;
    }

    public bool KTnull()
    {
        return Head == null ? true : false;
    }

    public void Them(int x)
    {
        if (KTnull())
        {
            Head = new node(x);
            Tail = Head;
        }
        else
        {
            node n = new node(x);
            Tail.Next = n;
            Tail = n;
        }
    }

    public int Duyet(int x)
    {
        if (KTnull())
            return 0;


        node P = Head;
        while (x > 0 && P.Next != null)
        {
            P = P.Next;
            x--;
        }

        return x == 0 ? P.Data : Tail.Data;
    }

    public void Xoa(int x)
    {
        if (KTnull())
            return;
        else if (x == 0)
            Head = Head.Next;
        else
        {
            node P = Head;
            while (x > 1 && P.Next != null)
            {
                P = P.Next;
                x--;
            }
            if (P.Next == null)
                return;
            if (P.Next == Tail)
                Tail = P;
            P.Next = P.Next.Next;
        }
    }
}

class BT_Chuong4
{
    static void Bai1()
    {
        Console.WriteLine("Bài 1:");
        Console.Write("Nhập n: ");
        int n = int.Parse(Console.ReadLine());
        int[] arr = new int[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Nhập số thứ {i + 1}: ");
            arr[i] = int.Parse(Console.ReadLine());
        }
        Console.WriteLine("Mảng đã nhập: ");
        foreach (int i in arr)
            Console.Write($"{i} ");
        Console.Write("\nNhập vị trí cần chèn: ");
        int a = int.Parse(Console.ReadLine());
        if (a < 0 || a > n)
        {
            Console.WriteLine("Sai vị trí");
            return;
        }
        else
        {
            Console.Write("Nhập số cần chèn: ");
            int b = int.Parse(Console.ReadLine());
            for (int i = n - 1; i >= a - 1; i--)
                arr[i] = i != a - 1 ? arr[i - 1] : b;
            Console.WriteLine("Mảng sau chèn: ");
            foreach (int i in arr)
                Console.Write($"{i} ");
        }
    }

    static void Bai2()
    {
        Console.WriteLine("Bài 2:");
        DSNhanVien a1 = new DSNhanVien();
        a1.ThemNV(new NhanVien("01", "A", 2001, "A1", 2000000, 1000000));
        a1.ThemNV(new NhanVien("02", "B", 2002, "B2", 1000000, 1200000));
        a1.ThemNV(new NhanVien("03", "C", 2003, "C3", 1200000, 1000000));
        a1.ThemNV(new NhanVien("04", "D", 2004, "D4", 1000000, 1200000));
        Console.WriteLine("Danh sách nhân viên: ");
        a1.HienThi();
        Console.WriteLine($"Tổng thực lĩnh của toàn bộ NV: {a1.TongTL()}");
        Console.WriteLine("Danh sách nhân viên có mức lương CB thấp nhất: ");
        int min = a1.LuongCBThap();
        foreach (NhanVien a in DSNhanVien.DS)
        {
            if (a != null && a.LuongCB == min)
                Console.WriteLine(a.ThongTin());
        }
        Console.WriteLine($"Số lượng NV có thưởng >= 1200000: {a1.SLTheoThuong(1200000)}");
        Console.WriteLine("Tăng lương cơ bản 5%: ");
        a1.CapNhatLuong(5);
        a1.HienThi();
    }

    static void Bai3()
    {
        Console.WriteLine("Bài 3:");
        Console.Write("Nhập n: ");
        int n = int.Parse(Console.ReadLine());
        int[,] MaTran = new int[n, n];
        Random rd = new Random();
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; MaTran[i, j++] = rd.Next(1, 101)) ;
        int Tong = 0;
        int min = 101;
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                int a = MaTran[i, j];
                Console.Write(a + "\t");
                Tong += a;
                min = a < min ? a : min;
            }
            Console.WriteLine();
        }
        Console.WriteLine("Tổng các phần tử trong ma trận là: " + Tong);
        Console.WriteLine("Phần tử dương nhỏ nhất trong ma trận là: " + min);
        int TongPhu = 0;
        for (int i = 0; i < n; i++)
            TongPhu += MaTran[i, n - 1 - i];
        Console.WriteLine("Tổng đường chéo phụ là: " + TongPhu);
        int b = 0;
        bool c = true;
        for (int i = 0; i < n; i++)
        {
            if (MaTran[i, i] > b)
            {
                b = MaTran[i, i];
                c = true;
            }
            else
            {
                c = false;
                break;
            }
        }
        Console.WriteLine(c ? "Đường chéo chính tăng" : "Đường chéo chính không tăng");
    }

    static void Bai4()
    {
        Console.WriteLine("Bài 4:");
        Console.Write("Nhập n: ");
        int n = int.Parse(Console.ReadLine());
        LinkList DSSo = new LinkList();
        Random rd = new Random();
        for (int i = 0; i < n; i++)
            DSSo.Them(rd.Next(1, 10));
        Console.WriteLine("Danh sach " + n + " so la:");
        for (int i = 0; i < n; i++)
            Console.Write(DSSo.Duyet(i) + " ");
        Console.Write("\nNhập x: ");
        int x = int.Parse(Console.ReadLine());
        int min = int.MaxValue;
        int Bangx = 0;
        for (int i = 0; i < n; i++)
        {
            int j = DSSo.Duyet(i);
            min = min > j && j > 0 ? j : min;
            if (x == j)
            {
                Bangx++;
                if (Bangx == 1)
                {
                    DSSo.Xoa(i);
                }
            }
        }
        Console.WriteLine("Co " + Bangx + " so = x");
        Console.WriteLine("Phan tu duong nho nhat la " + min);
        Console.WriteLine("Danh sach sau xoa la:");
        for (int i = 0; i < n - 1; i++)
            Console.Write(DSSo.Duyet(i) + " ");
    }

    static bool SNT(int n)
    {
        if (n < 2) return false;

        for (int i = 2; i <= Math.Sqrt(n); i++)
        {
            if (n % i == 0)
                return false;
        }

        return true;
    }

    static void Bai5()
    {
        Console.WriteLine("Bài 5:");
        Console.Write("Nhập n: ");
        int n = int.Parse(Console.ReadLine());
        LinkList DSSo = new LinkList();
        Random rd = new Random();
        for (int i = 0; i < n; i++)
            DSSo.Them(rd.Next(-10, 10));
        Console.WriteLine("Danh sach " + n + " so la:");
        for (int i = 0; i < n; i++)
            Console.Write(DSSo.Duyet(i) + " ");
        Console.Write("\nNhập x: ");
        int x = int.Parse(Console.ReadLine());
        int max = int.MinValue;
        int min = int.MaxValue;
        int Tong = 0;
        int SoNT = 0;
        int SoBangx = 0;
        int SoDuong = 0;
        int SoAm = 0;
        int SoBang0 = 0;
        for (int i = 0; i < n; i++)
        {
            int j = DSSo.Duyet(i);
            min = min > j && j > 0 ? j : min;
            max = max < j ? j : max;
            Tong += j;
            if (SNT(j))
                SoNT++;
            if (j == x)
                SoBangx++;
            if (j > 0) SoDuong++;
            else if (j < 0) SoAm++;
            else SoBang0++;
        }
        Console.WriteLine("So lon nhat la: " + max + " ,So duong nho nhat la: " + min);
        Console.WriteLine("Tong cac phan tu: " + Tong);
        Console.WriteLine("Co: " + SoNT + " so nguyen to");
        Console.WriteLine($"Co {SoAm} so am, {SoDuong} so duong, {SoBang0} so bang 0");
        Console.WriteLine("Co " + SoBangx + " so bang x");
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

        Console.Clear();
        Bai3();
        Console.ReadKey();

        Console.Clear();
        Bai4();
        Console.ReadKey();

        Console.Clear();
        Bai5();
        Console.ReadKey();
    }
}


using System;

class TrinhDuyet
{
    public Stack<string> Back = new Stack<string>();
    public Stack<string> Forward = new Stack<string>();
    public string HienTai = null;

    public void TruyCap(string trang)
    {
        if (HienTai != null)
            Back.Push(HienTai);
        HienTai = trang;
        Forward.Clear();
    }

    public void QuayLai()
    {
        if (Back.Count == 0)
        {
            Console.WriteLine("Không thể quay lại");
            return;
        }
        Forward.Push(HienTai);
        HienTai = Back.Pop();
    }

    public void ChuyenTiep()
    {
        if (Forward.Count == 0)
        {
            Console.WriteLine("Không thể chuyển tiếp");
            return;
        }
        Back.Push(HienTai);
        HienTai = Forward.Pop();
    }
}

class KhungNganXep
{
    public string TenHam;
    public int ThamSo;
    public string DiaChiTraVe;

    public KhungNganXep(string tenham, int thamso, string diachitrave)
    {
        TenHam = tenham;
        ThamSo = thamso;
        DiaChiTraVe = diachitrave;
    }

    public string ThongTin()
    {
        return $"Ham: {TenHam} " +
               $"Tham so: {ThamSo} " +
               $"Tra ve: {DiaChiTraVe}";
    }
}

class GoiTin
{
    public int Ma;
    public int KichThuoc;

    public GoiTin(int ma, int kichthuoc)
    {
        Ma = ma;
        KichThuoc = kichthuoc;
    }

    public string ThongTin()
    {
        return $"Goi tin {Ma} - Kich thuoc: {KichThuoc}";
    }
}

class KhachHang
{
    public string Ten;
    public string LoaiDV;
    public string GioDen;

    public KhachHang(string ten, string loaidv)
    {
        Ten = ten;
        LoaiDV = loaidv;
        GioDen = DateTime.Now.ToString("HH:mm:ss");
    }

    public string ThongTin()
    {
        return $"Ten: {Ten} " +
               $"Dich vu: {LoaiDV} " +
               $"Gio den: {GioDen}";
    }
}

class BT_Chuong5
{
    static string KTNgoac(string x)
    {
        Stack<char> ToanTu = new Stack<char>();
        bool BTDung = true;
        foreach (char s in x)
        {
            if (s == '{' || s == '(' || s == '[')
                ToanTu.Push(s);
            if (s == '}')
                BTDung = ToanTu.Pop() == '{' ? true : false;
            else if (s == ')')
                BTDung = ToanTu.Pop() == '(' ? true : false;
            else if (s == ']')
                BTDung = ToanTu.Pop() == '[' ? true : false;
            if (!BTDung)
                return "Bieu thuc sai";
        }
        if (ToanTu.Count() == 0)
            return "Bieu thuc dung";
        return "Bieu thuc sai";
    }

    static void Bai1()
    {
        Console.WriteLine("Bai 1:");
        string BieuThuc1 = "{(1-1)+9*3}-[2-4]";
        string BieuThuc2 = "{([1-1+9*3}-2-4]";
        Console.WriteLine("Bieu thuc 1 la: " + BieuThuc1);
        Console.WriteLine(KTNgoac(BieuThuc1));
        Console.WriteLine("Bieu thuc 2 la: " + BieuThuc2);
        Console.WriteLine(KTNgoac(BieuThuc2));
    }

    static void Bai2()
    {
        Console.WriteLine("Bài 2:");
        TrinhDuyet td = new TrinhDuyet();
        int chon;
        do
        {
            Console.WriteLine("1. Truy cập trang mới");
            Console.WriteLine("2. Back");
            Console.WriteLine("3. Forward");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn: ");
            chon = int.Parse(Console.ReadLine());
            if (chon == 1)
            {
                Console.Write("Nhập địa chỉ trang: ");
                td.TruyCap(Console.ReadLine());
            }
            else if (chon == 2)
                td.QuayLai();
            else if (chon == 3)
                td.ChuyenTiep();
            Console.WriteLine("Trang hiện tại: " + (td.HienTai == null ? "(chưa có)" : td.HienTai));
            Console.WriteLine("Stack Back: " + td.Back.Count + ", Stack Forward: " + td.Forward.Count);
        } while (chon != 0);
    }

    static void Bai3()
    {
        Console.WriteLine("Bài 3:");
        Stack<KhungNganXep> st = new Stack<KhungNganXep>();
        st.Push(new KhungNganXep("main", 0, "He dieu hanh"));
        int chon = -1;
        while (st.Count > 0 && chon != 0)
        {
            Console.WriteLine("Stack hiện tại (đỉnh -> đáy):");
            foreach (KhungNganXep kn in st)
                Console.WriteLine(kn.ThongTin());
            Console.WriteLine("1. Gọi hàm");
            Console.WriteLine("2. Kết thúc hàm đang chạy");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn: ");
            chon = int.Parse(Console.ReadLine());
            if (chon == 1)
            {
                Console.Write("Nhập tên hàm: ");
                string ten = Console.ReadLine();
                Console.Write("Nhập tham số: ");
                int ts = int.Parse(Console.ReadLine());
                st.Push(new KhungNganXep(ten, ts, st.Peek().TenHam));
            }
            else if (chon == 2)
            {
                KhungNganXep k = st.Pop();
                Console.WriteLine("Hàm " + k.TenHam + " kết thúc, quay về " + k.DiaChiTraVe);
            }
        }
        if (st.Count == 0)
            Console.WriteLine("Chương trình kết thúc");
    }

    static void Bai4()
    {
        Console.WriteLine("Bài 4:");
        Queue<string> q = new Queue<string>();
        int chon;
        do
        {
            Console.WriteLine("1. Thêm yêu cầu in");
            Console.WriteLine("2. Xử lý yêu cầu in");
            Console.WriteLine("3. Hiển thị hàng đợi");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn: ");
            chon = int.Parse(Console.ReadLine());
            if (chon == 1)
            {
                Console.Write("Nhập tên tài liệu: ");
                q.Enqueue(Console.ReadLine());
            }
            else if (chon == 2)
            {
                if (q.Count == 0)
                    Console.WriteLine("Hàng đợi trống");
                else
                    Console.WriteLine("Đang in: " + q.Dequeue());
            }
            else if (chon == 3)
            {
                Console.WriteLine("Hàng đợi có " + q.Count + " yêu cầu:");
                foreach (string s in q)
                    Console.WriteLine(s);
            }
        } while (chon != 0);
    }

    static void Bai5()
    {
        Console.WriteLine("Bài 5:");
        Console.Write("Nhập số gói tin: ");
        int n = int.Parse(Console.ReadLine());
        Queue<GoiTin> q = new Queue<GoiTin>();
        Random rd = new Random();
        for (int i = 1; i <= n; i++)
        {
            GoiTin g = new GoiTin(i, rd.Next(1, 101));
            q.Enqueue(g);
            Console.WriteLine("Đã gửi: " + g.ThongTin());
        }
        Console.WriteLine("Xử lý các gói tin:");
        while (q.Count > 0)
            Console.WriteLine("Đã xử lý: " + q.Dequeue().ThongTin());
    }

    static void Bai6()
    {
        Console.WriteLine("Bài 6:");
        Queue<KhachHang> q = new Queue<KhachHang>();
        int chon;
        do
        {
            Console.WriteLine("1. Khách mới đến");
            Console.WriteLine("2. Phục vụ khách");
            Console.WriteLine("3. Hiển thị hàng đợi");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn: ");
            chon = int.Parse(Console.ReadLine());
            if (chon == 1)
            {
                Console.Write("Nhập tên khách: ");
                string ten = Console.ReadLine();
                Console.Write("Nhập loại dịch vụ: ");
                string dv = Console.ReadLine();
                q.Enqueue(new KhachHang(ten, dv));
            }
            else if (chon == 2)
            {
                if (q.Count == 0)
                    Console.WriteLine("Không có khách đang chờ");
                else
                    Console.WriteLine("Đang phục vụ: " + q.Dequeue().ThongTin());
            }
            else if (chon == 3)
            {
                Console.WriteLine("Có " + q.Count + " khách đang chờ:");
                foreach (KhachHang k in q)
                    Console.WriteLine(k.ThongTin());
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

        Console.Clear();
        Bai3();
        Console.ReadKey();

        Console.Clear();
        Bai4();
        Console.ReadKey();

        Console.Clear();
        Bai5();
        Console.ReadKey();

        Console.Clear();
        Bai6();
        Console.ReadKey();
    }
}

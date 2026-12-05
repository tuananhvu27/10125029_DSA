using System;

class node
{
    public int Data;
    public node Left;
    public node Right;

    public node(int data)
    {
        Data = data;
        Left = null;
        Right = null;
    }
}

class CayNhiPhan
{
    public node Goc;

    public CayNhiPhan()
    {
        Goc = null;
    }

    public void TaoCayMau()
    {
        Goc = new node(10);
        Goc.Left = new node(5);
        Goc.Right = new node(8);
        Goc.Left.Left = new node(4);
        Goc.Left.Right = new node(7);
        Goc.Right.Left = new node(6);
        Goc.Right.Right = new node(9);
        Goc.Left.Left.Left = new node(2);
        Goc.Left.Left.Right = new node(3);
    }

    public int DemNut(node p)
    {
        if (p == null)
            return 0;
        return 1 + DemNut(p.Left) + DemNut(p.Right);
    }

    public int TongNut(node p)
    {
        if (p == null)
            return 0;
        return p.Data + TongNut(p.Left) + TongNut(p.Right);
    }

    public void HienThiChan(node p)
    {
        if (p == null)
            return;
        if (p.Data % 2 == 0)
            Console.Write(p.Data + " ");
        HienThiChan(p.Left);
        HienThiChan(p.Right);
    }

    public int DemChan(node p)
    {
        if (p == null)
            return 0;
        return (p.Data % 2 == 0 ? 1 : 0) + DemChan(p.Left) + DemChan(p.Right);
    }

    public node Tim(node p, int x)
    {
        if (p == null || p.Data == x)
            return p;
        if (x < p.Data)
            return Tim(p.Left, x);
        return Tim(p.Right, x);
    }

    public int DemCon(node p)
    {
        int d = 0;
        if (p.Left != null)
            d++;
        if (p.Right != null)
            d++;
        return d;
    }

    public void NLR(node p)
    {
        if (p == null)
            return;
        Console.Write(p.Data + " ");
        NLR(p.Left);
        NLR(p.Right);
    }

    public void LNR(node p)
    {
        if (p == null)
            return;
        LNR(p.Left);
        Console.Write(p.Data + " ");
        LNR(p.Right);
    }

    public void LRN(node p)
    {
        if (p == null)
            return;
        LRN(p.Left);
        LRN(p.Right);
        Console.Write(p.Data + " ");
    }
}

class BT_Chuong6
{
    static CayNhiPhan Cay = new CayNhiPhan();

    static void Bai1()
    {
        Console.WriteLine("Bài 1:");
        Console.WriteLine("Số nút trên cây: " + Cay.DemNut(Cay.Goc));
    }

    static void Bai2()
    {
        Console.WriteLine("Bài 2:");
        Console.WriteLine("Tổng giá trị các nút: " + Cay.TongNut(Cay.Goc));
    }

    static void Bai3()
    {
        Console.WriteLine("Bài 3:");
        Console.WriteLine("Giá trị các nút trên cây: ");
        Cay.NLR(Cay.Goc);
    }

    static void Bai4()
    {
        Console.WriteLine("Bài 4:");
        Console.WriteLine("Các nút có giá trị chẵn: ");
        Cay.HienThiChan(Cay.Goc);
    }

    static void Bai5()
    {
        Console.WriteLine("Bài 5:");
        Console.WriteLine("Số nút có giá trị chẵn: " + Cay.DemChan(Cay.Goc));
    }

    static void Bai6()
    {
        Console.WriteLine("Bài 6:");
        Console.Write("Nhập giá trị nút: ");
        int x = int.Parse(Console.ReadLine());
        node p = Cay.Tim(Cay.Goc, x);
        if (p == null)
            Console.WriteLine("Không có nút " + x + " trên cây");
        else
            Console.WriteLine("Nút " + x + " có " + Cay.DemCon(p) + " con");
    }

    static void Bai7()
    {
        Console.WriteLine("Bài 7:");
        if (Cay.Goc.Left == null)
        {
            Console.WriteLine("Cây không có cây con trái");
            return;
        }
        Console.WriteLine("Các nút trên cây con trái: ");
        Cay.NLR(Cay.Goc.Left);
    }

    static void Bai8()
    {
        Console.WriteLine("Bài 8:");
        Console.Write("NLR: ");
        Cay.NLR(Cay.Goc);
        Console.Write("\nLNR: ");
        Cay.LNR(Cay.Goc);
        Console.Write("\nLRN: ");
        Cay.LRN(Cay.Goc);
    }

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Cay.TaoCayMau();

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

        Console.Clear();
        Bai7();
        Console.ReadKey();

        Console.Clear();
        Bai8();
        Console.ReadKey();
    }
}

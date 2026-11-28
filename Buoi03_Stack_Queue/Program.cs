using System;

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

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Clear();
        Bai1();
        Console.ReadKey();

    }
}

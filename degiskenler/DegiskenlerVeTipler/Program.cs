namespace DegiskenlerVeTipler;

class Program
{
    static void Main(string[] args)
    {

        Console.WriteLine("");

        byte b = 5;
        sbyte c = 5;

        short s = 5;
        ushort us = 5;
        Int16 i16 = 2;
        int i = 2;
        Int32 i32 = 2;
        Int64 i64 = 2;

        uint ui = 2;
        long l = 4;
        ulong ul = 4;

        float f = 5;
        double d = 5;
        decimal de = 5;

        char ch = '2';
        string str = "Acelya";
        bool b1 = true;
        bool b2 = false;

        DateTime dt = DateTime.Now;
        Console.WriteLine(dt);

        object o1 = "x";
        object o2 = 'y';
        object o3 = 4;
        object o4 = 4.3;
        Console.WriteLine(o1);

        // string ifadeler
        string str1 = string.Empty;
        str1 = "Acelya kaya";
        string ad = "Acelya";
        string soyad = "Kaya";
        string tamIsim = ad + " " + soyad;
        Console.WriteLine(tamIsim);

        // integer tanımlama şekilleri
        int integer1 = 5;
        int integer2 = 3;
        int integer3 = integer1 * integer2;
        Console.WriteLine(integer3);

        // boolean
        bool bool1 = 10 < 2;
        Console.WriteLine(bool1);

        // değişken dönüşümleri
        string str20 = "20";
        int int20 = 20;
        string yeniDeger = str20 + int20.ToString();
        Console.WriteLine(yeniDeger);
        int int21 = int20 + Convert.ToInt32(str20);
        Console.WriteLine(int21);
        int int22 = int20 + int.Parse(str20); // string ifadeyi integer'a

        Console.WriteLine(int22);

        // datetime
        string datetime = DateTime.Now.ToString("dd.MM.yyyy");
        Console.WriteLine(datetime);
        string datetime2 = DateTime.Now.ToString("dd/MM/yyyy");
        Console.WriteLine(datetime2);
        string hour = DateTime.Now.ToString("HH:mm");
        Console.WriteLine(hour);

    }
}
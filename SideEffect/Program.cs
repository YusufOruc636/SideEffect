using System;

class Program
{
    static void RefDegistir(ref int x, ref decimal y, ref double z)
    {
        x += 5;
        y += 5.5m;
        z += 2.5;

        Console.WriteLine($"Metot icinde x={x}, y={y}, z={z}");
    }
    static void Main()
    {
        Console.WriteLine("SIDE EFFECT ORNEKLERI\n");

        // 1️⃣ INT (Value Type)
        int a = 10;
        int b = a; // kopya oluşur

        b = 50;

        Console.WriteLine("---------");  
        Console.WriteLine("a: " + a);
        Console.WriteLine("b: " + b);
        Console.WriteLine("Side effect yok (value type)\n"); // a değişmedi, b değişti o yuzden side effect yok


        // 2️⃣ STRING
        string s1 = "Yusuf";
        string s2 = s1;

        s2 = "Ahmet";

        Console.WriteLine("-----------");
        Console.WriteLine("s1: " + s1);
        Console.WriteLine("s2: " + s2);
        Console.WriteLine("Side effect yok (immutable)\n"); // strıng normalde refarens tiplidir ama immutable olduğu için side effect olmaz


        // 3️⃣ ARRAY
        int[] dizi1 = { 1, 2, 3 };
        int[] dizi2 = dizi1;

        dizi2[0] = 100;

        Console.WriteLine("------------------");
        Console.WriteLine("dizi1[0]: " + dizi1[0]);
        Console.WriteLine("dizi2[0]: " + dizi2[0]);
        Console.WriteLine("Side effect var (reference type)\n");// dizi1 ve dizi2 aynı referansı tutar, bu yüzden dizi2'de yapılan değişiklik dizi1'i de etkiler


        // 4️⃣ CLASS
        Person p1 = new Person();
        p1.Name = "Ali";

        Person p2 = p1;

        p2.Name = "Mehmet";

        Console.WriteLine("-----------------");
        Console.WriteLine("p1.Name: " + p1.Name);
        Console.WriteLine("p2.Name: " + p2.Name); 
        Console.WriteLine("Side effect var (reference type)"); // p1 ve p2 aynı referansı tutar, bu yüzden p2'de yapılan değişiklik p1'i de etkiler


        int x = 5;
        decimal y = 10.5m;
        double z = 20.5;

        // Ref ile gönderim
        RefDegistir(ref x, ref y, ref z);
        Console.WriteLine("Ref ile gönderim (side effect var):");
        Console.WriteLine($"x={x}, y={y}, z={z}");
    }
}
// ımmutable: değeri değiştirilemeyen, string, datetime,int,double,bool,char gibi türler ımmutable'dır.
// mutable: değeri değiştirilebilen, array, class,list gibi türler mutable'dır.
/*Mutable (değişebilir) veri tipleri birden fazla thread tarafından aynı anda değiştirildiğinde
"race condition"(yarış durumu) oluşabilir.Race condition, birden fazla işlemin aynı veriye 
eş zamanlı erişip değiştirmeye çalışması sonucu beklenmeyen veya hatalı sonuçlar üretir.* ucak koltugunun rezarvasyon ornegını anlatmıstınız burada*/


class Person
{
    public string Name;
}


using System;
using System.Linq;

class Program
{
    static void Main()
    {
        // 1 - 10 adet tam sayı verisi alacak dizi
        int[] sayilar = new int[10];

        // 2 - For ile doldur, Foreach ile yazdır
        for (int i = 0; i < sayilar.Length; i++)
        {
            Console.Write($"{i + 1}. sayıyı giriniz: ");
            sayilar[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("\n--- Girilen Sayılar ---");
        foreach (int s in sayilar)
        {
            Console.Write(s + " ");
        }
        Console.WriteLine();

        // 3 - Kullanıcıdan yeni bir değer al ve 11. eleman olarak ekle
        Console.Write("\nYeni bir sayı giriniz (11. eleman): ");
        int yeniSayi = int.Parse(Console.ReadLine());

        // Array.Resize ile boyutu artırıyoruz
        Array.Resize(ref sayilar, sayilar.Length + 1);
        sayilar[sayilar.Length - 1] = yeniSayi;

        // 4 - Büyükten küçüğe sıralayıp yazdır
        Console.WriteLine("\n--- Büyükten Küçüğe Sıralı ---");
        int[] sirali = sayilar.OrderByDescending(x => x).ToArray();
        foreach (int s in sirali)
        {
            Console.Write(s + " ");
        }
    }
}

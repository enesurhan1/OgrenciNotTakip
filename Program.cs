using System;

namespace OgrenciNotTakip
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = 0;
            while (true)
            {
                Console.Write("Kac ogrenci girilecek: ");
                if (int.TryParse(Console.ReadLine(), out n) && n > 0)
                {
                    break;
                }
                Console.WriteLine("Hatali giris, pozitif sayi girin.");
            }

            string[] ad = new string[n];
            // 0. sutun vize, 1. sutun final notu
            int[,] notlar = new int[n, 2];
            double[] ort = new double[n];
            string[] harf = new string[n];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("\n" + (i + 1) + ". ogrenci:");

                while (true)
                {
                    Console.Write("Adi: ");
                    string giris = Console.ReadLine();
                    int s;
                    if (int.TryParse(giris, out s) || string.IsNullOrWhiteSpace(giris))
                    {
                        Console.WriteLine("Isim hatali!");
                    }
                    else
                    {
                        ad[i] = giris.ToUpper();
                        break;
                    }
                }

                while (true)
                {
                    Console.Write("Vize: ");
                    int v;
                    if (int.TryParse(Console.ReadLine(), out v) && v >= 0 && v <= 100)
                    {
                        notlar[i, 0] = v;
                        break;
                    }
                    Console.WriteLine("0-100 arasi girin!");
                }

                while (true)
                {
                    Console.Write("Final: ");
                    int f;
                    if (int.TryParse(Console.ReadLine(), out f) && f >= 0 && f <= 100)
                    {
                        notlar[i, 1] = f;
                        break;
                    }
                    Console.WriteLine("0-100 arasi girin!");
                }

                // vize %40 final %60
                ort[i] = (notlar[i, 0] * 0.4) + (notlar[i, 1] * 0.6);

                if (ort[i] >= 85) harf[i] = "AA";
                else if (ort[i] >= 70) harf[i] = "BB";
                else if (ort[i] >= 50) harf[i] = "CC";
                else harf[i] = "FF";
            }

            Console.WriteLine("\n--- OGRENCI LISTESI ---");
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine(ad[i] + " | Vize: " + notlar[i, 0] + " | Final: " + notlar[i, 1] + " | Ort: " + ort[i].ToString("0.00") + " | Harf: " + harf[i]);
            }
  Console.Write("\nAranacak isim: ");
            string aranan = Console.ReadLine().Trim().ToUpper();
            bool bulundu = false;
            for (int i = 0; i < n; i++)
            {
                if (ad[i].Contains(aranan))
                {
                    Console.WriteLine(ad[i] + " | Ort: " + ort[i].ToString("0.00") + " | Harf: " + harf[i]);
                    bulundu = true;
                }
            }
            if (!bulundu) Console.WriteLine("Ogrenci bulunamadi.");
             // dizi metotlariyla buyukten kucuge siralama
            Array.Sort(ort, ad);
            Array.Reverse(ort);
            Array.Reverse(ad);

            Console.WriteLine("\n--- BASARI SIRALAMASI ---");
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine((i + 1) + ". " + ad[i] + " : " + ort[i].ToString("0.00"));
            }
            Console.WriteLine("\nEn Yuksek: " + ad[0] + " (" + ort[0].ToString("0.00") + ")");
            Console.WriteLine("En Dusuk: " + ad[n - 1] + " (" + ort[n - 1].ToString("0.00") + ")");
            // ozyinelemeli metotlarla hesaplama
            double toplam = ToplamBul(ort, 0);
            double sinifOrt = toplam / n;
            int gecenSayisi = GecenSay(ort, 0);

            Console.WriteLine("\nSinif Ortalamasi: " + sinifOrt.ToString("0.00"));
            Console.WriteLine("Gecen Ogrenci Sayisi: " + gecenSayisi);

            Console.ReadLine();
        }

        static double ToplamBul(double[] dizi, int i)
        {
            if (i == dizi.Length) return 0;
            return dizi[i] + ToplamBul(dizi, i + 1);
        }

        static int GecenSay(double[] dizi, int i)
        {
            if (i == dizi.Length) return 0;
            if (dizi[i] >= 50) return 1 + GecenSay(dizi, i + 1);
            return GecenSay(dizi, i + 1);
        }
    }
}

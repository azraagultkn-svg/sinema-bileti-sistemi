
using System;

namespace SinemaBileti
{
    internal static class Rapor
    {
        // 1. Bilet arama
        public static void AraBilet()
        {
            Console.Write("Aranacak ad veya seans kodu: ");
            string aranan = (Console.ReadLine() ?? "").Trim();

            bool bulundu = false;

            for (int i = 0; i < Veri.BiletSayisi; i++)
            {
                if (Veri.IzleyiciAdlari[i].Contains(
                        aranan, StringComparison.OrdinalIgnoreCase) ||
                    Veri.SeansKodlari[i].Contains(
                        aranan, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine(
                        $"{Veri.IzleyiciAdlari[i]} - " +
                        $"{Veri.SeansKodlari[i]} - " +
                        $"{Veri.Tutarlar[i]:F2} TL");

                    bulundu = true;
                }
            }

            if (!bulundu)
                Console.WriteLine("Kayıt bulunamadı.");
        }

        // 2. Salon hasılatı
        public static void SalonDokumu()
        {
            int[] salonlar = { 1, 2, 3 };

            foreach (int salon in salonlar)
            {
                double toplam = 0;

                for (int i = 0; i < Veri.BiletSayisi; i++)
                {
                    if (Veri.SeansKodlari[i].StartsWith("S" + salon + "-"))
                    {
                        toplam += Veri.Tutarlar[i];
                    }
                }

                Console.WriteLine(
                    $"Salon {salon} hasılatı: {toplam:F2} TL");
            }
        }

        // 3. Tutara göre sıralama
        public static void SiralaVeYazdir()
        {
            double[] kopya = new double[Veri.BiletSayisi];

            Array.Copy(Veri.Tutarlar, kopya, Veri.BiletSayisi);
            Array.Sort(kopya);

            Console.WriteLine("Tutarlar (küçükten büyüğe):");

            foreach (double t in kopya)
            {
                Console.WriteLine($"{t:F2} TL");
            }
        }

        // 4. Grup alımı
        public static void GrupAlimi()
        {
            Console.Write("Grup kişi sayısı (1-50): ");

            if (!int.TryParse(Console.ReadLine(), out int kisi)
                || kisi < 1 || kisi > 50)
            {
                Console.WriteLine("Geçersiz kişi sayısı!");
                return;
            }

            double toplam = GrupFiyat(kisi, Veri.TamBiletFiyati);

            Console.WriteLine(
                $"{kisi} kişilik grup toplamı: {toplam:F2} TL");
        }

        // 5. Özyinelemeli grup fiyatı
        // Her ek bilette %5 indirim, en fazla %25
        public static double GrupFiyat(int kisi, double birim)
        {
            if (kisi == 0)
                return 0;

            double oran = Math.Min((kisi - 1) * 0.05, 0.25);

            return birim * (1 - oran) +
                   GrupFiyat(kisi - 1, birim);
        }
        // 6. Bilet istatistikleri
        public static void BiletIstatistikleri()
        {
            if (Veri.BiletSayisi == 0)
            {
                Console.WriteLine("Bilet kaydı bulunamadı.");
                return;
            }

            double toplam = 0;
            double enYuksek = Veri.Tutarlar[0];
            double enDusuk = Veri.Tutarlar[0];

            for (int i = 0; i < Veri.BiletSayisi; i++)
            {
                double tutar = Veri.Tutarlar[i];

                toplam += tutar;

                if (tutar > enYuksek)
                    enYuksek = tutar;

                if (tutar < enDusuk)
                    enDusuk = tutar;
            }

            double ortalama = toplam / Veri.BiletSayisi;

            Console.WriteLine("\n--- Bilet İstatistikleri ---");
            Console.WriteLine($"Toplam bilet: {Veri.BiletSayisi}");
            Console.WriteLine($"Toplam hasılat: {toplam:F2} TL");
            Console.WriteLine($"En yüksek bilet: {enYuksek:F2} TL");
            Console.WriteLine($"En düşük bilet: {enDusuk:F2} TL");
            Console.WriteLine($"Ortalama bilet: {ortalama:F2} TL");
        }
    }
}

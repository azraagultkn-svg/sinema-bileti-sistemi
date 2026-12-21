using System;

namespace SinemaBileti
{
    internal static class BiletIslemleri
    {
        // Bilet kapasitesini kontrol eder ve bilet bilgilerini kaydeder.
        public static bool BiletKaydet(string ad, string seansKodu, double tutar)
        {
            if (string.IsNullOrWhiteSpace(ad))
            {
                Console.WriteLine("İzleyici adı boş bırakılamaz.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(seansKodu))
            {
                Console.WriteLine("Seans kodu boş bırakılamaz.");
                return false;
            }

            if (!double.IsFinite(tutar) || tutar <= 0)
            {
                Console.WriteLine("Geçersiz bilet tutarı.");
                return false;
            }
            if (Veri.BiletSayisi >= Veri.MaxBilet)
            {
                Console.WriteLine("Bilet kapasitesi doldu.");
                return false;
            }

            int i = Veri.BiletSayisi;

            Veri.IzleyiciAdlari[i] = ad;
            Veri.SeansKodlari[i] = seansKodu;
            Veri.Tutarlar[i] = tutar;

            Veri.BiletSayisi++;

            Console.WriteLine($"Bilet kesildi: {ad}, {seansKodu}, Tutar: {tutar:F2} TL");

            return true;
        }
        
       // İzleyici adına göre bilet arar ve bulunan bilet bilgilerini gösterir.
        public static void BiletAra()
        {
            Console.Write("Aranacak izleyici adı: ");
            string arananAd = Console.ReadLine() ?? "";

            bool bulundu = false;

            for (int i = 0; i < Veri.BiletSayisi; i++)
            {
                if (string.Equals(Veri.IzleyiciAdlari[i],
                    arananAd, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"İzleyici: {Veri.IzleyiciAdlari[i]}");
                    Console.WriteLine($"Seans: {Veri.SeansKodlari[i]}");
                    Console.WriteLine($"Tutar: {Veri.Tutarlar[i]:F2} TL");

                    bulundu = true;
                }
            }

            if (!bulundu)
            {
                Console.WriteLine("Bilet bulunamadı.");
            }
        }

        // Satılan tüm biletleri izleyici adı, seans kodu ve tutar bilgileriyle listeler.
        public static void BiletListele()
        {
            if (Veri.BiletSayisi == 0)
            {
                Console.WriteLine("Henüz bilet satılmadı.");
                return;
            }

            Console.WriteLine("--- SATILAN BİLETLER ---");

            for (int i = 0; i < Veri.BiletSayisi; i++)
            {
                Console.WriteLine($"{i + 1}. Bilet");
                Console.WriteLine($"İzleyici: {Veri.IzleyiciAdlari[i]}");
                Console.WriteLine($"Seans: {Veri.SeansKodlari[i]}");
                Console.WriteLine($"Tutar: {Veri.Tutarlar[i]:F2} TL");
                Console.WriteLine("--------------------");
            }
        }
    }
}

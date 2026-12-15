namespace SinemaBileti
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool devam = true;
            while (devam)
            {
                Console.WriteLine("\n--- SİNEMA BİLET SİSTEMİ ---");
                Console.WriteLine("1-Bilet Sat  2-Bilet Ara  3-Salon Hasılatı");
                Console.WriteLine("4-Tutara Göre Sırala  5-Grup Alımı  0-Çıkış");
                Console.Write("Seçim: ");
                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1": BiletSat(); break;
                   // case "2": Rapor.AraBilet(); break;
                   //case "3": Rapor.SalonDokumu(); break;
                   // case "4": Rapor.SiralaVeYazdir(); break;
                   // case "5": Rapor.GrupAlimi(); break;
                    case "0": devam = false; break;
                    default: Console.WriteLine("Geçersiz seçim."); break;
                }
            }
        }

        static void BiletSat()
        {
            if (Veri.BiletSayisi >= Veri.MaxBilet)
            {
                Console.WriteLine("Bilet kapasitesi doldu.");
                return;
            }

            Console.Write("İzleyici adı: ");
            string ad = Console.ReadLine();
           // int yas = Fiyat.SayiAl("Yaş: ", 1, 120);
            //int salon = Fiyat.SayiAl("Salon (1-3): ", 1, 3);
            //int saat = Fiyat.SayiAl("Seans saati (0-23): ", 0, 23);
            //int dakika = Fiyat.SayiAl("Seans dakikası (0-59): ", 0, 59);

           // double tutar = Fiyat.IndirimliFiyatHesapla(yas, saat, dakika);
           // string seansKodu = $"S{salon}-{saat:00}:{dakika:00}";

            int i = Veri.BiletSayisi;
            Veri.IzleyiciAdlari[i] = ad;
           // Veri.SeansKodlari[i] = seansKodu;
           // Veri.Tutarlar[i] = tutar;
            Veri.BiletSayisi++;

            //Console.WriteLine($"Bilet kesildi: {ad}, {seansKodu}, Tutar: {tutar:F2} TL");
        }
    }
}
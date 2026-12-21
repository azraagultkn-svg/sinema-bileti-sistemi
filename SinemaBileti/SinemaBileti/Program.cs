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
                Console.WriteLine("6-Bilet Listele");
                Console.WriteLine("7-Bilet İstatistikleri");
                Console.Write("Seçim: ");
                string secim = Console.ReadLine();


                switch (secim)
                {
                    case "1":
                        BiletSat();
                        break;

                    case "2":
                        Rapor.AraBilet();
                        break;

                    case "3":
                        Rapor.SalonDokumu();
                        break;

                    case "4":
                        Rapor.SiralaVeYazdir();
                        break;

                    case "5":
                        Rapor.GrupAlimi();
                        break;

                    case "6":
                        BiletIslemleri.BiletListele();
                        break;

                    case "7":
                        Rapor.BiletIstatistikleri();
                        break;

                    case "0":
                        devam = false;
                        break;

                    default:
                        Console.WriteLine("Geçersiz seçim.");
                        break;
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
            string ad = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(ad))
            {
                Console.WriteLine("İzleyici adı boş olamaz.");
                return;
            }

            Console.Write("Salon (1-3): ");
            if (!int.TryParse(Console.ReadLine(), out int salon)
                || salon < 1 || salon > 3)
            {
                Console.WriteLine("Geçersiz salon.");
                return;
            }

            Console.Write("Seans saati (0-23): ");
            if (!int.TryParse(Console.ReadLine(), out int saat)
                || saat < 0 || saat > 23)
            {
                Console.WriteLine("Geçersiz saat.");
                return;
            }

            Console.Write("Seans dakikası (0-59): ");
            if (!int.TryParse(Console.ReadLine(), out int dakika)
                || dakika < 0 || dakika > 59)
            {
                Console.WriteLine("Geçersiz dakika.");
                return;
            }

            string seansKodu = $"S{salon}-{saat:00}:{dakika:00}";

            double tutar = Veri.TamBiletFiyati;

            BiletIslemleri.BiletKaydet(ad, seansKodu, tutar);
        }
    }
}
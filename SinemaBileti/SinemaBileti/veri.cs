namespace SinemaBileti
{
    internal static class Veri
    {
        public const double TamBiletFiyati = 200.0;
        public const int MaxBilet = 100;

        public static string[] IzleyiciAdlari = new string[MaxBilet];
        public static string[] SeansKodlari = new string[MaxBilet]; // örn. S1-10:30
        public static double[] Tutarlar = new double[MaxBilet];
        public static int BiletSayisi = 0;
    }
}
using System;

namespace DepremErkenUyariSistemi
{
   
    public class IzgaraTamponu<T>
    {
        private T[,] _izgara;
 
        public IzgaraTamponu(T[,] baslangicIzgarasi)
        {
            if (baslangicIzgarasi == null)
            {
               
                _izgara = new T[0, 0];
            }
            else
            {
                _izgara = baslangicIzgarasi;
            }
        }

       
        public void IzgarayiYazdir()
        {
            int satirSayisi = _izgara.GetLength(0);
            int sutunSayisi = _izgara.GetLength(1);

            Console.WriteLine($"-- Izgara Durumu ({satirSayisi}x{sutunSayisi}) --");
            for (int i = 0; i < satirSayisi; i++)
            {
                for (int j = 0; j < sutunSayisi; j++)
                {
                    Console.Write(_izgara[i, j] + "\t");
                }
                Console.WriteLine();
            }
            Console.WriteLine("-----------------------------");
        }

        
        public void BoyutlandirVeKoru(int yeniSatirSayisi, int yeniSutunSayisi)
        {
         
            T[,] yeniIzgara = new T[yeniSatirSayisi, yeniSutunSayisi];

         
            int kopyalanacakSatir = Math.Min(_izgara.GetLength(0), yeniSatirSayisi);
            int kopyalanacakSutun = Math.Min(_izgara.GetLength(1), yeniSutunSayisi);

           
            for (int i = 0; i < kopyalanacakSatir; i++)
            {
                for (int j = 0; j < kopyalanacakSutun; j++)
                {
                    yeniIzgara[i, j] = _izgara[i, j];
                }
            }

            _izgara = yeniIzgara;

            Console.WriteLine($"> Sistem yeniden boyutlandırıldı: {yeniSatirSayisi}x{yeniSutunSayisi}");
        }

        public void YamaUygula(int baslangicSatiri, int baslangicSutunu, T[,] yama)
        {
            int yamaSatirSayisi = yama.GetLength(0);
            int yamaSutunSayisi = yama.GetLength(1);

            int mevcutSatirSayisi = _izgara.GetLength(0);
            int mevcutSutunSayisi = _izgara.GetLength(1);

            for (int i = 0; i < yamaSatirSayisi; i++)
            {
                for (int j = 0; j < yamaSutunSayisi; j++)
                {
                    int hedefSatir = baslangicSatiri + i;
                    int hedefSutun = baslangicSutunu + j;

                    if (hedefSatir >= 0 && hedefSatir < mevcutSatirSayisi &&
                        hedefSutun >= 0 && hedefSutun < mevcutSutunSayisi)
                    {
                        _izgara[hedefSatir, hedefSutun] = yama[i, j];
                    }
                }
            }
            Console.WriteLine($"> Yama uygulandı. Konum: [{baslangicSatiri},{baslangicSutunu}]");
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
     
            int[,] baslangicVerisi = {
                {0,0,0,0 },
                { 1, 1, 1,1},
                { 2, 2, 2, 2}
            };

           
            IzgaraTamponu<int> depremSistemi = new IzgaraTamponu<int>(baslangicVerisi);
            depremSistemi.IzgarayiYazdir();

        
            depremSistemi.BoyutlandirVeKoru(5, 6);
            depremSistemi.IzgarayiYazdir();

            int[,] yamaVerisi = {
                {7,7 }, 
                { 8, 8 },
                { 9, 9 }
            };

  
            depremSistemi.YamaUygula(1, 3, yamaVerisi);
            depremSistemi.IzgarayiYazdir();

            Console.ReadLine();
        }
    }
}
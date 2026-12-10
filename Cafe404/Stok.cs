
using System; // Konsol ekranına yazı yazmak için kullanılır.
using System.Collections.Generic; // List gibi koleksiyonları kullanmamızı sağlar.
using System.Text; // Metin işlemleri için kullanılan kütüphanedir.

namespace Cafe404 // Sınıflarımızı Cafe404 isim alanında toplar.
{
    public class Stok // Stok işlemlerini gerçekleştirecek sınıfı oluşturur.
    {
        public void StoklariGoster(Menu menu) // Stok bilgilerini gösterecek metodu oluşturur. Menu nesnesini parametre olarak alır.
        {
            Console.WriteLine("======= STOK DURUMU ======="); // Stok ekranının başlığını yazdırır.

            for (int i = 0; i < menu.Urunler.Count; i++) // Listedeki bütün ürünleri sırayla dolaşır.
            {
                Console.WriteLine(
                    $"{menu.Urunler[i].UrunAdi} : " + // İlgili ürünün adını ekrana yazdırır.
                    $"{menu.Urunler[i].StokMiktari} adet"); // İlgili ürünün mevcut stok miktarını yazdırır.
            }

            Console.WriteLine("==========================="); // Stok listesinin bitiş çizgisini yazdırır.
        }
    }
}


using System; // Konsol ekranına yazı yazmak ve kullanıcıdan veri almak için kullanılır.
using System.Collections.Generic; // List gibi koleksiyonları kullanmamızı sağlar.
using System.Text; // Metin işlemleri için kullanılan kütüphanedir.

namespace Cafe404 // Projemizin sınıflarını aynı isim alanında toplar.
{
    public class Menu // Menü işlemlerini gerçekleştirecek Menu sınıfını oluşturur.
    {
        public List<Urun> Urunler = new List<Urun>(); // Ürünleri saklamak için Urun türünde bir liste oluşturur.urunAdi fiyat ve stok bilgilerini tutan liste türü

        public Menu() // Menu sınıfından nesne oluşturulduğunda otomatik çalışan yapıcı metottur.
        {
            Urunler.Add(new Urun("Turk Kahvesi", 70, 20)); // Listeye 70 TL fiyatında, 20 stoklu Türk kahvesi ekler.
            Urunler.Add(new Urun("Latte", 100, 15)); // Listeye 100 TL fiyatında, 15 stoklu Latte ekler.
            Urunler.Add(new Urun("Cappuccino", 110, 10)); // Listeye 110 TL fiyatında, 10 stoklu Cappuccino ekler.
            Urunler.Add(new Urun("Cay", 30, 30)); // Listeye 30 TL fiyatında, 30 stoklu çay ekler.
            Urunler.Add(new Urun("Cheesecake", 120, 8)); // Listeye 120 TL fiyatında, 8 stoklu Cheesecake ekler.
            Urunler.Add(new Urun("Brownie", 90, 12)); // Listeye 90 TL fiyatında, 12 stoklu Brownie ekler.
        }

        public void MenuyuGoster() // Menüdeki ürünleri ekrana yazdıran metodu oluşturur.
        {
            Console.WriteLine("========== CAFE 404 =========="); // Menü başlığını ekrana yazdırır.

            for (int i = 0; i < Urunler.Count; i++) // Listedeki bütün ürünleri sırayla dolaşır.
            {
                Console.WriteLine(
                    $"{i + 1}- {Urunler[i].UrunAdi} | " + // Ürünün sıra numarasını ve adını ekrana yazdırır.
                    $"{Urunler[i].Fiyat} TL | " + // Ürünün fiyatını ekrana yazdırır.
                    $"Stok: {Urunler[i].StokMiktari}"); // Ürünün mevcut stok miktarını ekrana yazdırır.
            }

            Console.WriteLine("=============================="); // Menü bitiş çizgisini ekrana yazdırır.
        }
    }
}

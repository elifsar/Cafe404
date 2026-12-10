
using System; // Konsol işlemleri ve veri dönüşümleri için kullanılır.
using System.Collections.Generic; // Koleksiyonları kullanmamızı sağlar.
using System.Text; // Metin işlemleri için kullanılan kütüphanedir.

namespace Cafe404 // Sınıflarımızı Cafe404 isim alanında toplar.
{
    public class Siparis // Sipariş işlemlerini gerçekleştirecek sınıfı oluşturur.
    {
        public double ToplamTutar = 0; // Gerçekleşen siparişlerin toplam kazancını tutar.
        public int ToplamSiparis = 0; // Gerçekleşen toplam sipariş sayısını tutar.

        public void SiparisOlustur(Menu menu) // Sipariş oluşturma metodudur. Menu nesnesini parametre olarak alır.
        {
            menu.MenuyuGoster(); // Sipariş öncesinde ürün menüsünü ekrana getirir.

            Console.Write("Urun numarasini seciniz: "); // Kullanıcıdan ürün numarası seçmesini ister.
            int secim = Convert.ToInt32(Console.ReadLine()); // Kullanıcının girdiği değeri tam sayıya dönüştürür.

            if (secim < 1 || secim > menu.Urunler.Count) // Seçilen numaranın geçerli aralıkta olup olmadığını kontrol eder.
            {
                Console.WriteLine("Gecersiz urun secimi!"); // Geçersiz seçim yapıldığında uyarı verir.
                return; // Metodu sonlandırarak sipariş işlemini durdurur.
            }

            Urun secilenUrun = menu.Urunler[secim - 1]; // Kullanıcının seçtiği ürünü listeden alır. -1 kullanılmasının nedeni listenin 0'dan başlamasıdır.

            Console.Write("Kac adet istiyorsunuz? "); // Kullanıcıdan ürün adedini girmesini ister.
            int adet = Convert.ToInt32(Console.ReadLine()); // Girilen ürün adedini tam sayıya dönüştürür.

            if (adet <= 0) // Girilen adet değerinin sıfırdan büyük olup olmadığını kontrol eder.
            {
                Console.WriteLine("Gecersiz adet!"); // Sıfır veya negatif değer girilirse uyarı verir.
                return; // Sipariş işlemini sonlandırır.
            }

            if (adet > secilenUrun.StokMiktari) // İstenen ürün miktarının mevcut stoktan fazla olup olmadığını kontrol eder.
            {
                Console.WriteLine("Yeterli stok bulunmuyor!"); // Stok yetersizse kullanıcıyı bilgilendirir.
                return; // Sipariş işlemini durdurur.
            }

            double tutar = secilenUrun.Fiyat * adet; // Ürün fiyatı ile sipariş adedini çarparak toplam tutarı hesaplar.

            secilenUrun.StokMiktari -= adet; // Satılan ürün miktarını mevcut stoktan düşer.

            ToplamTutar += tutar; // Sipariş tutarını toplam kazanca ekler.
            ToplamSiparis++; // Başarılı sipariş sayısını bir artırır.

            Console.WriteLine("----------------------------"); // Görsel ayırıcı çizgi oluşturur.
            Console.WriteLine("Siparisiniz alindi!"); // Siparişin başarıyla alındığını bildirir.
            Console.WriteLine($"Urun: {secilenUrun.UrunAdi}"); // Sipariş edilen ürünün adını gösterir.
            Console.WriteLine($"Adet: {adet}"); // Sipariş edilen ürün miktarını gösterir.
            Console.WriteLine($"Toplam: {tutar} TL"); // Siparişin toplam fiyatını gösterir.
            Console.WriteLine("----------------------------"); // Sipariş bilgilerinin bitiş çizgisini gösterir.
        }
       
    }
}

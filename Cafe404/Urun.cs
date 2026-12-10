using System;
using System.Collections.Generic;
using System.Text;

namespace Cafe404
{
    public class Urun
    {
        public string UrunAdi;//urun classını parametresi
        public double Fiyat;//urun classını parametresi
        public int StokMiktari;//urun classını parametresi

        public Urun(string urunAdi, double fiyat, int stokMiktari)//Yapıcı metot (Constructor), bir sınıftan yeni nesne oluşturulduğu anda otomatik olarak çalışan özel metottur.
        {//constructor .-:yapıcı metot
            UrunAdi = urunAdi;
            Fiyat = fiyat;
            StokMiktari = stokMiktari;
        }//bu metodun özelliği normak clas ile aynı isimde olması ve classın nesnelerine direkt erişimi engelleyerek veri güvenliğini sağlaması 
        //ctor ile kısa yoludur
    }
}

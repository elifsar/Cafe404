namespace Cafe404
{
    public class Program
    {        
            static void Main(string[] args)//program cs uygulamanın nereden başlayacağını belirleyen projede otomatik gelen katman
            {
                Menu menu = new Menu(); // her classtan bir nesne aldık 
                Siparis siparis = new Siparis();// her classtan bir nesne aldık
                Stok stok = new Stok();// her classtan bir nesne aldık
                 Rapor rapor = new Rapor();// her classtan bir nesne aldık

                int secim;//sayısal ama değeri olmayan bellekte bir alan açtık 

                do //do döngüsünün içine girdk önce do çalışacak daha sonra while çalışacak 
                {
                    Console.WriteLine("\n========== CAFE 404 ==========");
                    Console.WriteLine("1- Menuyu Goruntule");
                    Console.WriteLine("2- Siparis Olustur");
                    Console.WriteLine("3- Gunluk Kazanci Gor");
                    Console.WriteLine("4- Stoklari Gor");
                    Console.WriteLine("5- Gun Sonu Raporu");
                    Console.WriteLine("0- Cikis");
                    Console.WriteLine("==============================");

                    Console.Write("Seciminiz: ");
                    secim = Convert.ToInt32(Console.ReadLine());

                    switch (secim)//switch ile seçim değişkeni kontrol edilir
                    {
                        case 1://case 1 ise menu üzerinden menu.cs classına gidilerek Menugoster methodu çalışır 
                            menu.MenuyuGoster();
                            break;

                        case 2:
                            siparis.SiparisOlustur(menu);
                            break;

                        case 3:
                            Console.WriteLine($"Gunluk Kazanc: {siparis.ToplamTutar} TL");
                            break;

                        case 4:
                            stok.StoklariGoster(menu);
                            break;

                        case 5:
                            rapor.RaporuGoster(siparis);
                            break;

                        case 0:
                            Console.WriteLine("Cafe 404'u tercih ettiginiz icin tesekkurler!");
                            break;

                        default:
                            Console.WriteLine("Hatali secim yaptiniz!");
                            break;
                    }

                } while (secim != 0);// seçim sıfır olamaz 
            }
    }
}

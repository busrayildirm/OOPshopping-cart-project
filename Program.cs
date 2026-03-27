// See https://aka.ms/new-console-template for more information
using System;
public class Yolcu // Yolcu bilgilerinin olduğu ilk sınıfım
{
    public string Ad;
    public string Soyad;
    public string KartNumarasi;
    public string BinisDuragi;
    public string InisDuragi;

    // Bağlantılı Liste Yapısı: Bir sonraki yolcunun adresini tutması için kullandım.
    public Yolcu SonrakiYolcu;

    // Yeni bir yolcu nesnesi oluşturmak için construtor (kurucu) kullandım.
    public Yolcu(string ad, string soyad, string kart, string binis, string inis)
    {
        this.Ad = ad;
        this.Soyad = soyad;
        this.KartNumarasi = kart;
        this.BinisDuragi = binis;
        this.InisDuragi = inis;
        // Başlangıçta bir sonraki düğüm adresi boş yaptım head kısmı yani.
        this.SonrakiYolcu = null;
    }

    // yok edici kullandım.
    ~Yolcu()
    {
        Console.WriteLine($"[YOK EDİCİ] Yolcu {this.Ad} {this.Soyad} belleği serbest bırakıldı.");
    }


    public void BilgiYazdir()
    {
        Console.WriteLine($"  -> Yolcu: {Ad} {Soyad}, Kart: {KartNumarasi}, Biniş: {BinisDuragi}, İniş: {InisDuragi}");
    }
}
public class OtobusHatti // yolcu iniş binişi için ikinci sınıfım
{
    
    private const int Kapasite = 50;// Otobüse 50 kişilik kapasite verdim.
    private int MevcutYolcuSayisi = 0;

    
    private Yolcu OtobustekiYolcular = null; // Otobüs içindeki yolcuların listesinin başı head kısmı.
    private Yolcu BeklemeListesi = null;     // Bekleme listesinin başı

    public void YolcuBiniyor(Yolcu yeniYolcu) // ylcu biniş fonksiyonum
    {
        if (MevcutYolcuSayisi < Kapasite) 
        {
            Console.WriteLine($"[BİNİŞ] {yeniYolcu.Ad} {yeniYolcu.Soyad} otobüse alındı. ({MevcutYolcuSayisi + 1}/{Kapasite})");
            MevcutYolcuSayisi++;
            
            OtobustekiYolcular = ListeyeEkle(OtobustekiYolcular, yeniYolcu);
        }
        else 
        {
            Console.WriteLine($"[BEKLEME] Otobüs dolu. {yeniYolcu.Ad} {yeniYolcu.Soyad} bekleme listesine eklendi.");
            BeklemeListesi = ListeyeEkle(BeklemeListesi, yeniYolcu);
        }
    }

   
    public void YolcuIniyor(string kartNumarasi, string durak) // yolcu inmesi için fonksiyonum.
    {
        if (OtobustekiYolcular == null)
        {
            Console.WriteLine("[İNİŞ HATA] Otobüste yolcu yok.");
            return;
        }

        Yolcu current = OtobustekiYolcular;
        Yolcu previous = null;
        bool bulundu = false;

        
        while (current != null) 
        {
            if (current.KartNumarasi == kartNumarasi && current.InisDuragi == durak)
            {
                // Yolcuyu buldu, listeden çıkardı.
                if (previous == null) // Listenin başındaki yolcu iniyorsa
                {
                    OtobustekiYolcular = current.SonrakiYolcu;
                }
                else // Listenin ortasındaki veya sonundaki yolcu iniyorsa 
                {
                    previous.SonrakiYolcu = current.SonrakiYolcu;
                }

                Console.WriteLine($"[İNİŞ] {current.Ad} {current.Soyad} otobüsten indi. ({MevcutYolcuSayisi - 1}/{Kapasite})");
                MevcutYolcuSayisi--;
                bulundu = true;

                
                BekleyenAl();
                break; 
            }
            previous = current;
            current = current.SonrakiYolcu;
        }

        if (!bulundu)
        {
            Console.WriteLine($"[İNİŞ HATA] Kart numarası {kartNumarasi} olan ve {durak} durağında inecek yolcu bulunamadı.");
        }
    }

    
    private void BekleyenAl() // bekleme için fonksiyonum 
    {
        
        if (BeklemeListesi != null && MevcutYolcuSayisi < Kapasite)
        {
           
            Yolcu bekleyenYolcu = BeklemeListesi;
            BeklemeListesi = BeklemeListesi.SonrakiYolcu; 

            Console.WriteLine($"[BEKLEYEN ALINDI] {bekleyenYolcu.Ad} {bekleyenYolcu.Soyad} bekleme listesinden otobüse alındı. ({MevcutYolcuSayisi + 1}/{Kapasite})");
            MevcutYolcuSayisi++;

            bekleyenYolcu.SonrakiYolcu = null;
            OtobustekiYolcular = ListeyeEkle(OtobustekiYolcular, bekleyenYolcu);
        }
    }

    
    private Yolcu ListeyeEkle(Yolcu listeBasi, Yolcu yeniYolcu)
    {
        if (listeBasi == null)
        {
            return yeniYolcu; // Liste boşsa yeni yolcu, listenin başı olmuş oldu.
        }

        Yolcu current = listeBasi;
        while (current.SonrakiYolcu != null) // Listenin son elemanına kadar gider.
        {
            current = current.SonrakiYolcu;
        }
        current.SonrakiYolcu = yeniYolcu; // Listenin sonuna yeni yolcuyu ekler.
        return listeBasi;
    }

    
    public void ListeyiYazdir(Yolcu listeBasi, string listeAdi)
    {
        Console.WriteLine($"\n {listeAdi} ");
        Yolcu current = listeBasi;
        if (current == null)
        {
            Console.WriteLine("Liste boş.");
        }
        else
        {
            while (current != null) 
            {
                current.BilgiYazdir();
                current = current.SonrakiYolcu; 
            }
        }
        
    }

   
    public void OtobusDurumuYazdir()
    {
        Console.WriteLine($"\n GÜNCEL OTOBÜS DURUMU (Yolcu: {MevcutYolcuSayisi}/{Kapasite}) ");
        ListeyiYazdir(OtobustekiYolcular, "Otobüsteki Yolcular Listesi");
        ListeyiYazdir(BeklemeListesi, "Bekleme Listesi");
    }
}

class Program
{

    static void Main(string[] args) // ana metodum 
    {
        OtobusHatti hat = new OtobusHatti();
        Console.WriteLine("Otobüs Hattı Simülasyonu Başlatıldı!");


        Console.WriteLine("\n# 1. Kapasite Testi (Binişler) ###");

        Yolcu y1 = new Yolcu("Büşra", "Yıldırım", "101", "Durak A", "Durak C");
        Yolcu y2 = new Yolcu("Umut", "Özkan", "102", "Durak B", "Durak D");
        Yolcu y3 = new Yolcu("Murat", "Taşyürek", "103", "Durak C", "Durak E");


        hat.YolcuBiniyor(y1);
        hat.YolcuBiniyor(y2);


        hat.YolcuBiniyor(y3);

        hat.OtobusDurumuYazdir();


        Console.WriteLine("\n# 2. İniş ve Bekleyenin Otobüse Alınması ###");


        hat.YolcuIniyor("102", "Durak D");

        hat.OtobusDurumuYazdir();


        Console.WriteLine("\n# 3. İniş (Liste Başı) #");


        hat.YolcuIniyor("101", "Durak C");

        hat.OtobusDurumuYazdir();

        // tetikleme kullandım.
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }
}

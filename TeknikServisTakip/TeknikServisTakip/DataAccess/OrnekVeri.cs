using TeknikServisTakip.Models;

namespace TeknikServisTakip.DataAccess
{
    // Veritabanı boşsa denemek için uydurma kayıtlar ekler
    public static class OrnekVeri
    {
        public static void BossaEkle()
        {
            MusteriDeposu musteriDeposu = new MusteriDeposu();
            PersonelDeposu personelDeposu = new PersonelDeposu();
            IsEmriDeposu isEmriDeposu = new IsEmriDeposu();

            if (musteriDeposu.Listele().Count > 0 || personelDeposu.Listele().Count > 0)
                return;

            Personel personel1 = new Personel(0, "Usta Birinci", "0500 000 10 01", "P-001", "Bilgisayar");
            Personel personel2 = new Personel(0, "Usta İkinci", "0500 000 10 02", "P-002", "Telefon ve Tablet");
            personelDeposu.Ekle(personel1);
            personelDeposu.Ekle(personel2);

            Musteri musteri1 = new Musteri(0, "Ada Örnek", "0500 000 20 01", "ada@example.com", "Örnek Mah. 1. Sok. No: 1");
            Musteri musteri2 = new Musteri(0, "Bora Deneme", "0500 000 20 02", "bora@example.com", "Deneme Mah. 2. Sok. No: 5");
            Musteri musteri3 = new Musteri(0, "Işık Hayali", "0500 000 20 03", "", "");
            musteriDeposu.Ekle(musteri1);
            musteriDeposu.Ekle(musteri2);
            musteriDeposu.Ekle(musteri3);

            Cihaz cihaz1 = new Bilgisayar(0, "Lenovo", "ThinkPad E14", "PC-10001", 16, "Intel Core i5");
            Cihaz cihaz2 = new Telefon(0, "Samsung", "Galaxy A54", "TEL-20001", "Android 14");
            Cihaz cihaz3 = new Bilgisayar(0, "HP", "Pavilion 15", "PC-10002", 4, "AMD Ryzen 3");
            Cihaz cihaz4 = new Telefon(0, "Apple", "iPad 9", "TAB-30001", "iPadOS 17");

            IsEmri isEmri1 = new IsEmri(musteri1, cihaz1, personel1,
                "Bilgisayar açılışta mavi ekran veriyor.", DateTime.Today.AddDays(-6), 1500);
            isEmri1.DurumGuncelle(IsEmriDurumu.Tamamlandi, "Arızalı RAM değiştirildi, test edildi.");

            IsEmri isEmri2 = new IsEmri(musteri1, cihaz2, personel2,
                "Telefonun ekranı kırık, dokunmatik çalışmıyor.", DateTime.Today.AddDays(-4), 3200);
            isEmri2.DurumGuncelle(IsEmriDurumu.ParcaBekliyor, "Ekran siparişi verildi.");

            IsEmri isEmri3 = new IsEmri(musteri2, cihaz3, personel1,
                "Bilgisayar çok ısınıyor ve kapanıyor.", DateTime.Today.AddDays(-2), 750.50m);
            isEmri3.DurumGuncelle(IsEmriDurumu.Inceleniyor, "");

            IsEmri isEmri4 = new IsEmri(musteri3, cihaz4, personel2,
                "Tablet şarj olmuyor, soket gevşek.", DateTime.Today, 600);

            isEmriDeposu.Ekle(isEmri1);
            isEmriDeposu.Ekle(isEmri2);
            isEmriDeposu.Ekle(isEmri3);
            isEmriDeposu.Ekle(isEmri4);
        }
    }
}

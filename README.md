# OOP-Shopping-Cart-Project

Bu proje, C# programlama dili kullanılarak geliştirilmiş, Nesne Yönelimli Programlama (OOP) prensiplerini temel alan bir alışveriş sepeti yönetim simülasyonudur. Proje, makyaj ürünlerinin sepete eklenmesi, bütçe kontrolü ve vergi (KDV) hesaplamaları gibi karmaşık mantıkları yönetir.

## 🧠 Yazılım Mimarisi ve Sınıflar

Proje üç ana temel sınıf üzerine inşa edilmiştir:

### 1. Para Sınıfı
- **Miktar Yönetimi:** Negatif değer atamasını engelleyen güvenli bir `set` yapısı içerir.
- **Operator Overloading:** Farklı para birimlerini veya miktarlarını otomatik olarak birleştiren özel operatör metodları kullanılmıştır.
- **ToString:** Rakam ve para birimini kullanıcı dostu bir formatta birleştirir.

### 2. Ürün Sınıfı
- **Fiyatlandırma:** Ürün detaylarını, birim fiyatı ve adet bilgilerini tutar.
- **Nihai Fiyat Hesaplama:** İndirim oranlarını düşüp, üzerine KDV miktarını ekleyerek ürünün son satış fiyatını hesaplayan algoritmayı içerir.

### 3. Sepet Sınıfı
- **Müşteri Cüzdan Yönetimi:** Müşterinin bütçesini takip eder ve bütçe aşımını engeller.
- **UrunEkle Metodu:** Ürünü eklemeden önce bütçe kontrolü yapar; bütçe aşılırsa işlemi durdurur ve hata fırlatır.
- **ToplamHesapla:** Sepetteki tüm ürünleri dolaşarak genel toplamı bulur.
- **SepetÖzetiYazdır:** Alınan ürünlerin dökümünü, toplam tutarı ve kalan bütçeyi ekrana yansıtır.

## 🛠️ Teknik Özellikler
- **Dil:** C#
- **Yaklaşım:** Object-Oriented Programming (OOP)
- **Öne Çıkan Konular:** Operator Overloading, Encapsulation (Kapsülleme), Exception Handling (Hata Yönetimi)

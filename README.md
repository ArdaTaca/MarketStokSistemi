# Market Stok Sistemi

C# Windows Forms ve SQL Server ile yaptığım basit bir market stok ve satış takip uygulaması. Ürünler yönetiliyor, satış yapıldıkça stok düşüyor ve raporlar ekranında satış özetleri görülüyor.

## Özellikler

- Ürün ekleme, güncelleme ve silme (ad, fiyat, stok)
- Tabloda satıra çift tıklayınca ürün bilgileri kutulara geliyor
- Satışı olan bir ürün silinmek istenirse uyarı veriliyor
- Satış ekranında ürün seçilince fiyat ve stok gösteriliyor, adete göre toplam tutar hesaplanıyor
- Stoktan fazla satış yapılmasına izin verilmiyor, satış sonrası stok otomatik düşüyor
- Raporlar: en çok satan ürünler, stoğu 5'ten az olan ürünler ve toplam ciro

## Kullanılanlar

- C# / Windows Forms (.NET Framework 4.7.2)
- Microsoft SQL Server
- ADO.NET (SqlConnection, SqlCommand, SqlDataAdapter)
- Stored procedure (satış listesi ve en çok satanlar için)

## Formlar

| Form | Görevi |
|---|---|
| Form1 | Ana menü |
| Form2 | Ürün işlemleri |
| Form3 | Satış |
| Form4 | Raporlar |

## Veritabanı

Veritabanının adı `MarketStok`. Tablolar:

| Tablo | Sütunlar |
|---|---|
| TBLURUNLER | URUNID, URUNAD, FIYAT, STOK |
| TBLSATISLAR | SATISID, URUNID, ADET, TOPLAM, TARIH |

Prosedürler:

- `SatisListesi`: satışları ürün adıyla birlikte listeler
- `EnCokSatan`: en çok satılan ürünleri listeler

## Çalıştırma

1. SQL Server'da `MarketStok` veritabanını, yukarıdaki tabloları ve prosedürleri oluşturun.
2. Formlardaki bağlantı cümlesinde `Data Source` kısmını kendi SQL Server adınızla değiştirin.
3. `MarketStokSistemi.sln` dosyasını Visual Studio ile açıp çalıştırın.

-- not null : Boþ geçilmesini istemediðimiz durumlarda kullandýðýmýz kýsýtlayýýcýlardýr.

create table musteri
(
musteriID int not null,
musteriAdi varchar(25) not null,
musteriSoyad varchar(25),
emailAdres varchar(150),
telefonNo varchar(15)
)

-- Unique : Kolonda ki deðerlerin benzersiz olmasýný istediðimiz yerlerde kullanýrýz.
-- Musteri tablomda güncelleþtirme iþlemi yap, kýsýtlayýcý ekle, kýsýtlayýcýIsim , kýsýtlayýcý(sutunAdi)
alter table musteri add constraint musteriUnique unique (musteriID)

--check: Belirli koþullar eklemek için kullanýlýr
-- Musteri tablomda güncelleþtirme yap, kýsýtlayýcý ekle, kýsýtlayýcýnýn adý c_yas olsun, kontrol et (yas sutunun deðeri 18 den büyük eþit)
alter table musteri add constraint c_yas check(yas>=18)

--Sonradan eklemiþ olduðumuz bir kýsýtlayýcýya atadýðýmýz name'i unttuðumuz takdirde tablomuzun sahip olduðu özellikleri göstermesini saðlar
sp_help 'musteri'

-- eklemiþ olduðumuz bir constraint'i kaldýrmak istediðimiz zaman yapý ayný sadece add yerine drop anahtar kelimesini kullanýyoruz ve ardýndan constraint'e atadýðýmýz name'i yazýyoruz
alter table musteri drop constraint c_yas 

--default 
--Musteri tablosunda güneclleþtirme yap, kýsýtlayýcý ekle , kýsýtlayýcýnýn adý 'd_medeniDurum' olsun, +"default"+ 'medeniDurum' sutununa hiç bir deðer girilmediði takdirde 'Belirtilmedi' olarak atama iþlemi yap
alter table musteri add constraint d_medeniDurum default 'Belirtilmedi' for medeniDurum
--kaldýrma iþlemi
alter table musteri drop constraint d_medeniDurum

--primary key : birincil anahtar
-- musteriID int primary key ==> (not null + unique) olmuþ oluyor. Ýkincil anahat ile baðlayabiliriz

create table urun
(
urunID int primary key identity(1,1),
musteriID int not null,
urunIsim varchar(50) not null,
urunFiyat decimal,
alisTarih datetime
)


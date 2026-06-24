use sqldersleri

select * from calisan_bilgi

-- insert - Kayýt Ekleme Ýþlemi
-- insert into (tabloAdi(tablonunSutunlari)) values (dataType'a göre atamalar)
insert into calisan_bilgi(calisanid,isim,soyisim,cinsiyet,emailAdres,telefonNo)
values (1,'Eren','ÇITAK','Erkek','erenncitak@gmail.com','05547894563')

insert into calisan_bilgi(calisanid,isim,soyisim,cinsiyet,emailAdres,telefonNo)
values (2,'Serhat','ÇELEBÝ','Erkek','serhatcel@gmail.com','05478962364')

insert into calisan_bilgi(calisanid,isim,soyisim,cinsiyet,emailAdres,telefonNo)
values (3,'Buse','HELVACI','Kadýn','busehelva@gmail.com','05784521478')

insert into calisan_bilgi(calisanid,isim,soyisim,cinsiyet,emailAdres,telefonNo)
values (4,'Cansel','ORMAN','Kadýn','canselorman@gmail.com','05747412596')

insert into calisan_bilgi(calisanid,isim,soyisim,cinsiyet,emailAdres,telefonNo)
values (5,'Yusuf','AKGÜN','Erkek','yusufakgün@gmail.com','05891496587')

insert into calisan_bilgi(calisanid,isim,soyisim,cinsiyet,emailAdres,telefonNo)
values (6,'Muhammet','KAYIÞ','Erkek','mamikys@gmail.com','05741489654')

--kitap_bilgi veri girisleri
INSERT INTO kitap_bilgi (kitapÝsim, kitapYazar, kitapTur, kitapYayinEvi, adet, sayfaSayisi, basimYili)
VALUES
('Suç ve Ceza', 'Fyodor Dostoyevski', 'Roman', 'Ýþ Bankasý Kültür Yayýnlarý', 15, 704, '2019-03-15'),
('Simyacý', 'Paulo Coelho', 'Roman', 'Can Yayýnlarý', 25, 176, '2020-01-10'),
('Beyaz Diþ', 'Jack London', 'Roman', 'Türkiye Ýþ Bankasý Yayýnlarý', 10, 288, '2018-06-20'),
('Sefiller', 'Victor Hugo', 'Roman', 'Ýþ Bankasý Kültür Yayýnlarý', 8, 1463, '2017-09-12'),
('1984', 'George Orwell', 'Distopya', 'Can Yayýnlarý', 30, 352, '2021-02-05'),
('Tutunamayanlar', 'Oðuz Atay', 'Roman', 'Ýletiþim Yayýnlarý', 12, 724, '2019-11-18'),
('Kürk Mantolu Madonna', 'Sabahattin Ali', 'Roman', 'Yapý Kredi Yayýnlarý', 20, 176, '2020-05-22'),
('Ýnsan Ne Ýle Yaþar', 'Lev Tolstoy', 'Hikaye', 'Ýþ Bankasý Kültür Yayýnlarý', 18, 96, '2018-04-08'),
('Hayvan Çiftliði', 'George Orwell', 'Distopya', 'Can Yayýnlarý', 22, 152, '2020-08-14'),
('Þeker Portakalý', 'Jose Mauro de Vasconcelos', 'Roman', 'Can Yayýnlarý', 28, 192, '2019-07-30'),
('Satranç', 'Stefan Zweig', 'Hikaye', 'Türkiye Ýþ Bankasý Yayýnlarý', 14, 80, '2021-03-25'),
('Kar', 'Orhan Pamuk', 'Roman', 'Yapý Kredi Yayýnlarý', 16, 463, '2018-10-17'),
('Fareler ve Ýnsanlar', 'John Steinbeck', 'Roman', 'Can Yayýnlarý', 19, 128, '2020-12-03'),
('Çalýkuþu', 'Reþat Nuri Güntekin', 'Roman', 'Ýnkýlap Kitabevi', 24, 392, '2019-02-19'),
('Sineklerin Tanrýsý', 'William Golding', 'Roman', 'Ýthaki Yayýnlarý', 11, 272, '2021-05-11'),
('Yalnýzlýk Paylaþýlmaz', 'Orhan Kemal', 'Hikaye', 'Everest Yayýnlarý', 13, 144, '2018-08-26'),
('Cesur Yeni Dünya', 'Aldous Huxley', 'Distopya', 'Ýthaki Yayýnlarý', 17, 288, '2020-09-09'),
('Dönüþüm', 'Franz Kafka', 'Hikaye', 'Can Yayýnlarý', 21, 64, '2019-12-14'),
('Anna Karenina', 'Lev Tolstoy', 'Roman', 'Ýþ Bankasý Kültür Yayýnlarý', 9, 896, '2017-11-28'),
('Nutuk', 'Mustafa Kemal Atatürk', 'Tarih', 'Türk Tarih Kurumu', 35, 568, '2021-01-20');

-- update - Mevcut kayýdý güncellenme
-- update (tabloAdi) set (önce sutun ismi ardýndan deðiþmesini istediðimiz deðeri) where (kimin bilgilerinin deðiþeceði)
update calisan_bilgi set isim='Bilal' , soyisim='Çamur' where calisanid=1

-- delete - Kayýt silme iþlemi
-- delete from (tabloAdi) where (sahip olduðu krilerdenden bir tanesi)
delete from calisan_bilgi where soyisim='Çýtak'

--and - Koþul birleþtirme &&
-- where (kosul1 and kosul2)
select * from calisan_bilgi where cinsiyet='Kadýn' and isim ='Buse'

--or - tek bir koþul yeterli  ||
--where (kosul1 or kosul2)
select * from calisan_bilgi where cinsiyet ='Erkek' or soyisim='Orman'

-- as kullanimi (takma isim)
-- select (sutunIsmi) as '(mevcut sutunun deðiþmesini istediðimiz adý)' from (tabloAdi)
select isim as 'ad',soyisim as 'soyad'from calisan_bilgi

--in kullanimi (içeriðine bak)
-- where (stunAdi) in (koþul) ==> koþulun stunAdi içerisindeki deðerlerde olup olmadýðýný döndürür
select * from calisan_bilgi where cinsiyet in ('Kadýn')

--like kullanimi
-- where (stunAdi) like ('%') ==> % nin yerine göre deðiþkenlik gösteririr örnekleri aþaðýda 
select * from calisan_bilgi where emailAdres like '%gmail.com'  -- '%' iþaretinden sonra geliyorsa aranacak deðer "emailAdres" deðerlerinde sonu "gmail.com" ile bitenleri bul anlamýna gelir
select * from calisan_bilgi where cinsiyet like 'E%' -- '%' iþaretinden önce geliyorsa aranacak deðer 'cinsiyet' deðerlerinde 'E' ile baþlayanlarý bul anlamýna gelir
select * from calisan_bilgi where isim like '%u%' --'%x%' iki iþaretin arasýna yazýlmýþ ise 'isim' deðerlerinde içinde 'u' harfi barýndýranlarý bul anlamýna gelir

--between kullanimi (arasýnda)
-- where (stunAdi) between (aralýgýnBasi) and (aralýgýnSonu) . Yazýlan deðerler aralýða dahildir!!! (<= ve >= gibi) 
select * from calisan_bilgi where calisanid between 1 and 4

-- distinct kulanimi (kaç farklý)
-- select distinct (stunAdi) from (tabloAdi) ==> O stuna ait kaç farklý deðer olduðunu döndürür. Bu sorgu Erkek ve Kadýn olmak üzere 2 tane deðer döndürüyor
select distinct cinsiyet from calisan_bilgi

-- order by (siralama) kullanimi
-- select * from (tabloAdi) order by (stunAdi) asc/desc
-- ascending : artan a-z / 1-9 (asc)
--descending : azalan z-a / 9-1 (desc)
select * from calisan_bilgi order by calisanid desc

select * from kitap_bilgi

-- MATEMATÝKSEL FONKSÝYONLAR
--max kullanimi
--select max(sutunAdi) from (tabloAdi) 
select max(sayfaSayisi) from kitap_bilgi

--min kullanimi
-- select min(sutunAdi) from (tabloAdi)
select min(adet) from kitap_bilgi

-- sum kullanimi (toplam)
-- select sum(sutunAdi) from (tabloAdi)
select sum(sayfaSayisi) from kitap_bilgi

--avg (ortalama) kullanimi
--select avg(sutunAdi) from (tabloAdi)
select avg(adet) as 'Ortalama' from kitap_bilgi

--count (adet,sayi) kullanimi
-- select count(sutunAdi) from (tabloAdi)
select count(kitapTur) from kitap_bilgi
select count(distinct kitapTur) as 'Türlerin adet sayýsý' from kitap_bilgi

--METÝNSEL FONKSÝYONLAR
-- upper kullanimi
--select upper(sutunAdi) from (tabloAdi)
select upper(kitapÝsim) from kitap_bilgi

--lower kullanimi
--select lower(sutunAdi) from (tabloAdi)
select lower(kitapYazar) from kitap_bilgi

-- substring kullanimi
-- select subs(sutunAdi,baslangýcKarakteri,kacKarakterGidecegi) from (tabloAdi)
select SUBSTRING(kitapYazar,1,6) from kitap_bilgi where kitapid=5 -- kitap_bilgi tablosundaki 'kitapid=5' e eþit olan deðerin 'kitapYazar' deðereini 1. karakterinden baþla (2. parametre baþlangýcý ifade eder)ve 6. (3. parametre kaç karakter kapsayacaðýný belirler)karaktere kadar giderek ekrana çýktý ver.
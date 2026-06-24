--use AdventureWorks2022

-- SafetyStockLevel 100 e eþit olan ve productID si 400 den küçük olanlar
select * from Production.Product where SafetyStockLevel=1000 and ProductID<400

-- productID si 2 ye eþit olan kayýtý getir
select * from Production.Product where ProductID=2

-- HumanResources.Employee tablosunda jobTitle deðeri 'Design Engineer' a eþit olan ve 'BusinessEntityID' deðeri 5 e kalansýz bölünebilenlerin kayýdýný getir
select * from HumanResources.Employee where JobTitle='Design Engineer' and BusinessEntityID%5=0

-- farklý iki sorguyu tek satýrda yazýyormuþ gibi olur 14. ve 15. satýrdaki sorgularý toplayýp tek seferde yazdýrýr
--HumanResources.Employee tablosunda jobTitle deðeri 'Design Engineer' a eþit olan veya 'BusinessEntityID' deðeri 5 e kalansýz bölünebilenlerin kayýdýný getir
select * from HumanResources.Employee where JobTitle='Design Engineer' or BusinessEntityID%5=0
select * from HumanResources.Employee where JobTitle='Design Engineer'
select * from HumanResources.Employee where BusinessEntityID%5=0

-- Person.Person tablosundaki PersonType sutununun deðerini 'kisiTuru' , FirstName sutununu 'isim' ve LastName sutununu 'soyisim' olarak isimlendir. Tablodaki adlarý deðiþmez sadece çýktý verirken yeni adlarý altýnda sunulur
select PersonType as 'kisiTuru',FirstName as 'isim',LastName as 'soyisim' from Person.Person

-- Sales.SalesOrderDetail tablosunda SalesOrderDetailID deðerinde (1,2,3) olanlarý getir
--select * from Sales.SalesOrderDetail where SalesOrderDetailID=1 or SalesOrderDetailID=2 or SalesOrderDetailID=3 -- Ayný iþi görür, günü kurtarýr ama "in kullanýmý daha pratik"
select * from Sales.SalesOrderDetail where SalesOrderDetailID in (1,2,3)

-- Production.Product tablosunda Name deðerindekilerde 'A' harfi ile baþlayanlarý getir.
select * from Production.Product where Name like '%Road%'

-- Production.Product tablosunda bulunan ProductID nin içerisinde bulunan deðerlerin 1 ile 400 arasýndakileri döndür. Girilen iki sayýda aralýða dahildir!!!!
-- select * from Production.Product where ProductID >=1 and ProductID<=400 -- iþe yarar ama between önerilir
select * from Production.Product where ProductID between 1 and 400 

-- Person.Person tablosunda bulunan PersonType stununda kaç farklý deðer olduðunu döndürür. (IN,EM,SP,SC,VC,GC)=>6 adet
select distinct PersonType from Person.Person

--Sales.SalesOrderDetail tablosundaki 'UnitPrice' stunundaki deðerleri azdan çoða / küçükten büyüðe doðru sýrala 
-- ascending : artan a-z / 1-9 (asc)
--descending : azalan z-a / 9-1 (desc)
select * from Sales.SalesOrderDetail order by UnitPrice asc
select * from Sales.SalesOrderDetail order by UnitPrice desc

-- MATEMATÝKSEL FONKÝSYONLAR
-- Sales.SalesOrderDetail tablosunda bulunan UnitPrice stunundaki en yüksek deðeri çek
select * from Sales.SalesOrderDetail 
select max(UnitPrice) from Sales.SalesOrderDetail
select max(SalesOrderDetailID) from Sales.SalesOrderDetail -- SalesOrderDetailID si en yüksek deðeri göster.

-- Sales.SalesOrderDetail tablosundaki ProductID deðerlerinin en küçük deðerini göster.
select min(ProductID) from Sales.SalesOrderDetail
select min(UnitPrice) as 'En dusuk UnitPrice', max(UnitPrice) as 'En büyük UnitPrice' from Sales.SalesOrderDetail

-- Sales.SalesOrderDetail tablosundaki UnitPrice sutununda bulunan tüm deðerlerin toplamýný gösterir.
select sum(UnitPrice) as 'Toplam' from Sales.SalesOrderDetail

--Sales.SalesOrderDetail tablosundaki UnitPrice stunundaki datalarýn ortalamasýný al ve 'Ortalama' adýnda geri dön ve UnitPrice sutunundaki datalarýn toplamýný al 'Toplamý' adýnda geri dön
select avg(UnitPrice) as 'Ortalama', sum(UnitPrice) as 'Toplamý' from Sales.SalesOrderDetail

-- Person.Person tablosundaki BusinessEntityID sutununda kaç adet veri giriþi olduðunu gösterir
select count(BusinessEntityID) from Person.Person
select * from Person.Person
select count(distinct PersonType) from Person.Person

select * from Production.Product 
select * from Person.Person


--Production.Product tablosundaki name sutunundaki tüm deðerleri büyük harfe çevirerek göster. Yansýtma iþleminde öyle gösterir tablodaki deðerleri kalýcý olarak çevirmez !!
select upper(Name) as 'Name' from Production.Product

-- Person.Person tablonudaki PersonType sutundaki tüm deðerleri küçük harfe çevir ve yansýt . Tabloda bulunan gerçek deðerini deðiþtirmez sadece yansýtmas sýrasýnda bir deðiþime uðrar.
select lower(PersonType) as 'PersonType', upper(PersonType) as 'PersonType' from Person.Person

--Person.Person tablosundaki 'BusinessEntityID deðeri 3 olan kiþinin FirstName sutunundaki deðerinin 1. karakterden baþla 5.karaktere kadar devam et ' Roberto iken çýktýsý ==> Rober
select substring(FirstName,1,5) from Person.Person where BusinessEntityID =3
select substring(FirstName,1,5) from Person.Person order by substring(FirstName,1,5) asc
select * from Person.Person order by substring(FirstName,1,5) asc

select SUBSTRING ('Eren ÇITAK',6,5) as 'Ýsim' -- Ýlla bir tablodan çekmemize gerek yok bu tarz kendi datalýrýmýz yazabiliriz. ==> 6. karakter 'Ç' harfine denk geliyor Ç harfi dahil 5 karakter sonrasýnýn çýktýsý => ÇITAK
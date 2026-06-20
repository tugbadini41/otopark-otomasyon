-- =============================================
-- Otopark Otomasyonu — Veritabanı Kurulum Scripti
-- =============================================

USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'otopark')
    CREATE DATABASE [otopark];
GO

USE [otopark];
GO

-- ─────────────────────────────────────────────
-- TABLOLAR
-- ─────────────────────────────────────────────

-- arac_durumu: Park yerlerinin BOŞ / DOLU durumu
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='arac_durumu' AND xtype='U')
CREATE TABLE [dbo].[arac_durumu](
    [park_yeri] NVARCHAR(30) NOT NULL,
    [durumu]    NVARCHAR(10) NOT NULL DEFAULT 'BOŞ',
    CONSTRAINT [PK_arac_durumu] PRIMARY KEY ([park_yeri])
);
GO

-- arac_sahibi: Araç sahibi ve araç bilgileri
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='arac_sahibi' AND xtype='U')
CREATE TABLE [dbo].[arac_sahibi](
    [tc_kimlik]    NVARCHAR(11)  NOT NULL,
    [ad]           NVARCHAR(30)  NOT NULL,
    [soyad]        NVARCHAR(30)  NOT NULL,
    [cep_telefonu] NVARCHAR(15)  NOT NULL,
    [plaka_no]     NVARCHAR(20)  NOT NULL,
    [arac_marka]   NVARCHAR(30)  NOT NULL,
    [arac_renk]    NVARCHAR(20)  NOT NULL,
    [park_yeri]    NVARCHAR(20)  NOT NULL,
    CONSTRAINT [PK_arac_sahibi] PRIMARY KEY ([tc_kimlik])
);
GO

-- marka_bilgileri: Araç markaları
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='marka_bilgileri' AND xtype='U')
CREATE TABLE [dbo].[marka_bilgileri](
    [marka] NVARCHAR(50) NOT NULL,
    CONSTRAINT [PK_marka_bilgileri] PRIMARY KEY ([marka])
);
GO

-- renk_bilgileri: Araç renkleri
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='renk_bilgileri' AND xtype='U')
CREATE TABLE [dbo].[renk_bilgileri](
    [renk] NVARCHAR(20) NOT NULL,
    CONSTRAINT [PK_renk_bilgileri] PRIMARY KEY ([renk])
);
GO

-- ─────────────────────────────────────────────
-- SEED DATA (Başlangıç Verileri)
-- ─────────────────────────────────────────────

-- 10 park yeri — hepsi başlangıçta BOŞ
IF NOT EXISTS (SELECT * FROM arac_durumu WHERE park_yeri = 'Parkyeri-1')
BEGIN
    INSERT INTO [dbo].[arac_durumu] ([park_yeri], [durumu]) VALUES
    ('Parkyeri-1',  'BOŞ'),
    ('Parkyeri-2',  'BOŞ'),
    ('Parkyeri-3',  'BOŞ'),
    ('Parkyeri-4',  'BOŞ'),
    ('Parkyeri-5',  'BOŞ'),
    ('Parkyeri-6',  'BOŞ'),
    ('Parkyeri-7',  'BOŞ'),
    ('Parkyeri-8',  'BOŞ'),
    ('Parkyeri-9',  'BOŞ'),
    ('Parkyeri-10', 'BOŞ');
END
GO

-- Araç markaları
IF NOT EXISTS (SELECT * FROM marka_bilgileri WHERE marka = 'Audi')
BEGIN
    INSERT INTO [dbo].[marka_bilgileri] ([marka]) VALUES
    ('Alfa Romeo'), ('Aston Martin'), ('Audi'), ('Bentley'),
    ('BMW'), ('Bugatti'), ('Chevrolet'), ('Chrysler'),
    ('Citroen'), ('Dacia'), ('Fiat'), ('Ford'),
    ('Honda'), ('Hyundai'), ('Jaguar'), ('Jeep'),
    ('Kia'), ('Lamborghini'), ('Land Rover'), ('Lexus'),
    ('Maserati'), ('Mazda'), ('Mercedes-Benz'), ('MINI'),
    ('Mitsubishi'), ('Nissan'), ('Opel'), ('Peugeot'),
    ('Porsche'), ('Renault'), ('Rolls-Royce'), ('Seat'),
    ('Skoda'), ('Subaru'), ('Suzuki'), ('Tesla'),
    ('Tofaş'), ('Toyota'), ('Volkswagen'), ('Volvo');
END
GO

-- Araç renkleri
IF NOT EXISTS (SELECT * FROM renk_bilgileri WHERE renk = 'Beyaz')
BEGIN
    INSERT INTO [dbo].[renk_bilgileri] ([renk]) VALUES
    ('Beyaz'), ('Siyah'), ('Gri'), ('Gümüş'),
    ('Kırmızı'), ('Mavi'), ('Lacivert'), ('Yeşil'),
    ('Sarı'), ('Turuncu'), ('Kahverengi'), ('Bej'),
    ('Pembe'), ('Mor'), ('Altın');
END
GO

-- ─────────────────────────────────────────────
-- STORED PROCEDURES
-- ─────────────────────────────────────────────

-- 1. arac_durumu_göster
IF OBJECT_ID('dbo.arac_durumu_göster','P') IS NOT NULL DROP PROCEDURE dbo.[arac_durumu_göster];
GO
CREATE PROCEDURE [dbo].[arac_durumu_göster]
AS BEGIN
    SELECT * FROM arac_durumu ORDER BY park_yeri;
END
GO

-- 2. arac_sahibi_göster
IF OBJECT_ID('dbo.arac_sahibi_göster','P') IS NOT NULL DROP PROCEDURE dbo.[arac_sahibi_göster];
GO
CREATE PROCEDURE [dbo].[arac_sahibi_göster]
AS BEGIN
    SELECT * FROM arac_sahibi ORDER BY ad, soyad;
END
GO

-- 3. arac_sahibi_kayit (TC mükerrerlik kontrolü)
IF OBJECT_ID('dbo.arac_sahibi_kayit','P') IS NOT NULL DROP PROCEDURE dbo.arac_sahibi_kayit;
GO
CREATE PROCEDURE [dbo].[arac_sahibi_kayit]
(
    @tc_kimlik    NVARCHAR(11),
    @ad           NVARCHAR(30),
    @soyad        NVARCHAR(30),
    @cep_telefonu NVARCHAR(15),
    @plaka_no     NVARCHAR(20),
    @arac_marka   NVARCHAR(30),
    @arac_renk    NVARCHAR(20),
    @park_yeri    NVARCHAR(20)
)
AS BEGIN
    IF EXISTS (SELECT 1 FROM arac_sahibi WHERE tc_kimlik = @tc_kimlik)
        PRINT 'Bu TC kimlik numarası zaten kayıtlı!'
    ELSE
        INSERT INTO arac_sahibi(tc_kimlik,ad,soyad,cep_telefonu,plaka_no,arac_marka,arac_renk,park_yeri)
        VALUES (@tc_kimlik,@ad,@soyad,@cep_telefonu,@plaka_no,@arac_marka,@arac_renk,@park_yeri);
END
GO

-- 4. arac_sahibi_güncelle
IF OBJECT_ID('dbo.arac_sahibi_güncelle','P') IS NOT NULL DROP PROCEDURE dbo.[arac_sahibi_güncelle];
GO
CREATE PROCEDURE [dbo].[arac_sahibi_güncelle]
(
    @tc_kimlik    NVARCHAR(11),
    @ad           NVARCHAR(30),
    @soyad        NVARCHAR(30),
    @cep_telefonu NVARCHAR(15),
    @plaka_no     NVARCHAR(20),
    @arac_marka   NVARCHAR(30),
    @arac_renk    NVARCHAR(20)
)
AS BEGIN
    UPDATE arac_sahibi
    SET ad=@ad, soyad=@soyad, cep_telefonu=@cep_telefonu,
        plaka_no=@plaka_no, arac_marka=@arac_marka, arac_renk=@arac_renk
    WHERE tc_kimlik = @tc_kimlik;
END
GO

-- 5. arac_sahibi_sil
IF OBJECT_ID('dbo.arac_sahibi_sil','P') IS NOT NULL DROP PROCEDURE dbo.arac_sahibi_sil;
GO
CREATE PROCEDURE [dbo].[arac_sahibi_sil]
(@tc_kimlik NVARCHAR(11))
AS BEGIN
    DELETE FROM arac_sahibi WHERE tc_kimlik = @tc_kimlik;
END
GO

-- 6. plaka_sil (plakaya göre silme — Otoparktan Ayrıl)
IF OBJECT_ID('dbo.plaka_sil','P') IS NOT NULL DROP PROCEDURE dbo.plaka_sil;
GO
CREATE PROCEDURE [dbo].[plaka_sil]
(@plaka_no NVARCHAR(20))
AS BEGIN
    DELETE FROM arac_sahibi WHERE plaka_no = @plaka_no;
END
GO

-- 7. arac_sahibi_plaka_secimi
IF OBJECT_ID('dbo.arac_sahibi_plaka_secimi','P') IS NOT NULL DROP PROCEDURE dbo.arac_sahibi_plaka_secimi;
GO
CREATE PROCEDURE [dbo].[arac_sahibi_plaka_secimi]
(@plaka_no NVARCHAR(20))
AS BEGIN
    SELECT * FROM arac_sahibi WHERE plaka_no = @plaka_no;
END
GO

-- 8. arac_sahibi_parkyeri_secimi
IF OBJECT_ID('dbo.arac_sahibi_parkyeri_secimi','P') IS NOT NULL DROP PROCEDURE dbo.arac_sahibi_parkyeri_secimi;
GO
CREATE PROCEDURE [dbo].[arac_sahibi_parkyeri_secimi]
(@park_yeri NVARCHAR(20))
AS BEGIN
    SELECT * FROM arac_sahibi WHERE park_yeri = @park_yeri;
END
GO

-- 9. aracdurumu_güncelle (park yeri → DOLU)
IF OBJECT_ID('dbo.aracdurumu_güncelle','P') IS NOT NULL DROP PROCEDURE dbo.[aracdurumu_güncelle];
GO
CREATE PROCEDURE [dbo].[aracdurumu_güncelle]
(@park_yeri NVARCHAR(30))
AS BEGIN
    UPDATE arac_durumu SET durumu = 'DOLU' WHERE park_yeri = @park_yeri;
END
GO

-- 10. aracdurumubos_güncelle (park yeri → BOŞ)
IF OBJECT_ID('dbo.aracdurumubos_güncelle','P') IS NOT NULL DROP PROCEDURE dbo.[aracdurumubos_güncelle];
GO
CREATE PROCEDURE [dbo].[aracdurumubos_güncelle]
(@park_yeri NVARCHAR(30))
AS BEGIN
    UPDATE arac_durumu SET durumu = 'BOŞ' WHERE park_yeri = @park_yeri;
END
GO

-- 11. park_yeri_bos (BOŞ park yerlerini listele)
IF OBJECT_ID('dbo.park_yeri_bos','P') IS NOT NULL DROP PROCEDURE dbo.park_yeri_bos;
GO
CREATE PROCEDURE [dbo].[park_yeri_bos]
AS BEGIN
    SELECT * FROM arac_durumu WHERE durumu = 'BOŞ' ORDER BY park_yeri;
END
GO

-- 12. aracdurumu_dolu_göster
IF OBJECT_ID('dbo.aracdurumu_dolu_göster','P') IS NOT NULL DROP PROCEDURE dbo.[aracdurumu_dolu_göster];
GO
CREATE PROCEDURE [dbo].[aracdurumu_dolu_göster]
AS BEGIN
    SELECT * FROM arac_durumu WHERE durumu = 'DOLU';
END
GO

-- 13. markabilgileri
IF OBJECT_ID('dbo.markabilgileri','P') IS NOT NULL DROP PROCEDURE dbo.markabilgileri;
GO
CREATE PROCEDURE [dbo].[markabilgileri]
AS BEGIN
    SELECT marka FROM marka_bilgileri ORDER BY marka;
END
GO

-- 14. marka_kayit
IF OBJECT_ID('dbo.marka_kayit','P') IS NOT NULL DROP PROCEDURE dbo.marka_kayit;
GO
CREATE PROCEDURE [dbo].[marka_kayit]
(@marka NVARCHAR(50))
AS BEGIN
    IF NOT EXISTS (SELECT 1 FROM marka_bilgileri WHERE marka = @marka)
        INSERT INTO marka_bilgileri(marka) VALUES (@marka);
END
GO

-- 15. renkbilgileri
IF OBJECT_ID('dbo.renkbilgileri','P') IS NOT NULL DROP PROCEDURE dbo.renkbilgileri;
GO
CREATE PROCEDURE [dbo].[renkbilgileri]
AS BEGIN
    SELECT renk FROM renk_bilgileri ORDER BY renk;
END
GO

-- 16. renk_kayit
IF OBJECT_ID('dbo.renk_kayit','P') IS NOT NULL DROP PROCEDURE dbo.renk_kayit;
GO
CREATE PROCEDURE [dbo].[renk_kayit]
(@renk NVARCHAR(30))
AS BEGIN
    IF NOT EXISTS (SELECT 1 FROM renk_bilgileri WHERE renk = @renk)
        INSERT INTO renk_bilgileri(renk) VALUES (@renk);
END
GO

-- 17. aracdurumu_aracsahibi_baglantı (JOIN)
IF OBJECT_ID('dbo.aracdurumu_aracsahibi_baglantı','P') IS NOT NULL DROP PROCEDURE dbo.[aracdurumu_aracsahibi_baglantı];
GO
CREATE PROCEDURE [dbo].[aracdurumu_aracsahibi_baglantı]
AS BEGIN
    SELECT
        a.park_yeri, a.durumu,
        s.tc_kimlik, s.ad, s.soyad, s.cep_telefonu, s.plaka_no, s.arac_marka, s.arac_renk
    FROM arac_durumu a
    LEFT JOIN arac_sahibi s ON a.park_yeri = s.park_yeri
    ORDER BY a.park_yeri;
END
GO

PRINT '✅ Otopark veritabanı ve tüm stored procedure''lar başarıyla oluşturuldu!';
GO

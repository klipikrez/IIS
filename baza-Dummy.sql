
-- =====================================================
-- TEST PODACI ZA A1 - REGIONALNI ZELEZNICKI SAOBRACAJ
-- MICROSOFT SQL SERVER
-- =====================================================

-- 1. VRSTE LINIJA

INSERT INTO VrstaLinije (naziv, opis, status)
VALUES
(N'Regionalna', N'Linije koje povezuju gradove unutar regiona', N'Aktivan'),
(N'Medjuregionalna', N'Linije koje povezuju razlicite regione Srbije', N'Aktivan'),
(N'Gradsko-prigradska', N'Linije za gradski i prigradski saobracaj', N'Aktivan');


-- 2. STANICE

INSERT INTO Stanica (naziv, naselje, status)
VALUES
(N'Beograd Centar', N'Beograd', N'Aktivan'),
(N'Zemun', N'Beograd', N'Aktivan'),
(N'Batajnica', N'Beograd', N'Aktivan'),
(N'Indjija', N'Indjija', N'Aktivan'),
(N'Novi Sad', N'Novi Sad', N'Aktivan'),
(N'Verbas', N'Verbas', N'Aktivan'),
(N'Subotica', N'Subotica', N'Aktivan');


-- 3. LINIJE

INSERT INTO Linija
(naziv, opis, rokIzmene, polaznaStanicaID, dolaznaStanicaID, vrstaLinijeID, status)
VALUES
(N'Beograd - Novi Sad',
 N'Veza Beograda i Novog Sada preko Zemuna, Batajnice i Indjije',
 60, 1, 5, 2, N'Aktivan'),

(N'Novi Sad - Subotica',
 N'Medjuregionalna linija preko Vrbasa',
 120, 5, 7, 2, N'Aktivan'),

(N'Beograd - Zemun',
 N'Prigradska linija izmedju Beograda i Zemuna',
 30, 1, 2, 3, N'Aktivan');


-- 4. STAJALISTA

INSERT INTO Stajalista (LinijaID, StanicaID, redosled)
VALUES
-- Beograd - Novi Sad
(1, 1, 1),
(1, 2, 2),
(1, 3, 3),
(1, 4, 4),
(1, 5, 5),

-- Novi Sad - Subotica
(2, 5, 1),
(2, 6, 2),
(2, 7, 3),

-- Beograd - Zemun
(3, 1, 1),
(3, 2, 2);


-- 5. POLASCI

INSERT INTO Polazak
(status, vremePolaska, vremeDolaska, LinijaID)
VALUES
(N'Aktivan', '2026-12-01 07:00', '2026-12-01 08:00', 1),
(N'Aktivan', '2026-12-01 10:00', '2026-12-01 11:00', 1),
(N'Aktivan', '2026-12-01 14:00', '2026-12-01 15:00', 1),
(N'Aktivan', '2026-12-01 08:00', '2026-12-01 10:00', 2),
(N'Aktivan', '2026-12-01 12:00', '2026-12-01 14:00', 2),
(N'Aktivan', '2026-12-01 09:00', '2026-12-01 09:20', 3);


-- 6. KATEGORIJE PUTNIKA

INSERT INTO KategorijaPutnika
(naziv, minimalneGodine, maksimalneGodine, status)
VALUES
(N'Mladji od 19 godina', 0, 18, N'Aktivan'),
(N'Odrasli', 19, 64, N'Aktivan'),
(N'65+', 65, NULL, N'Aktivan');


-- 7. TIPOVI PRETPLATE

INSERT INTO TipPretplate (naziv, trajanjeDana, status)
VALUES
(N'Nedeljna pretplata', 7, N'Aktivan'),
(N'Dvonedeljna pretplata', 14, N'Aktivan'),
(N'Mesecna pretplata', 30, N'Aktivan');


-- 8. VALUTE

INSERT INTO Valuta (naziv, oznaka, status)
VALUES
(N'Srpski dinar', N'RSD', N'Aktivan'),
(N'Evro', N'EUR', N'Aktivan');


-- 9. CENOVNIK - POJEDINACNE KARTE
-- Cene su izražene u RSD.
-- Mladji od 19 imaju 20% popusta.
-- Putnici 65+ imaju 30% popusta.

INSERT INTO Cenovnik
(LinijaID, KategorijaPutnikaID, TipPretplateID,
 ValutaID, cena, datumVazenjaOd, datumVazenjaDo, status)
VALUES

-- Beograd - Novi Sad
(1, 1, NULL, 1, 520, '2026-01-01', NULL, N'Aktivan'),
(1, 2, NULL, 1, 650, '2026-01-01', NULL, N'Aktivan'),
(1, 3, NULL, 1, 455, '2026-01-01', NULL, N'Aktivan'),

-- Novi Sad - Subotica
(2, 1, NULL, 1, 400, '2026-01-01', NULL, N'Aktivan'),
(2, 2, NULL, 1, 500, '2026-01-01', NULL, N'Aktivan'),
(2, 3, NULL, 1, 350, '2026-01-01', NULL, N'Aktivan'),

-- Beograd - Zemun
(3, 1, NULL, 1, 120, '2026-01-01', NULL, N'Aktivan'),
(3, 2, NULL, 1, 150, '2026-01-01', NULL, N'Aktivan'),
(3, 3, NULL, 1, 105, '2026-01-01', NULL, N'Aktivan');


-- 10. CENOVNIK - PRETPLATNE KARTE
-- Iznosi su primeri test cena.
-- Za svaku liniju, kategoriju i tip pretplate postoji cena.

INSERT INTO Cenovnik
(LinijaID, KategorijaPutnikaID, TipPretplateID,
 ValutaID, cena, datumVazenjaOd, datumVazenjaDo, status)

SELECT
    l.LinijaID,
    k.KategorijaPutnikaID,
    t.TipPretplateID,
    1,
    CAST(
        l.OsnovnaCena * t.Faktor * k.FaktorPopusta
        AS DECIMAL(12,2)
    ),
    '2026-01-01',
    NULL,
    N'Aktivan'
FROM
(
    VALUES
    (1, 6500.00),
    (2, 5000.00),
    (3, 1500.00)
) l(LinijaID, OsnovnaCena)
CROSS JOIN
(
    VALUES
    (1, 0.80),
    (2, 1.00),
    (3, 0.70)
) k(KategorijaPutnikaID, FaktorPopusta)
CROSS JOIN
(
    VALUES
    (1, 0.28),
    (2, 0.52),
    (3, 1.00)
) t(TipPretplateID, Faktor);


-- 11. PROMOCIJE

INSERT INTO Promocija
(naziv, opis, procenatPopusta, datumOd, datumDo, status)
VALUES
(N'Novogodisnja promocija',
 N'Popust za putovanja tokom novogodisnjih praznika',
 15.00, '2026-12-01', '2027-01-15', N'Aktivan'),

(N'Vikend putovanje',
 N'Popust za putovanja petkom, subotom i nedeljom',
 10.00, '2026-12-01', '2027-03-31', N'Aktivan'),

(N'Zimska akcija',
 N'Posebna zimska promocija na odabranoj liniji',
 20.00, '2026-12-15', '2027-02-28', N'Aktivan');


-- 12. POVEZIVANJE PROMOCIJA SA LINIJAMA

INSERT INTO PromocijaVaziZaLiniju (LinijaID, PromocijaID)
VALUES
(1, 1),
(2, 1),
(1, 2),
(3, 2),
(2, 3);


-- =====================================================
-- KRAJ UNOSA TEST PODATAKA
-- =====================================================

-- *******************************************************************************
-- *                                        				 *                                  
-- *       PROJEKTOWANIE BAZ DANYCH - LABORATORIUM 		 * 	 GRUPA:6 		               
-- *                                       					 *                                  
-- *******************************************************************************
-- * 																		     
-- *   Nazwisko i imię:		                                                         
-- * 																		     
-- *******************************************************************************
-- * 																		     
-- *   Nr indeksu:		                                                              
-- * 																		     
-- *******************************************************************************
-- *******************************************************************************
-- * 																		     
-- *   Temat projektu:		Drużyna koszykarska NBA                                                               
-- * 																		     
-- *******************************************************************************




-- -------------------------------------------------------------------------------
-- TWORZENIE STRUKTURY BAZY DANYCH                                            
-- -------------------------------------------------------------------------------

CREATE TABLE agent (
    id_agenta INTEGER NOT NULL,
    imię      VARCHAR2(30) NOT NULL,
    nazwisko  VARCHAR2(30) NOT NULL,
    pensja    NUMBER(10, 2) NOT NULL
);

ALTER TABLE agent ADD CONSTRAINT agent_pk PRIMARY KEY ( id_agenta );

CREATE TABLE college (
    id_college  INTEGER NOT NULL,
    stan        VARCHAR2(30) NOT NULL,
    miejscowość VARCHAR2(50) NOT NULL
);

ALTER TABLE college ADD CONSTRAINT college_pk PRIMARY KEY ( id_college );

CREATE TABLE dzial (
    id_działu     INTEGER NOT NULL,
    specjalizacja VARCHAR2(30) NOT NULL
);

ALTER TABLE dzial ADD CONSTRAINT dzial_pk PRIMARY KEY ( id_działu );

CREATE TABLE hala_sportowa (
    id_hali     INTEGER NOT NULL,
    lokalizacja VARCHAR2(100) NOT NULL
);

ALTER TABLE hala_sportowa ADD CONSTRAINT hala_sportowa_pk PRIMARY KEY ( id_hali );

CREATE TABLE his_testow_sprawn (
    id_testu              INTEGER NOT NULL,
    typ                   VARCHAR2(80) NOT NULL,
    data                  DATE NOT NULL,
    ocena                 VARCHAR2(2) NOT NULL,
    zawodnik_id_zawodnika INTEGER NOT NULL
);

ALTER TABLE his_testow_sprawn ADD CONSTRAINT his_testow_sprawn_pk PRIMARY KEY ( id_testu );

CREATE TABLE mecz (
    id_meczu                 INTEGER NOT NULL,
    lokalizacja              VARCHAR2(100) NOT NULL,
    data                     DATE NOT NULL,
    przeciwnik               VARCHAR2(50) NOT NULL,
    wynik                    VARCHAR2(7),
    trener_id_trenera        INTEGER NOT NULL,
    statystyki_id_statystyki INTEGER
);

CREATE UNIQUE INDEX mecz__idx ON
    mecz (
        statystyki_id_statystyki
    ASC );

ALTER TABLE mecz ADD CONSTRAINT mecz_pk PRIMARY KEY ( id_meczu );

CREATE TABLE relation_14 (
    mecz_id_meczu         INTEGER NOT NULL,
    zawodnik_id_zawodnika INTEGER NOT NULL
);

ALTER TABLE relation_14 ADD CONSTRAINT relation_14_pk PRIMARY KEY ( mecz_id_meczu,
                                                                    zawodnik_id_zawodnika );

CREATE TABLE relation_7 (
    zawodnik_id_zawodnika INTEGER NOT NULL,
    trening_id_treningu   INTEGER NOT NULL
);

ALTER TABLE relation_7 ADD CONSTRAINT relation_7_pk PRIMARY KEY ( zawodnik_id_zawodnika,
                                                                  trening_id_treningu );

CREATE TABLE relation_8 (
    trening_id_treningu           INTEGER NOT NULL,
    szkoleniowiec_id_szkoleniowca INTEGER NOT NULL
);

ALTER TABLE relation_8 ADD CONSTRAINT relation_8_pk PRIMARY KEY ( trening_id_treningu,
                                                                  szkoleniowiec_id_szkoleniowca );

CREATE TABLE statystyki (
    id_statystyki INTEGER NOT NULL,
    punkty        SMALLINT NOT NULL,
    asysty        SMALLINT NOT NULL,
    zbiórki       SMALLINT NOT NULL,
    bloki         SMALLINT NOT NULL,
    przechwyty    SMALLINT NOT NULL,
    mecz_id_meczu INTEGER NOT NULL
);

CREATE UNIQUE INDEX statystyki__idx ON
    statystyki (
        mecz_id_meczu
    ASC );

ALTER TABLE statystyki ADD CONSTRAINT statystyki_pk PRIMARY KEY ( id_statystyki );

CREATE TABLE szkoleniowiec (
    id_szkoleniowca INTEGER NOT NULL,
    imię            VARCHAR2(30) NOT NULL,
    nazwisko        VARCHAR2(30) NOT NULL,
    wiek            SMALLINT NOT NULL,
    pensja          NUMBER(10, 2) NOT NULL,
    dzial_id_działu INTEGER NOT NULL
);

ALTER TABLE szkoleniowiec ADD CONSTRAINT szkoleniowiec_pk PRIMARY KEY ( id_szkoleniowca );

CREATE TABLE trener (
    id_trenera   INTEGER NOT NULL,
    imię         VARCHAR2(30) NOT NULL,
    nazwisko     VARCHAR2(30) NOT NULL,
    wiek         SMALLINT NOT NULL,
    lata_kariery SMALLINT NOT NULL,
    pensja       NUMBER(10, 2) NOT NULL
);

ALTER TABLE trener ADD CONSTRAINT trener_pk PRIMARY KEY ( id_trenera );

CREATE TABLE trening (
    id_treningu           INTEGER NOT NULL,
    typ                   VARCHAR2(80) NOT NULL,
    data                  DATE NOT NULL,
    hala_sportowa_id_hali INTEGER NOT NULL
);

ALTER TABLE trening ADD CONSTRAINT trening_pk PRIMARY KEY ( id_treningu );

CREATE TABLE zawodnik (
    id_zawodnika       INTEGER NOT NULL,
    imię               VARCHAR2(30) NOT NULL,
    nazwisko           VARCHAR2(30) NOT NULL,
    pozycja            VARCHAR2(16) NOT NULL,
    wiek               SMALLINT NOT NULL,
    wzrost             SMALLINT NOT NULL,
    waga               SMALLINT NOT NULL,
    kontrakt           NUMBER(10, 2) NOT NULL,
    agent_id_agenta    INTEGER NOT NULL,
    college_id_college INTEGER NOT NULL
);

ALTER TABLE zawodnik ADD CONSTRAINT zawodnik_pk PRIMARY KEY ( id_zawodnika );

ALTER TABLE his_testow_sprawn
    ADD CONSTRAINT his_testow_sprawn_zawodnik_fk FOREIGN KEY ( zawodnik_id_zawodnika )
        REFERENCES zawodnik ( id_zawodnika );

ALTER TABLE mecz
    ADD CONSTRAINT mecz_statystyki_fk FOREIGN KEY ( statystyki_id_statystyki )
        REFERENCES statystyki ( id_statystyki );

ALTER TABLE mecz
    ADD CONSTRAINT mecz_trener_fk FOREIGN KEY ( trener_id_trenera )
        REFERENCES trener ( id_trenera );

ALTER TABLE relation_14
    ADD CONSTRAINT relation_14_mecz_fk FOREIGN KEY ( mecz_id_meczu )
        REFERENCES mecz ( id_meczu );

ALTER TABLE relation_14
    ADD CONSTRAINT relation_14_zawodnik_fk FOREIGN KEY ( zawodnik_id_zawodnika )
        REFERENCES zawodnik ( id_zawodnika );

ALTER TABLE relation_7
    ADD CONSTRAINT relation_7_trening_fk FOREIGN KEY ( trening_id_treningu )
        REFERENCES trening ( id_treningu );

ALTER TABLE relation_7
    ADD CONSTRAINT relation_7_zawodnik_fk FOREIGN KEY ( zawodnik_id_zawodnika )
        REFERENCES zawodnik ( id_zawodnika );

ALTER TABLE relation_8
    ADD CONSTRAINT relation_8_szkoleniowiec_fk FOREIGN KEY ( szkoleniowiec_id_szkoleniowca )
        REFERENCES szkoleniowiec ( id_szkoleniowca );

ALTER TABLE relation_8
    ADD CONSTRAINT relation_8_trening_fk FOREIGN KEY ( trening_id_treningu )
        REFERENCES trening ( id_treningu );

ALTER TABLE statystyki
    ADD CONSTRAINT statystyki_mecz_fk FOREIGN KEY ( mecz_id_meczu )
        REFERENCES mecz ( id_meczu );

ALTER TABLE szkoleniowiec
    ADD CONSTRAINT szkoleniowiec_dzial_fk FOREIGN KEY ( dzial_id_działu )
        REFERENCES dzial ( id_działu );

ALTER TABLE trening
    ADD CONSTRAINT trening_hala_sportowa_fk FOREIGN KEY ( hala_sportowa_id_hali )
        REFERENCES hala_sportowa ( id_hali );

ALTER TABLE zawodnik
    ADD CONSTRAINT zawodnik_agent_fk FOREIGN KEY ( agent_id_agenta )
        REFERENCES agent ( id_agenta );

ALTER TABLE zawodnik
    ADD CONSTRAINT zawodnik_college_fk FOREIGN KEY ( college_id_college )
        REFERENCES college ( id_college );

-- -------------------------------------------------------------------------------
-- POLECENIA:   5 X INSERT  DO WSZYSTKICH TABEL                                               
-- -------------------------------------------------------------------------------

INSERT INTO College (ID_college, Stan, Miejscowość)
VALUES (1, 'Teksas', 'Houston');
INSERT INTO College (ID_college, Stan, Miejscowość)
VALUES (2, 'Alaska', 'Anchorage');
INSERT INTO College (ID_college, Stan, Miejscowość)
VALUES (3, 'Hawaje', 'Honolulu');
INSERT INTO College (ID_college, Stan, Miejscowość)
VALUES (4, 'Wisconsin', 'Madison');
INSERT INTO College (ID_college, Stan, Miejscowość)
VALUES (5, 'Waszyngton', 'Spokane');

INSERT INTO Agent (ID_agenta, Imię, Nazwisko, Pensja)
VALUES (1, 'Jeff', 'Schwartz', 80698.12);
INSERT INTO Agent (ID_agenta, Imię, Nazwisko, Pensja)
VALUES (2, 'Rich', 'Paul', 72987.12);
INSERT INTO Agent (ID_agenta, Imię, Nazwisko, Pensja)
VALUES (3, 'Mark', 'Bartelstein', 58222.96);
INSERT INTO Agent (ID_agenta, Imię, Nazwisko, Pensja)
VALUES (4, 'Austin', 'Brown', 52874.45);
INSERT INTO Agent (ID_agenta, Imię, Nazwisko, Pensja)
VALUES (5, 'Aaron', 'Mintz', 44633.04);

INSERT INTO Zawodnik (ID_zawodnika, Imię, Nazwisko, Pozycja, Wiek, Wzrost, Waga, Kontrakt, AGENT_ID_AGENTA, COLLEGE_ID_COLLEGE)
VALUES (1, 'James', 'Harden', 'rozgrywajacy', 32, 196, 99, 47366760.00, 1, 1);
INSERT INTO Zawodnik (ID_zawodnika, Imię, Nazwisko, Pozycja, Wiek, Wzrost, Waga, Kontrakt, AGENT_ID_AGENTA, COLLEGE_ID_COLLEGE)
VALUES (2, 'Marek', 'Pietrowicz', 'rozgrywajacy', 22, 174, 68, 0.00, 1, 1);
INSERT INTO Zawodnik (ID_zawodnika, Imię, Nazwisko, Pozycja, Wiek, Wzrost, Waga, Kontrakt, AGENT_ID_AGENTA, COLLEGE_ID_COLLEGE)
VALUES (3, 'Kevin', 'Durant', 'skrzydłowy', 33, 208, 108, 42018900.00, 2, 3);
INSERT INTO Zawodnik (ID_zawodnika, Imię, Nazwisko, Pozycja, Wiek, Wzrost, Waga, Kontrakt, AGENT_ID_AGENTA, COLLEGE_ID_COLLEGE)
VALUES (4, 'Jack', 'Sikma', 'center', 66, 211, 104, 1000000.00, 3, 4);
INSERT INTO Zawodnik (ID_zawodnika, Imię, Nazwisko, Pozycja, Wiek, Wzrost, Waga, Kontrakt, AGENT_ID_AGENTA, COLLEGE_ID_COLLEGE)
VALUES (5, 'Nene', 'Hilario', 'center', 39, 211, 113, 7307009.00, 5, 2);
INSERT INTO Zawodnik (ID_zawodnika, Imię, Nazwisko, Pozycja, Wiek, Wzrost, Waga, Kontrakt, AGENT_ID_AGENTA, COLLEGE_ID_COLLEGE)
VALUES (6, 'PJ', 'Tucker', 'skrzydłowy', 37, 196, 111, 7000000.00, 4, 5);
INSERT INTO Zawodnik (ID_zawodnika, Imię, Nazwisko, Pozycja, Wiek, Wzrost, Waga, Kontrakt, AGENT_ID_AGENTA, COLLEGE_ID_COLLEGE)
VALUES (7, 'Stephen', 'Curry', 'rozgrywajacy', 33, 188, 83, 45780966.00, 3, 5);
INSERT INTO Zawodnik (ID_zawodnika, Imię, Nazwisko, Pozycja, Wiek, Wzrost, Waga, Kontrakt, AGENT_ID_AGENTA, COLLEGE_ID_COLLEGE)
VALUES (8, 'Alperen', 'Sengun', 'center', 19, 206, 106, 3214860.00, 4, 2);

INSERT INTO His_testow_sprawn (ID_testu, Typ, Data, Ocena, ZAWODNIK_ID_ZAWODNIKA)
VALUES (1, 'wytrzymałościowy', '2022-02-14', 'B-', 1);
INSERT INTO His_testow_sprawn (ID_testu, Typ, Data, Ocena, ZAWODNIK_ID_ZAWODNIKA)
VALUES (2, 'siłowy', '2022-02-16', 'B', 1);
INSERT INTO His_testow_sprawn (ID_testu, Typ, Data, Ocena, ZAWODNIK_ID_ZAWODNIKA)
VALUES (3, 'wytrzymałościowy', '2022-02-18', 'C+', 3);
INSERT INTO His_testow_sprawn (ID_testu, Typ, Data, Ocena, ZAWODNIK_ID_ZAWODNIKA)
VALUES (4, 'zwinnościowy', '2022-03-02', 'A-', 4);
INSERT INTO His_testow_sprawn (ID_testu, Typ, Data, Ocena, ZAWODNIK_ID_ZAWODNIKA)
VALUES (5, 'zwinnościowy', '2022-03-03', 'A+', 5);
INSERT INTO His_testow_sprawn (ID_testu, Typ, Data, Ocena, ZAWODNIK_ID_ZAWODNIKA)
VALUES (6, 'rzutowy', '2022-03-05', 'B', 4);
INSERT INTO His_testow_sprawn (ID_testu, Typ, Data, Ocena, ZAWODNIK_ID_ZAWODNIKA)
VALUES (7, 'rzutowy', '2022-03-08', 'D', 2);
INSERT INTO His_testow_sprawn (ID_testu, Typ, Data, Ocena, ZAWODNIK_ID_ZAWODNIKA)
VALUES (8, 'kondycyjny', '2022-03-08', 'D+', 3);


INSERT INTO Trener (ID_trenera, Imię, Nazwisko, Wiek, Lata_kariery, Pensja)
VALUES (1, 'Mike', 'DAntoni', 70, 28, 4000000.00);
INSERT INTO Trener (ID_trenera, Imię, Nazwisko, Wiek, Lata_kariery, Pensja)
VALUES (2, 'Doc', 'Rivers', 60, 22, 8000000.00);
INSERT INTO Trener (ID_trenera, Imię, Nazwisko, Wiek, Lata_kariery, Pensja)
VALUES (3, 'Gregg', 'Popovich', 73, 32, 3500000.00);
INSERT INTO Trener (ID_trenera, Imię, Nazwisko, Wiek, Lata_kariery, Pensja)
VALUES (4, 'Brad', 'Stevens', 45, 12, 2000000.00);
INSERT INTO Trener (ID_trenera, Imię, Nazwisko, Wiek, Lata_kariery, Pensja)
VALUES (5, 'Steve', 'Kerr', 56, 18, 4750000.00);

INSERT INTO Dzial (ID_działu, Specjalizacja)
VALUES (1, 'zwinność');
INSERT INTO Dzial (ID_działu, Specjalizacja)
VALUES (2, 'szybkość');
INSERT INTO Dzial (ID_działu, Specjalizacja)
VALUES (3, 'kondycja');
INSERT INTO Dzial (ID_działu, Specjalizacja)
VALUES (4, 'wytrzymalość');
INSERT INTO Dzial (ID_działu, Specjalizacja)
VALUES (5, 'siła');
INSERT INTO Dzial (ID_działu, Specjalizacja)
VALUES (6, 'rzut');

INSERT INTO Szkoleniowiec (ID_szkoleniowca, Imię, Nazwisko, Wiek, Pensja, DZIAL_ID_DZIAŁU)
VALUES (1, 'Steve', 'Nash', 47, 125000.00, 1);
INSERT INTO Szkoleniowiec (ID_szkoleniowca, Imię, Nazwisko, Wiek, Pensja, DZIAL_ID_DZIAŁU)
VALUES (2, 'Kyle', 'Korver', 43, 108500.00, 6);
INSERT INTO Szkoleniowiec (ID_szkoleniowca, Imię, Nazwisko, Wiek, Pensja, DZIAL_ID_DZIAŁU)
VALUES (3, 'John', 'Stockton', 48, 140325.00, 3);
INSERT INTO Szkoleniowiec (ID_szkoleniowca, Imię, Nazwisko, Wiek, Pensja, DZIAL_ID_DZIAŁU)
VALUES (4, 'LeBron', 'James', 36, 70000.00, 4);
INSERT INTO Szkoleniowiec (ID_szkoleniowca, Imię, Nazwisko, Wiek, Pensja, DZIAL_ID_DZIAŁU)
VALUES (5, 'Danny', 'Green', 34, 420080.00, 1);
INSERT INTO Szkoleniowiec (ID_szkoleniowca, Imię, Nazwisko, Wiek, Pensja, DZIAL_ID_DZIAŁU)
VALUES (6, 'Casper', 'Ruud', 23, 375020.00, 6);
INSERT INTO Szkoleniowiec (ID_szkoleniowca, Imię, Nazwisko, Wiek, Pensja, DZIAL_ID_DZIAŁU)
VALUES (7, 'Hakeem', 'Olajuwon', 59, 500230.00, 3);
INSERT INTO Szkoleniowiec (ID_szkoleniowca, Imię, Nazwisko, Wiek, Pensja, DZIAL_ID_DZIAŁU)
VALUES (8, 'Kareem', 'Abdul-Jabbar', 75, 130000.00, 3);
INSERT INTO Szkoleniowiec (ID_szkoleniowca, Imię, Nazwisko, Wiek, Pensja, DZIAL_ID_DZIAŁU)
VALUES (9, 'Kristaps', 'Porzingis', 19, 40000.00, 2);
INSERT INTO Szkoleniowiec (ID_szkoleniowca, Imię, Nazwisko, Wiek, Pensja, DZIAL_ID_DZIAŁU)
VALUES (10, 'Jerry', 'West', 83, 175863.00, 3);


INSERT INTO Hala_sportowa (ID_hali, Lokalizacja)
VALUES (1, 'USA_Waszyngton_334_1st_Avenue_North');
INSERT INTO Hala_sportowa (ID_hali, Lokalizacja)
VALUES (2, 'USA_Waszyngton_300_W_Harrison_St');
INSERT INTO Hala_sportowa (ID_hali, Lokalizacja)
VALUES (3, 'USA_Waszyngton_112_Roy_St');
INSERT INTO Hala_sportowa (ID_hali, Lokalizacja)
VALUES (4, 'USA_Waszyngton_2901_3rd_Ave');
INSERT INTO Hala_sportowa (ID_hali, Lokalizacja)
VALUES (5, 'USA_Waszyngton_334_211_Dexter_Ave_N');

INSERT INTO Trening (ID_treningu, Typ, Data, HALA_SPORTOWA_ID_HALI)
VALUES (1, 'wytrzymałościowy', '2022-04-10', 1);
INSERT INTO Trening (ID_treningu, Typ, Data, HALA_SPORTOWA_ID_HALI)
VALUES (2, 'rzutowy', '2022-04-14', 1);
INSERT INTO Trening (ID_treningu, Typ, Data, HALA_SPORTOWA_ID_HALI)
VALUES (3, 'rzutowy', '2022-04-16', 2);
INSERT INTO Trening (ID_treningu, Typ, Data, HALA_SPORTOWA_ID_HALI)
VALUES (4, 'siłowy', '2022-04-18', 2);
INSERT INTO Trening (ID_treningu, Typ, Data, HALA_SPORTOWA_ID_HALI)
VALUES (5, 'wytrzymałościowy', '2022-04-21', 4);
INSERT INTO Trening (ID_treningu, Typ, Data, HALA_SPORTOWA_ID_HALI)
VALUES (6, 'rzutowy', '2022-04-22', 5);
INSERT INTO Trening (ID_treningu, Typ, Data, HALA_SPORTOWA_ID_HALI)
VALUES (7, 'siłowy+kondycyjny', '2022-05-24', 3);
INSERT INTO Trening (ID_treningu, Typ, Data, HALA_SPORTOWA_ID_HALI)
VALUES (8, 'kondycyjny', '2022-05-28', 4);
INSERT INTO Trening (ID_treningu, Typ, Data, HALA_SPORTOWA_ID_HALI)
VALUES (9, 'siłowy', '2022-05-30', 4);

INSERT INTO Mecz (ID_meczu, Lokalizacja, Data, Przeciwnik, Wynik, TRENER_ID_TRENERA)
VALUES (1, 'USA_Texas_1510_Polk_St', '2022-04-12', 'Houston Rockets', '108:124', 1);
INSERT INTO Mecz (ID_meczu, Lokalizacja, Data, Przeciwnik, Wynik, TRENER_ID_TRENERA)
VALUES (2, 'USA_Waszyngton_334_1st_Avenue_North', '2022-04-14', 'Utah Jazz', '112:111', 1);
INSERT INTO Mecz (ID_meczu, Lokalizacja, Data, Przeciwnik, Wynik, TRENER_ID_TRENERA)
VALUES (3, 'USA_Waszyngton_334_1st_Avenue_North', '2022-04-15', 'Minnesota Timberwolves', '132:98', 1);
INSERT INTO Mecz (ID_meczu, Lokalizacja, Data, Przeciwnik, Wynik, TRENER_ID_TRENERA)
VALUES (4, 'USA_Tennessee_191_Beale_St', '2022-04-18', 'Memphis Grizzlies', '120:114', 1);
INSERT INTO Mecz (ID_meczu, Lokalizacja, Data, Przeciwnik, Wynik, TRENER_ID_TRENERA)
VALUES (5, 'USA_Waszyngton_334_1st_Avenue_North', '2022-04-20', 'Philadelphia 76ers', '102:109', 1);
INSERT INTO Mecz (ID_meczu, Lokalizacja, Data, Przeciwnik, Wynik, TRENER_ID_TRENERA)
VALUES (6, 'USA_Waszyngton_334_1st_Avenue_North', '2022-09-11', 'Cleveland Cavaliers', null, 1);
INSERT INTO Mecz (ID_meczu, Lokalizacja, Data, Przeciwnik, Wynik, TRENER_ID_TRENERA)
VALUES (7, 'USA_Waszyngton_334_1st_Avenue_North', '2022-09-18', 'Golden State Warriors', null, 1);

INSERT INTO Statystyki (ID_STATYSTYKI, Punkty, Asysty, Zbiórki, Bloki, Przechwyty, MECZ_ID_MECZU)
VALUES (1, 108, 34, 48, 7, 11, 1);
INSERT INTO Statystyki (ID_STATYSTYKI, Punkty, Asysty, Zbiórki, Bloki, Przechwyty, MECZ_ID_MECZU)
VALUES (2, 112, 26, 52, 6, 8, 2);
INSERT INTO Statystyki (ID_STATYSTYKI, Punkty, Asysty, Zbiórki, Bloki, Przechwyty, MECZ_ID_MECZU)
VALUES (3, 132, 30, 53, 6, 12, 3);
INSERT INTO Statystyki (ID_STATYSTYKI, Punkty, Asysty, Zbiórki, Bloki, Przechwyty, MECZ_ID_MECZU)
VALUES (4, 120, 29, 47, 9, 14, 4);
INSERT INTO Statystyki (ID_STATYSTYKI, Punkty, Asysty, Zbiórki, Bloki, Przechwyty, MECZ_ID_MECZU)
VALUES (5, 102, 25, 38, 3, 10, 5);

UPDATE Mecz SET STATYSTYKI_ID_STATYSTYKI=1 WHERE Mecz.ID_meczu=1;
UPDATE Mecz SET STATYSTYKI_ID_STATYSTYKI=2 WHERE Mecz.ID_meczu=2;
UPDATE Mecz SET STATYSTYKI_ID_STATYSTYKI=3 WHERE Mecz.ID_meczu=3;
UPDATE Mecz SET STATYSTYKI_ID_STATYSTYKI=4 WHERE Mecz.ID_meczu=4;
UPDATE Mecz SET STATYSTYKI_ID_STATYSTYKI=5 WHERE Mecz.ID_meczu=5;

INSERT INTO relation_7 (ZAWODNIK_ID_ZAWODNIKA, TRENING_ID_TRENINGU) VALUES (1, 1);
INSERT INTO relation_7 (ZAWODNIK_ID_ZAWODNIKA, TRENING_ID_TRENINGU) VALUES (2, 1);
INSERT INTO relation_7 (ZAWODNIK_ID_ZAWODNIKA, TRENING_ID_TRENINGU) VALUES (3, 1);
INSERT INTO relation_7 (ZAWODNIK_ID_ZAWODNIKA, TRENING_ID_TRENINGU) VALUES (1, 2);
INSERT INTO relation_7 (ZAWODNIK_ID_ZAWODNIKA, TRENING_ID_TRENINGU) VALUES (4, 2);
INSERT INTO relation_7 (ZAWODNIK_ID_ZAWODNIKA, TRENING_ID_TRENINGU) VALUES (1, 3);
INSERT INTO relation_7 (ZAWODNIK_ID_ZAWODNIKA, TRENING_ID_TRENINGU) VALUES (6, 3);
INSERT INTO relation_7 (ZAWODNIK_ID_ZAWODNIKA, TRENING_ID_TRENINGU) VALUES (7, 3);
INSERT INTO relation_7 (ZAWODNIK_ID_ZAWODNIKA, TRENING_ID_TRENINGU) VALUES (5, 4);
INSERT INTO relation_7 (ZAWODNIK_ID_ZAWODNIKA, TRENING_ID_TRENINGU) VALUES (5, 5);
INSERT INTO relation_7 (ZAWODNIK_ID_ZAWODNIKA, TRENING_ID_TRENINGU) VALUES (4, 5);

INSERT INTO relation_8 (TRENING_ID_TRENINGU, SZKOLENIOWIEC_ID_SZKOLENIOWCA) VALUES (1, 4);
INSERT INTO relation_8 (TRENING_ID_TRENINGU, SZKOLENIOWIEC_ID_SZKOLENIOWCA) VALUES (1, 5);
INSERT INTO relation_8 (TRENING_ID_TRENINGU, SZKOLENIOWIEC_ID_SZKOLENIOWCA) VALUES (2, 2);
INSERT INTO relation_8 (TRENING_ID_TRENINGU, SZKOLENIOWIEC_ID_SZKOLENIOWCA) VALUES (2, 6);
INSERT INTO relation_8 (TRENING_ID_TRENINGU, SZKOLENIOWIEC_ID_SZKOLENIOWCA) VALUES (2, 1);
INSERT INTO relation_8 (TRENING_ID_TRENINGU, SZKOLENIOWIEC_ID_SZKOLENIOWCA) VALUES (3, 2);
INSERT INTO relation_8 (TRENING_ID_TRENINGU, SZKOLENIOWIEC_ID_SZKOLENIOWCA) VALUES (3, 6);
INSERT INTO relation_8 (TRENING_ID_TRENINGU, SZKOLENIOWIEC_ID_SZKOLENIOWCA) VALUES (3, 1);
INSERT INTO relation_8 (TRENING_ID_TRENINGU, SZKOLENIOWIEC_ID_SZKOLENIOWCA) VALUES (4, 3);
INSERT INTO relation_8 (TRENING_ID_TRENINGU, SZKOLENIOWIEC_ID_SZKOLENIOWCA) VALUES (5, 3);
INSERT INTO relation_8 (TRENING_ID_TRENINGU, SZKOLENIOWIEC_ID_SZKOLENIOWCA) VALUES (5, 5);
INSERT INTO relation_8 (TRENING_ID_TRENINGU, SZKOLENIOWIEC_ID_SZKOLENIOWCA) VALUES (6, 2);
INSERT INTO relation_8 (TRENING_ID_TRENINGU, SZKOLENIOWIEC_ID_SZKOLENIOWCA) VALUES (6, 6);

INSERT INTO relation_14 (MECZ_ID_MECZU, ZAWODNIK_ID_ZAWODNIKA) VALUES (1, 1);
INSERT INTO relation_14 (MECZ_ID_MECZU, ZAWODNIK_ID_ZAWODNIKA) VALUES (1, 2);
INSERT INTO relation_14 (MECZ_ID_MECZU, ZAWODNIK_ID_ZAWODNIKA) VALUES (1, 3);
INSERT INTO relation_14 (MECZ_ID_MECZU, ZAWODNIK_ID_ZAWODNIKA) VALUES (1, 4);
INSERT INTO relation_14 (MECZ_ID_MECZU, ZAWODNIK_ID_ZAWODNIKA) VALUES (2, 3);
INSERT INTO relation_14 (MECZ_ID_MECZU, ZAWODNIK_ID_ZAWODNIKA) VALUES (2, 4);
INSERT INTO relation_14 (MECZ_ID_MECZU, ZAWODNIK_ID_ZAWODNIKA) VALUES (2, 5);
INSERT INTO relation_14 (MECZ_ID_MECZU, ZAWODNIK_ID_ZAWODNIKA) VALUES (2, 6);
INSERT INTO relation_14 (MECZ_ID_MECZU, ZAWODNIK_ID_ZAWODNIKA) VALUES (3, 1);
INSERT INTO relation_14 (MECZ_ID_MECZU, ZAWODNIK_ID_ZAWODNIKA) VALUES (3, 2);
INSERT INTO relation_14 (MECZ_ID_MECZU, ZAWODNIK_ID_ZAWODNIKA) VALUES (3, 6);
INSERT INTO relation_14 (MECZ_ID_MECZU, ZAWODNIK_ID_ZAWODNIKA) VALUES (3, 7);

-- -------------------------------------------------------------------------------
-- POLECENIA:   3 X SELECT  ( PRZYKŁADY Z JOIN NA MIN. 3 TABELACH)                                                   
-- -------------------------------------------------------------------------------

SELECT Zawodnik.imię, Zawodnik.nazwisko, Zawodnik.kontrakt, College.stan as College, Agent.imię as IMIĘ_AGENTA, Agent.nazwisko as NAZWISKO_AGENTA 
FROM Zawodnik INNER JOIN College ON Zawodnik.College_ID_College=College.ID_College INNER JOIN Agent ON Zawodnik.Agent_ID_Agenta=Agent.ID_agenta 
ORDER BY Zawodnik.Kontrakt asc;

SELECT Zawodnik.Imię, Zawodnik.nazwisko, Trening.typ, Trening.data, Hala_sportowa.lokalizacja FROM Zawodnik, Trening, Hala_sportowa, Relation_7
WHERE Zawodnik.ID_zawodnika=Relation_7.ZAWODNIK_ID_ZAWODNIKA AND trening.id_treningu=Relation_7.TRENING_ID_TRENINGU AND HALA_SPORTOWA.ID_HALI=Trening.HALA_SPORTOWA_ID_HALI
ORDER BY Trening.data asc;

SELECT round(avg(Statystyki.punkty),2),round(avg(Statystyki.asysty),2),round(avg(Statystyki.bloki),2),Mecz.Lokalizacja FROM Statystyki, Mecz 
WHERE statystyki.id_statystyki=mecz.statystyki_id_statystyki GROUP BY Mecz.Lokalizacja;

-- -------------------------------------------------------------------------------
-- POLECENIA:   3 X UPDATE  DO WSZYSTKICH TABEL                                                    
-- -------------------------------------------------------------------------------

UPDATE Zawodnik SET Zawodnik.Kontrakt=(Zawodnik.Kontrakt-2000000.00) WHERE Zawodnik.pozycja='rozgrywajacy' 
AND (Zawodnik.college_ID_college=2 OR Zawodnik.college_ID_college=5); 

UPDATE Szkoleniowiec SET Szkoleniowiec.Dzial_ID_działu=5 WHERE Szkoleniowiec.Dzial_ID_działu=3 AND Szkoleniowiec.wiek>50;

UPDATE Mecz SET Mecz.Lokalizacja='USA_Waszyngton_401_5th_Ave_North' WHERE Mecz.data>'2022-08-28' 
AND Mecz.Lokalizacja='USA_Waszyngton_334_1st_Avenue_North';

-- -------------------------------------------------------------------------------
-- POLECENIA:   3 X DELETE  DO WSZYSTKICH TABEL                                                    
-- -------------------------------------------------------------------------------

DELETE (SELECT * FROM Szkoleniowiec INNER JOIN Dzial ON Szkoleniowiec.dzial_id_działu=dzial.ID_działu WHERE Dzial.ID_DZIAŁU=3 AND Szkoleniowiec.wiek>70);

DELETE (SELECT * FROM his_testow_sprawn INNER JOIN Zawodnik ON his_testow_sprawn.zawodnik_id_zawodnika=zawodnik.id_zawodnika 
WHERE his_testow_sprawn.ocena='D+' OR his_testow_sprawn.ocena='D' OR his_testow_sprawn.ocena='D-' OR his_testow_sprawn.ocena='F' OR his_testow_sprawn.ocena='F+');

DELETE (SELECT * FROM Zawodnik INNER JOIN College ON Zawodnik.college_id_college=college.ID_college
INNER JOIN Agent ON Zawodnik.agent_id_agenta=agent.ID_agenta
WHERE College.stan='Alaska' AND Agent.nazwisko='Brown');

-- -------------------------------------------------------------------------------
-- USUWANIE STRUKTURY BAZY DANYCH                                            
-- -------------------------------------------------------------------------------


DROP TABLE College cascade constraints;
DROP TABLE Agent cascade constraints;
DROP TABLE Dzial cascade constraints;
DROP TABLE Szkoleniowiec cascade constraints;
DROP TABLE His_testow_sprawn cascade constraints;
DROP TABLE Zawodnik cascade constraints;
DROP TABLE Trening cascade constraints;
DROP TABLE Hala_sportowa cascade constraints;
DROP TABLE Mecz cascade constraints;
DROP TABLE Trener cascade constraints;
DROP TABLE Statystyki cascade constraints;
DROP TABLE RELATION_14 cascade constraints;
DROP TABLE RELATION_7 cascade constraints;
DROP TABLE RELATION_8 cascade constraints;


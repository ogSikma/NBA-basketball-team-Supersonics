-- *******************************************************************************
-- *                                        				 *                                  
-- *       PROJEKTOWANIE BAZ DANYCH - LABORATORIUM 		     * 	 GRUPA:6		               
-- *                                       					 *                                  
-- *******************************************************************************
-- * 																		     
-- *   Nazwisko i imiê:                                                          
-- * 																		     
-- *******************************************************************************
-- * 																		     
-- *   Nr indeksu:                                                              
-- * 																		     
-- *******************************************************************************
-- *******************************************************************************
-- * 																		     
-- *   Temat bazy:                Dru¿yna koszykarska NBA - Seattle Supersonics                                               
-- * 																		     
-- *******************************************************************************


-- ===============================================================================
--   Przygotuj polecenia tworzace poni¿sze indeksy, opisz cel ich u¿ycia,
--   a nastêpnie podaj przyk³ad polecenia SQL, które je wykorzysta                                          
-- ===============================================================================


-- -------------------------------------------------------------------------------
-- POLECENIE  A. (INDEKS Z£O¯ONY)
-- -------------------------------------------------------------------------------
-- indeks s³u¿y wyszukiwaniu z tabeli "zawodnik" zawodników posegregowanych wed³ug
najczêstszego szablonu okreœlaj¹cego graczy - ich pozycja na boisku, wzrost oraz waga.
S¹ to jedne z wa¿niejszych informacji o zawodniku dru¿yny koszykarskiej. Mo¿na
dziêki temu wybraæ np zawodników, którzy maj¹ w nastêpnym meczu zagraæ pod "small ball",
czyli taktyka pod szybk¹ grê z niskimi i l¿ejszymi zawodnikami.
-- -------------------------------------------------------------------------------

CREATE INDEX poz_wzr_wag_idx_zawodnik ON zawodnik(pozycja, wzrost, waga);

-- -------------------------------------------------------------------------------

explain plan for (SELECT * FROM zawodnik WHERE pozycja = 'rozgrywaj¹cy' AND wzrost < 178 AND waga < 75);
 

 -- -------------------------------------------------------------------------------
-- POLECENIE  B. (INDEKS FUNKCYJNY)
-- -------------------------------------------------------------------------------
-- indeks dzia³a na tabeli "zawodnik". s³u¿y on optymalizacji wyszukiwania zawodników,
do których wieku dodano wartoœæ 5, a ich kontrakt pomno¿ony zosta³ przez 5. Motyw jest 
prosty - w lidze NBA istnieje coœ takiego jak kontrakt maksymalny, zazwyczaj opiewaj¹cy 
na wysokie sumy, i co najwa¿niejsze trwa on 5 lat - nie dostaj¹ go zawodnicy starzy, 
których jakoœæ gry mocno spada, a to w³aœnie dzieje siê przy wieku mniej wiêcej 35 lat. 
Dziêki takiemu selectowi mo¿na ³atwo skreœliæ graczy wystaj¹cych poza te ramy.
Przyk³adowy select ma nam pokazaæ zawodników, którzy po dodaniu do ich wieku 5 byliby
powy¿ej 35 lat, a ich kontrakt przed³u¿ony o nastêpne 5 lat na podstawie ich
aktualnej wyp³aty by³by wiêkszy ni¿ 200 milionów.
-- -------------------------------------------------------------------------------

CREATE INDEX wiek_kontrakt_idxfun_zawodnik ON zawodnik(wiek+5, kontrakt*5);

-- -------------------------------------------------------------------------------

explain plan for (SELECT * FROM zawodnik WHERE (wiek+5)>35 and (kontrakt*5)>200000000);


 -- -------------------------------------------------------------------------------
-- POLECENIE  C. (INDEKS BITMAPOWY)
-- -------------------------------------------------------------------------------
-- indeks s³u¿y wyszukiwaniu w tabeli "zawodnik" liczby zawodników o konkretnej 
pozycji na boisku - w przyk³adzie jest "center"; to daje mo¿liwoœæ np szybkiej 
analizy jakiego typu graczy brakuje w dru¿ynie, a których na danej pozycji jest du¿o.
-- -------------------------------------------------------------------------------

CREATE BITMAP INDEX zawodnik_pozycja_bmp_idx ON zawodnik(pozycja);

CREATE BITMAP INDEX szkoleniowiec_specjalizacja_bmp_idx
ON szkoleniowiec(specjalizacja)
FROM szkoleniowiec s, dzial d
WHERE s.dzial_id_dzia³u = d.id_dzia³u;

-- -------------------------------------------------------------------------------

explain plan for (SELECT COUNT(*) FROM zawodnik WHERE pozycja = 'center');
 
explain plan for (SELECT szkoleniowiec.wiek, szkoleniowiec.nazwisko, dzial.specjalizacja FROM szkoleniowiec, dzial WHERE szkoleniowiec.dzial_id_dzia³u = dzial.id_dzia³u);

explain plan for (kwerenda select) 
select * from table(dbms_xplan.display)
 
 




CREATE BITMAP INDEX szkoleniowiec_specjalizacja_bmp_idx
ON szkoleniowiec(specjalizacja)
FROM szkoleniowiec s, dzial d
WHERE s.dzial_id_dzia³u = d.id_dzia³u;

CREATE BITMAP INDEX trening_hala_bmp_idx
ON trening(lokalizacja)
FROM trening t, hala_sportowa h
WHERE t.hala_sportowa_id_hali = h.id_hali;

explain plan for (SELECT count(*) FROM trening INNER JOIN hala_sportowa ON trening.hala_sportowa_id_hali = hala_sportowa.id_hali WHERE lokalizacja = 'USA_Waszyngton_334_1st_Avenue_North' and typ = 'rzutowy');
select * from table(dbms_xplan.display);

CREATE BITMAP INDEX trening_idhali_bmp_idx ON trening(hala_sportowa_id_hali);

explain plan for (SELECT * FROM trening WHERE hala_sportowa_id_hali = 4 );
select * from table(dbms_xplan.display);


CREATE BITMAP INDEX histestsprawn_bitmap_idx
ON his_testow_sprawn(typ);

explain plan for (SELECT count(*) FROM his_testow_sprawn WHERE typ = 'na refleks' and zawodnik_id_zawodnika < 20);

select * from table(dbms_xplan.display);

explain plan for (SELECT * FROM szkoleniowiec INNER JOIN dzial ON szkoleniowiec.dzial_id_dzia³u = dzial.id_dzia³u WHERE specjalizacja = 'kondycja');

select * from table(dbms_xplan.display);
-- =====================================================================
-- Baza aplicatiei eLibrary, scriptul 3 din 3: vederile, functiile,
-- procedurile, triggerele si pachetul folosite de aplicatie.
-- Codul este cel din proiectul eLibrary DB (lucrarile 10-13, cu solutiile lor):
-- https://github.com/ieeia-cursuri/eLibrary-DataBase-proiect
-- Scriptul poate fi rulat din nou (CREATE OR REPLACE; tabela jurnalului
-- se creeaza doar daca lipseste).
-- =====================================================================

-- ---------------------------------------------------------------------
-- 1. Vederi (Lucrarea 10, Lucrarea 13)
-- ---------------------------------------------------------------------

-- catalogul: o linie pe carte, cu autorii, numarul de exemplare si cate sunt disponibile
CREATE OR REPLACE VIEW v_catalog AS
SELECT c.pk_carte,
       c.titlu,
       (SELECT LISTAGG(a.prenume || ' ' || a.nume, ', ') WITHIN GROUP (ORDER BY ca.ordine)
        FROM   carti_autori ca JOIN autori a ON a.pk_autor = ca.pk_autor
        WHERE  ca.pk_carte = c.pk_carte)                                  AS autori,
       e.denumire                                                         AS editura,
       d.denumire                                                         AS domeniu,
       c.an_aparitie,
       c.limba,
       (SELECT COUNT(*) FROM exemplare x
        WHERE  x.pk_carte = c.pk_carte AND x.stare NOT IN ('PIERDUT', 'CASAT')) AS exemplare,
       (SELECT COUNT(*) FROM exemplare x
        WHERE  x.pk_carte = c.pk_carte AND x.stare NOT IN ('PIERDUT', 'CASAT')
        AND    NOT EXISTS (SELECT 1 FROM imprumuturi i
                           WHERE i.pk_exemplar = x.pk_exemplar AND i.data_returnare IS NULL)) AS disponibile
FROM   carti c
LEFT JOIN edituri e ON e.pk_editura = c.pk_editura
JOIN   domenii d    ON d.pk_domeniu = c.pk_domeniu;

-- imprumuturile in curs, cu intarzierea in zile (solutia 10.1)
-- 10.1
CREATE OR REPLACE VIEW v_imprumuturi_curente AS
SELECT i.pk_imprumut,
       ci.nume || ' ' || ci.prenume                    AS cititor,
       c.titlu,
       e.cod_inventar,
       i.data_imprumut,
       i.data_scadenta,
       GREATEST(TRUNC(SYSDATE) - i.data_scadenta, 0)   AS zile_intarziere
FROM   imprumuturi i
JOIN   cititori ci ON ci.pk_cititor = i.pk_cititor
JOIN   exemplare e ON e.pk_exemplar = i.pk_exemplar
JOIN   carti c     ON c.pk_carte = e.pk_carte
WHERE  i.data_returnare IS NULL;

-- situatia fiecarui cititor: in curs, restante, penalitati, daca poate imprumuta (solutia 10.7)
CREATE OR REPLACE VIEW v_situatie_cititori AS
SELECT ci.pk_cititor, ci.nume, ci.prenume, cat.denumire AS categorie,
       NVL(i.in_curs, 0)  AS in_curs,
       NVL(i.restante, 0) AS restante,
       NVL(p.de_plata, 0) AS penalitati_neplatite,
       CASE
         WHEN ci.activ = 'D'
          AND NVL(i.in_curs, 0) < cat.nr_max_imprumuturi
          AND NVL(p.de_plata, 0) = 0
         THEN 'DA' ELSE 'NU'
       END AS poate_imprumuta
FROM   cititori ci
JOIN   categorii_cititori cat ON cat.pk_categorie = ci.pk_categorie
LEFT JOIN (SELECT pk_cititor,
                  COUNT(*) AS in_curs,
                  SUM(CASE WHEN data_scadenta < TRUNC(SYSDATE) THEN 1 ELSE 0 END) AS restante
           FROM   imprumuturi
           WHERE  data_returnare IS NULL
           GROUP  BY pk_cititor) i ON i.pk_cititor = ci.pk_cititor
LEFT JOIN (SELECT im.pk_cititor, SUM(pe.suma) AS de_plata
           FROM   penalitati pe
           JOIN   imprumuturi im ON im.pk_imprumut = pe.pk_imprumut
           WHERE  pe.data_plata IS NULL
           GROUP  BY im.pk_cititor) p ON p.pk_cititor = ci.pk_cititor;

-- raportul lunar: imprumuturi, intarzieri, penalitati emise si incasate (solutia 13.15)
CREATE OR REPLACE VIEW v_raport_lunar AS
WITH luni AS (
  SELECT TRUNC(data_imprumut, 'MM') AS luna FROM imprumuturi
  UNION
  SELECT TRUNC(data_emitere, 'MM') FROM penalitati
  UNION
  SELECT TRUNC(data_plata, 'MM') FROM penalitati WHERE data_plata IS NOT NULL
),
impr AS (
  SELECT TRUNC(data_imprumut, 'MM') AS luna,
         COUNT(*)                   AS nr_imprumuturi,
         COUNT(DISTINCT pk_cititor) AS nr_cititori
  FROM   imprumuturi
  GROUP  BY TRUNC(data_imprumut, 'MM')
),
intarzieri AS (
  SELECT TRUNC(data_returnare, 'MM') AS luna, COUNT(*) AS nr_intarziate
  FROM   imprumuturi
  WHERE  data_returnare > data_scadenta
  GROUP  BY TRUNC(data_returnare, 'MM')
),
emise AS (
  SELECT TRUNC(data_emitere, 'MM') AS luna, SUM(suma) AS suma_emisa
  FROM   penalitati GROUP BY TRUNC(data_emitere, 'MM')
),
incasate AS (
  SELECT TRUNC(data_plata, 'MM') AS luna, SUM(suma) AS suma_incasata
  FROM   penalitati WHERE data_plata IS NOT NULL GROUP BY TRUNC(data_plata, 'MM')
)
SELECT TO_CHAR(l.luna, 'YYYY-MM')   AS luna,
       NVL(i.nr_imprumuturi, 0)     AS nr_imprumuturi,
       NVL(i.nr_cititori, 0)        AS nr_cititori,
       NVL(t.nr_intarziate, 0)      AS returnari_intarziate,
       NVL(e.suma_emisa, 0)         AS penalitati_emise,
       NVL(c.suma_incasata, 0)      AS penalitati_incasate
FROM   luni l
LEFT JOIN impr i       ON i.luna = l.luna
LEFT JOIN intarzieri t ON t.luna = l.luna
LEFT JOIN emise e      ON e.luna = l.luna
LEFT JOIN incasate c   ON c.luna = l.luna;

-- ---------------------------------------------------------------------
-- 2. Functia si procedura din Lucrarea 11
-- ---------------------------------------------------------------------

CREATE OR REPLACE FUNCTION calificativ_cititor (p_pk_cititor IN cititori.pk_cititor%TYPE)
RETURN VARCHAR2
IS
  v_total     NUMBER;
  v_intarziat NUMBER;
  v_procent   NUMBER;
BEGIN
  SELECT COUNT(*),
         SUM(CASE WHEN data_returnare > data_scadenta THEN 1 ELSE 0 END)
  INTO   v_total, v_intarziat
  FROM   imprumuturi
  WHERE  pk_cititor = p_pk_cititor
  AND    data_returnare IS NOT NULL;

  IF v_total = 0 THEN
    RETURN 'FĂRĂ ISTORIC';
  END IF;

  v_procent := 100 * v_intarziat / v_total;
  RETURN CASE
           WHEN v_procent = 0  THEN 'FOARTE BUN'
           WHEN v_procent < 20 THEN 'BUN'
           WHEN v_procent < 50 THEN 'SATISFĂCĂTOR'
           ELSE 'NESATISFĂCĂTOR'
         END;
END calificativ_cititor;
/

CREATE OR REPLACE PROCEDURE prelungeste_imprumut (
  p_cod_inventar IN exemplare.cod_inventar%TYPE,
  p_zile         IN NUMBER DEFAULT 7
)
IS
  v_pk_imprumut imprumuturi.pk_imprumut%TYPE;
  v_scadenta    imprumuturi.data_scadenta%TYPE;
  v_pk_carte    carti.pk_carte%TYPE;
  v_rezervari   NUMBER;
BEGIN
  IF p_zile NOT BETWEEN 1 AND 30 THEN
    RAISE_APPLICATION_ERROR(-20001, 'Prelungirea trebuie să fie între 1 și 30 de zile.');
  END IF;

  SELECT i.pk_imprumut, i.data_scadenta, e.pk_carte
  INTO   v_pk_imprumut, v_scadenta, v_pk_carte
  FROM   imprumuturi i
  JOIN   exemplare e ON e.pk_exemplar = i.pk_exemplar
  WHERE  e.cod_inventar = p_cod_inventar
  AND    i.data_returnare IS NULL;

  IF v_scadenta < TRUNC(SYSDATE) THEN
    RAISE_APPLICATION_ERROR(-20002, 'Împrumutul este restant și nu mai poate fi prelungit.');
  END IF;

  SELECT COUNT(*) INTO v_rezervari
  FROM   rezervari
  WHERE  pk_carte = v_pk_carte AND stare = 'ACTIVA';

  IF v_rezervari > 0 THEN
    RAISE_APPLICATION_ERROR(-20003, 'Cartea este rezervată de alți cititori.');
  END IF;

  UPDATE imprumuturi
  SET    data_scadenta = data_scadenta + p_zile
  WHERE  pk_imprumut = v_pk_imprumut;
EXCEPTION
  WHEN NO_DATA_FOUND THEN
    RAISE_APPLICATION_ERROR(-20004, 'Exemplarul ' || p_cod_inventar || ' nu este împrumutat.');
END prelungeste_imprumut;
/

-- ---------------------------------------------------------------------
-- 3. Triggerele si jurnalul starilor (Lucrarea 12)
-- ---------------------------------------------------------------------

-- valori implicite pentru data imprumutului si scadenta; refuza exemplarele
-- indisponibile si cititorii inactivi
CREATE OR REPLACE TRIGGER trg_imprumuturi_bi
BEFORE INSERT ON imprumuturi
FOR EACH ROW
DECLARE
  v_stare  exemplare.stare%TYPE;
  v_activ  cititori.activ%TYPE;
  v_zile   categorii_cititori.zile_imprumut%TYPE;
BEGIN
  SELECT stare INTO v_stare FROM exemplare WHERE pk_exemplar = :NEW.pk_exemplar;
  IF v_stare IN ('PIERDUT', 'CASAT', 'DETERIORAT') THEN
    RAISE_APPLICATION_ERROR(-20101, 'Exemplarul nu poate fi împrumutat (stare: ' || v_stare || ').');
  END IF;

  SELECT c.activ, cat.zile_imprumut
  INTO   v_activ, v_zile
  FROM   cititori c
  JOIN   categorii_cititori cat ON cat.pk_categorie = c.pk_categorie
  WHERE  c.pk_cititor = :NEW.pk_cititor;
  IF v_activ = 'N' THEN
    RAISE_APPLICATION_ERROR(-20102, 'Cititorul este inactiv.');
  END IF;

  :NEW.data_imprumut := NVL(:NEW.data_imprumut, TRUNC(SYSDATE));
  :NEW.data_scadenta := NVL(:NEW.data_scadenta, :NEW.data_imprumut + v_zile);
END;
/


-- jurnalul schimbarilor de stare ale exemplarelor (se creeaza doar daca lipseste)
DECLARE
  v_nr NUMBER;
BEGIN
  SELECT COUNT(*) INTO v_nr FROM user_tables WHERE table_name = 'ISTORIC_STARE_EXEMPLARE';
  IF v_nr = 0 THEN
    EXECUTE IMMEDIATE q'[
      CREATE TABLE istoric_stare_exemplare (
        pk_istoric  NUMBER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
        pk_exemplar NUMBER       NOT NULL,
        stare_veche VARCHAR2(12),
        stare_noua  VARCHAR2(12),
        utilizator  VARCHAR2(128) DEFAULT USER NOT NULL,
        moment      TIMESTAMP     DEFAULT SYSTIMESTAMP NOT NULL
      )]';
  END IF;
END;
/

CREATE OR REPLACE TRIGGER trg_exemplare_stare_au
AFTER UPDATE OF stare ON exemplare
FOR EACH ROW
WHEN (NEW.stare <> OLD.stare)
BEGIN
  INSERT INTO istoric_stare_exemplare (pk_exemplar, stare_veche, stare_noua)
  VALUES (:NEW.pk_exemplar, :OLD.stare, :NEW.stare);
END;
/


-- ---------------------------------------------------------------------
-- 4. Pachetul bibliotecii (Lucrarea 12: specificatia 12.2.3, corpul 12.10-12.12)
--    Aplicatia face imprumuturile, returnarile, prelungirile si rezervarile
--    numai prin acest pachet.
-- ---------------------------------------------------------------------

CREATE OR REPLACE PACKAGE pkg_biblioteca AS
  -- interogări
  FUNCTION nr_disponibile (p_pk_carte IN NUMBER) RETURN NUMBER;
  FUNCTION calificativ    (p_pk_cititor IN NUMBER) RETURN VARCHAR2;
  FUNCTION poate_imprumuta(p_pk_cititor IN NUMBER) RETURN VARCHAR2;   -- 'DA' sau motivul refuzului

  -- operații
  PROCEDURE imprumuta  (p_cod_inventar IN VARCHAR2, p_email IN VARCHAR2, p_pk_bibliotecar IN NUMBER);
  PROCEDURE returneaza (p_cod_inventar IN VARCHAR2);
  PROCEDURE prelungeste(p_cod_inventar IN VARCHAR2, p_zile IN NUMBER DEFAULT 7);
  PROCEDURE rezerva    (p_pk_carte IN NUMBER, p_email IN VARCHAR2);
END pkg_biblioteca;
/

CREATE OR REPLACE PACKAGE BODY pkg_biblioteca AS

  -- funcție privată: identificatorul cititorului după e-mail
  FUNCTION pk_cititor_dupa_email (p_email IN VARCHAR2) RETURN NUMBER IS
    v_pk NUMBER;
  BEGIN
    SELECT pk_cititor INTO v_pk FROM cititori WHERE email = p_email;
    RETURN v_pk;
  EXCEPTION
    WHEN NO_DATA_FOUND THEN
      RAISE_APPLICATION_ERROR(-20201, 'Nu există cititorul cu adresa ' || p_email || '.');
  END;

  FUNCTION nr_disponibile (p_pk_carte IN NUMBER) RETURN NUMBER IS
    v_nr NUMBER;
  BEGIN
    SELECT COUNT(*) INTO v_nr
    FROM   exemplare e
    WHERE  e.pk_carte = p_pk_carte
    AND    e.stare NOT IN ('PIERDUT', 'CASAT', 'DETERIORAT')
    AND    NOT EXISTS (SELECT 1 FROM imprumuturi i
                       WHERE i.pk_exemplar = e.pk_exemplar AND i.data_returnare IS NULL);
    RETURN v_nr;
  END;

  FUNCTION calificativ (p_pk_cititor IN NUMBER) RETURN VARCHAR2 IS
  BEGIN
    RETURN calificativ_cititor(p_pk_cititor);
  END;

  FUNCTION poate_imprumuta (p_pk_cititor IN NUMBER) RETURN VARCHAR2 IS
    v_activ cititori.activ%TYPE;
    v_max   NUMBER;
    v_nr    NUMBER;
  BEGIN
    SELECT ci.activ, cat.nr_max_imprumuturi
    INTO   v_activ, v_max
    FROM   cititori ci JOIN categorii_cititori cat ON cat.pk_categorie = ci.pk_categorie
    WHERE  ci.pk_cititor = p_pk_cititor;

    IF v_activ = 'N' THEN
      RETURN 'cititor inactiv';
    END IF;

    SELECT COUNT(*) INTO v_nr
    FROM   imprumuturi WHERE pk_cititor = p_pk_cititor AND data_returnare IS NULL;
    IF v_nr >= v_max THEN
      RETURN 'numărul maxim de împrumuturi (' || v_max || ') este atins';
    END IF;

    SELECT COUNT(*) INTO v_nr
    FROM   penalitati p JOIN imprumuturi i ON i.pk_imprumut = p.pk_imprumut
    WHERE  i.pk_cititor = p_pk_cititor AND p.data_plata IS NULL;
    IF v_nr > 0 THEN
      RETURN 'are penalități neplătite';
    END IF;

    RETURN 'DA';
  EXCEPTION
    WHEN NO_DATA_FOUND THEN
      RETURN 'cititor inexistent';
  END;

  PROCEDURE imprumuta (p_cod_inventar IN VARCHAR2, p_email IN VARCHAR2, p_pk_bibliotecar IN NUMBER) IS
    v_pk_exemplar NUMBER;
    v_stare       exemplare.stare%TYPE;
    v_pk_cititor  NUMBER := pk_cititor_dupa_email(p_email);
    v_motiv       VARCHAR2(200);
    v_zile        NUMBER;
    v_nr          NUMBER;
  BEGIN
    BEGIN
      SELECT pk_exemplar, stare INTO v_pk_exemplar, v_stare
      FROM   exemplare WHERE cod_inventar = p_cod_inventar
      FOR UPDATE;                                   -- blochează exemplarul până la COMMIT
    EXCEPTION
      WHEN NO_DATA_FOUND THEN
        RAISE_APPLICATION_ERROR(-20202, 'Exemplarul ' || p_cod_inventar || ' nu există.');
    END;

    IF v_stare IN ('PIERDUT', 'CASAT', 'DETERIORAT') THEN
      RAISE_APPLICATION_ERROR(-20203, 'Exemplarul nu poate fi împrumutat (stare: ' || v_stare || ').');
    END IF;

    SELECT COUNT(*) INTO v_nr
    FROM   imprumuturi WHERE pk_exemplar = v_pk_exemplar AND data_returnare IS NULL;
    IF v_nr > 0 THEN
      RAISE_APPLICATION_ERROR(-20204, 'Exemplarul este deja împrumutat.');
    END IF;

    v_motiv := poate_imprumuta(v_pk_cititor);
    IF v_motiv <> 'DA' THEN
      RAISE_APPLICATION_ERROR(-20205, 'Împrumut refuzat: ' || v_motiv || '.');
    END IF;

    SELECT cat.zile_imprumut INTO v_zile
    FROM   cititori ci JOIN categorii_cititori cat ON cat.pk_categorie = ci.pk_categorie
    WHERE  ci.pk_cititor = v_pk_cititor;

    INSERT INTO imprumuturi (pk_exemplar, pk_cititor, pk_bibliotecar, data_imprumut, data_scadenta)
    VALUES (v_pk_exemplar, v_pk_cititor, p_pk_bibliotecar, TRUNC(SYSDATE), TRUNC(SYSDATE) + v_zile);

    -- onorarea rezervării (dacă nu există deja triggerul de la 12.5)
    UPDATE rezervari
    SET    stare = 'ONORATA'
    WHERE  stare = 'ACTIVA'
    AND    pk_cititor = v_pk_cititor
    AND    pk_carte = (SELECT pk_carte FROM exemplare WHERE pk_exemplar = v_pk_exemplar);
  END;

  PROCEDURE returneaza (p_cod_inventar IN VARCHAR2) IS
    v_pk_imprumut NUMBER;
    v_scadenta    DATE;
    v_pe_zi       NUMBER;
  BEGIN
    SELECT i.pk_imprumut, i.data_scadenta, cat.penalitate_zi
    INTO   v_pk_imprumut, v_scadenta, v_pe_zi
    FROM   imprumuturi i
    JOIN   exemplare e            ON e.pk_exemplar = i.pk_exemplar
    JOIN   cititori ci            ON ci.pk_cititor = i.pk_cititor
    JOIN   categorii_cititori cat ON cat.pk_categorie = ci.pk_categorie
    WHERE  e.cod_inventar = p_cod_inventar AND i.data_returnare IS NULL;

    UPDATE imprumuturi SET data_returnare = TRUNC(SYSDATE) WHERE pk_imprumut = v_pk_imprumut;

    IF TRUNC(SYSDATE) > v_scadenta THEN
      INSERT INTO penalitati (pk_imprumut, suma, data_emitere)
      VALUES (v_pk_imprumut, (TRUNC(SYSDATE) - v_scadenta) * v_pe_zi, TRUNC(SYSDATE));
    END IF;
  EXCEPTION
    WHEN NO_DATA_FOUND THEN
      RAISE_APPLICATION_ERROR(-20206, 'Exemplarul ' || p_cod_inventar || ' nu este împrumutat.');
  END;

  PROCEDURE prelungeste (p_cod_inventar IN VARCHAR2, p_zile IN NUMBER DEFAULT 7) IS
  BEGIN
    prelungeste_imprumut(p_cod_inventar, p_zile);
  END;

  PROCEDURE rezerva (p_pk_carte IN NUMBER, p_email IN VARCHAR2) IS
    v_pk_cititor NUMBER := pk_cititor_dupa_email(p_email);
    v_nr         NUMBER;
  BEGIN
    IF nr_disponibile(p_pk_carte) > 0 THEN
      RAISE_APPLICATION_ERROR(-20207, 'Cartea are exemplare disponibile; nu este necesară rezervarea.');
    END IF;

    SELECT COUNT(*) INTO v_nr
    FROM   rezervari
    WHERE  pk_carte = p_pk_carte AND pk_cititor = v_pk_cititor AND stare = 'ACTIVA';
    IF v_nr > 0 THEN
      RAISE_APPLICATION_ERROR(-20208, 'Cititorul are deja o rezervare activă pentru această carte.');
    END IF;

    INSERT INTO rezervari (pk_carte, pk_cititor, data_rezervare, stare)
    VALUES (p_pk_carte, v_pk_cititor, TRUNC(SYSDATE), 'ACTIVA');
  END;

END pkg_biblioteca;
/

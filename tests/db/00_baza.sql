-- =====================================================================
-- Testul bazei aplicatiei (Anexa A): tabelele au datele de lucru,
-- obiectele din sql/03_obiecte.sql exista si sunt valide, iar pachetul
-- pkg_biblioteca raspunde ca in proiectul eLibrary DB.
-- =====================================================================
DECLARE
  v_nr  NUMBER;
  v_txt VARCHAR2(4000);
  PROCEDURE verifica(p_conditie BOOLEAN, p_mesaj VARCHAR2) IS
  BEGIN
    IF p_conditie IS NULL OR NOT p_conditie THEN
      RAISE_APPLICATION_ERROR(-20001, 'ESEC: ' || p_mesaj);
    END IF;
  END;
BEGIN
  SELECT (SELECT COUNT(*) FROM domenii) || '/' || (SELECT COUNT(*) FROM edituri) || '/' ||
         (SELECT COUNT(*) FROM autori) || '/' || (SELECT COUNT(*) FROM carti) || '/' ||
         (SELECT COUNT(*) FROM carti_autori) || '/' || (SELECT COUNT(*) FROM exemplare) || '/' ||
         (SELECT COUNT(*) FROM categorii_cititori) || '/' || (SELECT COUNT(*) FROM cititori) || '/' ||
         (SELECT COUNT(*) FROM bibliotecari) || '/' || (SELECT COUNT(*) FROM imprumuturi) || '/' ||
         (SELECT COUNT(*) FROM rezervari) || '/' || (SELECT COUNT(*) FROM penalitati)
  INTO   v_txt FROM dual;
  verifica(v_txt = '13/11/32/29/37/56/4/18/4/188/9/34', 'numarul de linii din cele 12 tabele: ' || v_txt);

  SELECT COUNT(*) INTO v_nr FROM imprumuturi WHERE data_returnare IS NULL;
  verifica(v_nr = 13, '13 imprumuturi in curs (sunt ' || v_nr || ')');

  -- obiectele folosite de aplicatie
  SELECT COUNT(*) INTO v_nr FROM user_objects
  WHERE  object_name IN ('V_CATALOG', 'V_IMPRUMUTURI_CURENTE', 'V_SITUATIE_CITITORI', 'V_RAPORT_LUNAR',
                         'CALIFICATIV_CITITOR', 'PRELUNGESTE_IMPRUMUT', 'TRG_IMPRUMUTURI_BI',
                         'TRG_EXEMPLARE_STARE_AU', 'ISTORIC_STARE_EXEMPLARE', 'PKG_BIBLIOTECA')
  AND    object_type <> 'PACKAGE BODY';
  verifica(v_nr = 10, 'cele 10 obiecte din 03_obiecte.sql exista (sunt ' || v_nr || ')');

  SELECT COUNT(*) INTO v_nr FROM user_objects WHERE object_name = 'PKG_BIBLIOTECA' AND object_type = 'PACKAGE BODY';
  verifica(v_nr = 1, 'pachetul pkg_biblioteca are corp');

  SELECT COUNT(*) INTO v_nr FROM user_objects WHERE status <> 'VALID';
  verifica(v_nr = 0, 'toate obiectele sunt valide (' || v_nr || ' invalide)');

  -- vederile si pachetul raspund
  SELECT COUNT(*) INTO v_nr FROM v_catalog;
  verifica(v_nr = 29, 'v_catalog are 29 de carti');
  SELECT COUNT(*) INTO v_nr FROM v_imprumuturi_curente WHERE zile_intarziere > 0;
  verifica(v_nr = 6, 'v_imprumuturi_curente: 6 imprumuturi restante');
  SELECT SUM(nr_imprumuturi) INTO v_nr FROM v_raport_lunar;
  verifica(v_nr = 188, 'v_raport_lunar: 188 de imprumuturi in total');
  SELECT pkg_biblioteca.nr_disponibile(pk_carte) INTO v_nr FROM carti WHERE titlu = 'Ion';
  verifica(v_nr >= 0, 'pkg_biblioteca.nr_disponibile raspunde');
  SELECT pkg_biblioteca.calificativ(pk_cititor) INTO v_txt FROM cititori WHERE email = 'paul.zaharia@exemplu.ro';
  verifica(v_txt = 'FĂRĂ ISTORIC', 'calificativul lui Paul Zaharia: ' || v_txt);
END;
/

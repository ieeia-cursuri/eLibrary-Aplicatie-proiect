#!/bin/bash
# Prima pornire a containerului elib-app-db: contul echipei si baza aplicatiei.
set -e
export NLS_LANG=.AL32UTF8   # diacriticele din scripturi ajung corect in baza

# 1. contul echipei, in baza conectabila XEPDB1 (ca administrator)
sqlplus -s / as sysdba <<SQL
WHENEVER SQLERROR EXIT FAILURE
ALTER SESSION SET CONTAINER = XEPDB1;
@/docker/cont-echipa.sql
SQL

# 2. scripturile din sql/, in ordinea numelor (01_schema, 02_date, 03_obiecte...),
#    in contul echipei. SQL*Plus nu recunoaste ";" urmat de un comentariu
#    ("...); -- 1") ca sfarsit de comanda, deci comentariile de la sfarsitul
#    liniilor se elimina inainte de rulare.
for f in /sql/[0-9][0-9]_*.sql; do
  echo "Rulez $f"
  { echo "WHENEVER SQLERROR EXIT FAILURE"; echo "SET FEEDBACK OFF"; echo "SET DEFINE OFF";
    sed -E "s/;[[:space:]]*--[^']*$/;/" "$f"; echo; echo "EXIT"; } \
    | sqlplus -s bib_6403_1/Bib6403_1@//localhost/XEPDB1
done

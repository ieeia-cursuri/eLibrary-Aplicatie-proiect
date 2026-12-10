#!/bin/bash
# Creeaza contul echipei in baza XEPDB1 a containerului de test
# (acelasi script ca pentru baza de lucru: docker/cont-echipa.sql).
set -e
sqlplus -s / as sysdba <<'SQL'
WHENEVER SQLERROR EXIT FAILURE
ALTER SESSION SET CONTAINER = XEPDB1;
@/proiect/docker/cont-echipa.sql
SQL

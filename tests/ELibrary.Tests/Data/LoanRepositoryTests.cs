using ELibrary.Core.Models;
using ELibrary.Data;
using Oracle.ManagedDataAccess.Client;

namespace ELibrary.Tests.Data;

/// <summary>
/// Testele Lucrarii 7: imprumuturile prin pachetul pkg_biblioteca.
/// Testele care imprumuta sau returneaza refac la final datele initiale.
/// </summary>
[Collection("Baza")]
public class LoanRepositoryTests
{
    private readonly LoanRepository _loans = new(TestDatabase.Factory);

    private const string Zaharia = "paul.zaharia@exemplu.ro";   // fara imprumuturi, poate imprumuta
    private const int Librarian = 1;                            // Avram Laura

    [DbFact]
    public void GetCurrentLoans_OverdueFirst()
    {
        var loans = _loans.GetCurrentLoans();

        Assert.Equal(13, loans.Count);
        Assert.Equal(6, loans.Count(l => l.IsOverdue));
        Assert.Equal("Rusu Alexandru", loans[0].Reader);     // cea mai mare intarziere
        Assert.Equal("Dune", loans[0].Title);
        Assert.True(loans.Zip(loans.Skip(1)).All(p => p.First.DaysOverdue >= p.Second.DaysOverdue));
    }

    [DbTheory]
    [InlineData("rebreanu", 0)]          // autorul nu este in vedere: cautam dupa cititor, titlu, cod
    [InlineData("padurea", 1)]           // titlul, fara diacritice
    [InlineData("ionescu", 1)]           // cititorul
    [InlineData("bib-0030", 1)]          // codul de inventar
    public void GetCurrentLoans_Filter(string text, int expected)
    {
        Assert.Equal(expected, _loans.GetCurrentLoans(text).Count);
    }

    [DbTheory]
    [InlineData(15, "DA")]                           // Zaharia Paul
    [InlineData(16, "cititor inactiv")]              // Nistor Diana
    [InlineData(3, "are penalități neplătite")]      // Rusu Alexandru
    public void CanBorrow_CallsThePackageFunction(int readerId, string expected)
    {
        Assert.Equal(expected, _loans.CanBorrow(readerId));
    }

    [DbFact]
    public void Lend_Extend_Return_RoundTrip()
    {
        try
        {
            // imprumut: Student, deci 14 zile
            _loans.Lend("bib-0007", Zaharia, Librarian);
            CurrentLoan loan = Assert.Single(_loans.GetCurrentLoans("BIB-0007"));
            Assert.Equal("Zaharia Paul", loan.Reader);
            Assert.Equal(DateTime.Today, loan.LoanDate);
            Assert.Equal(DateTime.Today.AddDays(14), loan.DueDate);

            // prelungire cu 7 zile
            Assert.Equal(DateTime.Today.AddDays(21), _loans.Extend("BIB-0007", 7));

            // returnare la timp: fara penalitate
            ReturnResult result = _loans.Return("BIB-0007");
            Assert.Equal(0, result.DaysLate);
            Assert.Null(result.Penalty);
            Assert.Empty(_loans.GetCurrentLoans("BIB-0007"));
        }
        finally
        {
            // stergem imprumutul de test, ca Zaharia sa ramana fara istoric
            TestDatabase.Execute("""
                DELETE FROM imprumuturi
                WHERE  pk_cititor = 15
                AND    pk_exemplar = (SELECT pk_exemplar FROM exemplare WHERE cod_inventar = 'BIB-0007')
                """);
        }
    }

    [DbFact]
    public void Return_Late_RecordsThePenalty()
    {
        // Dune (BIB-0030), imprumutata de Rusu Alexandru, este cea mai restanta carte
        CurrentLoan loan = Assert.Single(_loans.GetCurrentLoans("BIB-0030"));
        try
        {
            ReturnResult result = _loans.Return("BIB-0030");

            Assert.Equal(loan.DaysOverdue, result.DaysLate);
            Assert.Equal(loan.DaysOverdue * 0.50m, result.Penalty);   // Student: 0,50 lei pe zi
        }
        finally
        {
            // refacem imprumutul: fara penalitatea noua si fara data returnarii
            TestDatabase.Execute("DELETE FROM penalitati WHERE pk_imprumut = :id AND data_plata IS NULL AND data_emitere = TRUNC(SYSDATE)",
                ("id", loan.LoanId));
            TestDatabase.Execute("UPDATE imprumuturi SET data_returnare = NULL WHERE pk_imprumut = :id", ("id", loan.LoanId));
        }
        Assert.Single(_loans.GetCurrentLoans("BIB-0030"));
    }

    // erorile pachetului: codul ORA-20xxx si mesajul scris in PL/SQL
    [DbTheory]
    [InlineData("BIB-0001", Zaharia, 20204, "Exemplarul este deja împrumutat.")]
    [InlineData("BIB-0003", Zaharia, 20203, "Exemplarul nu poate fi împrumutat (stare: CASAT).")]
    [InlineData("BIB-9999", Zaharia, 20202, "Exemplarul BIB-9999 nu există.")]
    [InlineData("BIB-0007", "nimeni@exemplu.ro", 20201, "Nu există cititorul cu adresa nimeni@exemplu.ro.")]
    [InlineData("BIB-0007", "diana.nistor@exemplu.ro", 20205, "Împrumut refuzat: cititor inactiv.")]
    [InlineData("BIB-0007", "alexandru.rusu@exemplu.ro", 20205, "Împrumut refuzat: are penalități neplătite.")]
    public void Lend_Refused_ShowsThePackageMessage(string code, string email, int oraCode, string message)
    {
        var ex = Assert.Throws<OracleException>(() => _loans.Lend(code, email, Librarian));

        Assert.Equal(oraCode, ex.Number);
        Assert.True(DatabaseErrors.IsApplicationError(ex));
        Assert.Equal(message, DatabaseErrors.Describe(ex));
    }

    [DbFact]
    public void Extend_ReservedBook_IsRefused()
    {
        // Ion are o rezervare activa (Ciobanu Radu)
        var ex = Assert.Throws<OracleException>(() => _loans.Extend("BIB-0001"));
        Assert.Equal("Cartea este rezervată de alți cititori.", DatabaseErrors.Describe(ex));
    }

    [DbFact]
    public void Extend_OverdueLoan_IsRefused()
    {
        var ex = Assert.Throws<OracleException>(() => _loans.Extend("BIB-0030"));
        Assert.Equal("Împrumutul este restant și nu mai poate fi prelungit.", DatabaseErrors.Describe(ex));
    }

    [DbFact]
    public void Return_CopyNotLent_IsRefused()
    {
        var ex = Assert.Throws<OracleException>(() => _loans.Return("BIB-0002"));
        Assert.Equal(20206, ex.Number);
        Assert.Equal("Exemplarul BIB-0002 nu este împrumutat.", DatabaseErrors.Describe(ex));
    }
}

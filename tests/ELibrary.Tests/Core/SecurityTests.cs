using System.Text;
using ELibrary.Core.Security;

namespace ELibrary.Tests.Core;

/// <summary>Testele Lucrarii 12: hash-ul parolelor, rolurile si permisiunile.</summary>
public class SecurityTests
{
    [Fact]
    public void Hash_HasTheStoredFormat_AndVerifies()
    {
        string stored = PasswordHasher.Hash("Biblioteca2026");

        string[] parts = stored.Split('$');
        Assert.Equal("PBKDF2-SHA256", parts[0]);
        Assert.Equal("600000", parts[1]);
        Assert.Equal(16, Convert.FromBase64String(parts[2]).Length);   // sarea
        Assert.Equal(32, Convert.FromBase64String(parts[3]).Length);   // hash-ul
        Assert.DoesNotContain("Biblioteca2026", stored);

        Assert.True(PasswordHasher.Verify("Biblioteca2026", stored));
        Assert.False(PasswordHasher.Verify("biblioteca2026", stored));   // literele mari conteaza
        Assert.False(PasswordHasher.Verify("Biblioteca2026 ", stored));
    }

    [Fact]
    public void SamePassword_DifferentSalt_DifferentHash()
    {
        Assert.NotEqual(PasswordHasher.Hash("Biblioteca2026"), PasswordHasher.Hash("Biblioteca2026"));
    }

    [Fact]
    public void Pbkdf2_MatchesTheRfc7914TestVector()
    {
        // RFC 7914, sectiunea 11: PBKDF2-HMAC-SHA256, P = "passwd", S = "salt", c = 1
        string stored = PasswordHasher.Hash("passwd", Encoding.UTF8.GetBytes("salt"), 1);

        byte[] hash = Convert.FromBase64String(stored.Split('$')[3]);
        Assert.Equal(Convert.FromHexString("55ac046e56e3089fec1691c22544b605f94185216dde0465e68b9d57c20dacbc"), hash);
        Assert.True(PasswordHasher.Verify("passwd", stored));
    }

    [Theory]
    [InlineData("")]
    [InlineData("Biblioteca2026")]                                   // parola in clar
    [InlineData("PBKDF2-SHA256$600000$sare")]                        // lipseste o parte
    [InlineData("MD5$1$AAAA$AAAA")]                                  // alt algoritm
    [InlineData("PBKDF2-SHA256$-5$AAAAAAAAAAAAAAAAAAAAAA==$AAAA")]   // iteratii invalide
    [InlineData("PBKDF2-SHA256$1000$nu e Base64!$AAAA")]
    public void Verify_RejectsBadStoredValues(string stored)
    {
        Assert.False(PasswordHasher.Verify("Biblioteca2026", stored));
    }

    [Fact]
    public void DummyHash_MatchesNoUsualPassword()
    {
        Assert.False(PasswordHasher.Verify("", PasswordHasher.DummyHash));
        Assert.False(PasswordHasher.Verify("Biblioteca2026", PasswordHasher.DummyHash));
    }

    [Theory]
    [InlineData("BIBLIOTECAR", UserRole.Librarian, "bibliotecar")]
    [InlineData("ADMINISTRATOR", UserRole.Administrator, "administrator")]
    public void Roles_FromTheDatabaseCode(string code, UserRole role, string name)
    {
        Assert.Equal(role, Roles.FromCode(code));
        Assert.Equal(name, role.DisplayName());
    }

    [Fact]
    public void Roles_UnknownCode_IsAnError()
    {
        Assert.Throws<ArgumentException>(() => Roles.FromCode("bibliotecar"));
    }

    [Theory]
    [InlineData(UserRole.Librarian, Permission.AddBooks, false)]
    [InlineData(UserRole.Librarian, Permission.DeleteReaders, false)]
    [InlineData(UserRole.Librarian, Permission.ViewReports, false)]
    [InlineData(UserRole.Administrator, Permission.AddBooks, true)]
    [InlineData(UserRole.Administrator, Permission.DeleteReaders, true)]
    [InlineData(UserRole.Administrator, Permission.ViewReports, true)]
    public void Permissions_ByRole(UserRole role, Permission permission, bool allowed)
    {
        Assert.Equal(allowed, role.Allows(permission));
        Assert.Equal(allowed, new SignedInUser(1, "u", 1, "U", role).Can(permission));
    }
}

namespace WAIs.Modules.Identity.Infrastructure.Auth;

internal interface IPasswordHasher
{
    string Hash(string password);

    bool Verify(string password, string hash);
}

internal sealed class PasswordHasher : IPasswordHasher
{
    public string Hash(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password, workFactor: 11);
    }

    public bool Verify(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }
}

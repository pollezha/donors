namespace Donors.Shared.Auth;

public sealed class BcryptPasswordHasher : IPasswordHasher
{
    public bool Verify(string password, string hash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            return false;
        }
    }
}

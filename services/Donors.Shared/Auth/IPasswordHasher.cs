namespace Donors.Shared.Auth;

public interface IPasswordHasher
{
    bool Verify(string password, string hash);
}

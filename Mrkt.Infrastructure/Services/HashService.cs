namespace Mrkt.Infrastructure.Services;

public interface IHashService
{
    string Hash(string value);
    bool Verify(string value, string hash);
}

public class HashService : IHashService
{
    public string Hash(string value) => BCrypt.Net.BCrypt.HashPassword(value);
    public bool Verify(string value, string hash) => BCrypt.Net.BCrypt.Verify(value, hash);
}

namespace Crevya.Application.Common.Interfaces;

public interface IHashService
{
    string Hash(string input);
    bool Verify(string input, string hash);
}
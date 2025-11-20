namespace Homework9.Interfaces
{
    internal interface ICipher
    {
        string Encode(string text);
        string Decode(string text);
    }
}

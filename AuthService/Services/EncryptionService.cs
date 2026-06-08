using System.Text;

namespace AuthService.Services;
//klasa odpowiedzialna za szyfrowanie/deszyfrowania
public static class EncryptionService
{
    //Klucz szyfrujący używany podczas szyfrowania i odszyf danych.
    private static readonly string Key = "tajny-klucz-123";
    //metoda przyjmuje zwykły tekst i zwraca zaszyfrowany string
    public static string Encrypt(string text)
    {
        //tekst -> tablica bajtow
        var textBytes = Encoding.UTF8.GetBytes(text);
        //konwersja klucza szyfrującego na bajty
        var keyBytes = Encoding.UTF8.GetBytes(Key);

        for (int i = 0; i < textBytes.Length; i++)
        {
            //miesza dane tekstu z kluczem szyfrującym,
            textBytes[i] ^= keyBytes[i % keyBytes.Length];
        }
       // konwersja zaszyfrowanych bajtów do czytelnego stringa
        return Convert.ToBase64String(textBytes);
    }

    public static string Decrypt(string encrypted)
    {
        //konwersja stringa Base64 z powrotem na bajty
        var textBytes = Convert.FromBase64String(encrypted);
        // ponowne pobranie klucza szyfr
        var keyBytes = Encoding.UTF8.GetBytes(Key);

        for (int i = 0; i < textBytes.Length; i++)
        {
            // ponowne wykonanie operacji xor
            textBytes[i] ^= keyBytes[i % keyBytes.Length];
        }
        //konwersja odszyfrowanych bajtów z powrotem na zwykły tekst
        return Encoding.UTF8.GetString(textBytes);
    }
}
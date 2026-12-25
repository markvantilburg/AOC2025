using System.Text;

namespace kp2026
{
    public class Atbash
    {
        public static string Decrypt(string encrypted)
        {
            StringBuilder decrypted = new StringBuilder();

            foreach (char c in encrypted)
            {
                if (char.IsLetter(c))
                {
                    char lower = char.ToLower(c);
                    char decryptedChar = (char)('z' - (lower - 'a'));
                    decrypted.Append(decryptedChar);
                }
                else
                {
                    decrypted.Append(c);
                }
            }
            
            return decrypted.ToString();
        }
    }
}

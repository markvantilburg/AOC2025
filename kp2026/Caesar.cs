using System.Text;

namespace kp2026
{
    //for (int i = 1; i < 27; i++)
    // {
    //     Console.WriteLine(new kp2026.Caesar().Decrypt("BRUTEFORCE", i));
    // }

    /// <summary>
    /// Provides methods for encrypting and decrypting text using the Caesar cipher.
    /// </summary>
    public class Caesar
    {
        /// <summary>
        /// Decrypt/Encrypt the value with "n" chars
        /// </summary>
        /// <param name="encrypted">String to handle</param>
        /// <param name="rot">Number of positions to rotate</param>
        /// <returns>The decrypted/encrypted string</returns>
        public string Decrypt(string encrypted, int rot)
        {
            // Make sure the rotation is in the correct range 1-26
            int rotation = ((rot % 26) + 26) % 26;

            // nothing to do
            if (rotation == 26)
            {
                return encrypted;
            }

            var decrypted = new StringBuilder(encrypted.Length);
            foreach (char letter in encrypted)
            {
                int number = letter;
                if (number >= 'a' && number <= 'z')
                {
                    number += rotation;

                    if (number > 'z')
                    {
                        number -= 26;
                    }
                }
                else if (number >= 'A' && number <= 'Z')
                {
                    number += rotation;

                    if (number > 'Z')
                    {
                        number -= 26;
                    }
                }

                decrypted.Append((char)number);
            }

            return decrypted.ToString();
        }
    }
}

using System.Text;
using System.Windows;

namespace PasswordGenerator
{
    internal class Program
    {
        private static readonly string _uppercaseChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private static readonly string _lowercaseChars = "abcdefghijklmnopqrstuvwxyz";
        private static readonly string _digits = "0123456789";
        private static readonly string _specialChars = @"!""#$%&'()*+,-./:;<=>?@[\]^_`{|}~";

        private static readonly string[] _characterSets = [_uppercaseChars, _lowercaseChars, _digits, _specialChars];

        [STAThread]
        private static void Main()
        {
            Random random = new();

            int passwordLength = random.Next(12, 16 + 1);

            StringBuilder stringBuilder = new();

            // Ensure the password contains at least one character from each character set
            foreach (string characterSet in _characterSets)
            {
                stringBuilder.Append(characterSet[random.Next(characterSet.Length)]);
                passwordLength--;
            }

            for (int i = 0; i < passwordLength; i++)
            {
                stringBuilder.Append(_characterSets[random.Next(_characterSets.Length)][random.Next(_characterSets.Length)]);
            }

            string password = stringBuilder.ToString();

            random.Shuffle(stringBuilder.ToString().ToCharArray());

            Console.WriteLine($"Generated Password: {password}");
            Clipboard.SetText(password);
            Console.WriteLine("Password saved to clipboard");
            Console.ReadLine();
        }
    }
}

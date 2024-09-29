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

        [STAThread]
        private static void Main()
        {
            Random random = new();

            string[] characterSets = [_uppercaseChars, _lowercaseChars, _digits, _specialChars];

            int passwordLength = random.Next(12, 16 + 1);

            StringBuilder stringBuilder = new();

            // Ensure the password contains at least one character from each character set
            foreach (string characterSet in characterSets)
            {
                stringBuilder.Append(characterSet[random.Next(characterSet.Length)]);
                passwordLength--;
            }

            for (int i = 0; i < passwordLength; i++)
            {
                stringBuilder.Append(characterSets[random.Next(characterSets.Length)][random.Next(characterSets.Length)]);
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

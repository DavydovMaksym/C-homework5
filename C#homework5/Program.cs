namespace C_homework5
{
    class Morse
    {
        static char[] symbols = {
            'A','B','C','D','E','F','G','H','I','J',
            'K','L','M','N','O','P','Q','R','S','T',
            'U','V','W','X','Y','Z'
        };

        static string[] morseCodes = {
            ".-","-...","-.-.","-..",".","..-.","--.","....","..",".---",
            "-.-",".-..","--","-.","---",".--.","--.-",".-.","...","-",
            "..-","...-",".--","-..-","-.--","--.."
        };

        public static string GetMorse(char ch)
        {
            ch = Char.ToUpper(ch);
            for (int i = 0; i < symbols.Length; i++)
            {
                if (symbols[i] == ch)
                    return morseCodes[i];
            }
            return "?";
        }

        public static char GetSymbol(string code)
        {
            for (int i = 0; i < morseCodes.Length; i++)
            {
                if (morseCodes[i] == code)
                    return symbols[i];
            }
            return '?';
        }

        public static string ToMorse(string text)
        {
            string result = "";
            string[] words = text.Split(' ');

            for (int w = 0; w < words.Length; w++)
            {
                string word = words[w];

                for (int i = 0; i < word.Length; i++)
                {
                    result += GetMorse(word[i]);
                    if (i < word.Length - 1)
                        result += " ";
                }

                if (w < words.Length - 1)
                    result += " / ";
            }

            return result;
        }

        public static string FromMorse(string morse)
        {
            string result = "";
            string[] words = morse.Split(new string[] { " / " }, StringSplitOptions.None);

            for (int w = 0; w < words.Length; w++)
            {
                string[] letters = words[w].Split(' ');

                for (int i = 0; i < letters.Length; i++)
                {
                    if (letters[i].Trim() != "")
                        result += GetSymbol(letters[i]);
                }

                if (w < words.Length - 1)
                    result += " ";
            }

            return result;
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Morse Code Translator:");
            Console.WriteLine("This program can translate:");
            Console.WriteLine("1. Text → Morse");
            Console.WriteLine("2. Morse → Text");
            Console.WriteLine("Type 1 or 2 to choose. Press Enter without input to exit.");

            while (true)
            {
                Console.Write("\nChoose mode (1=text→Morse, 2=Morse→text): ");
                string mode = Console.ReadLine();

                if (string.IsNullOrEmpty(mode))
                {
                    Console.WriteLine("Exiting program. Goodbye!");
                    break;
                }

                if (mode == "1")
                {
                    Console.Write("\nEnter text: ");
                    string input = Console.ReadLine();
                    string morse = Morse.ToMorse(input);
                    Console.WriteLine("\nMorse code:");
                    Console.WriteLine(morse);
                }
                else if (mode == "2")
                {
                    Console.WriteLine("\nEnter Morse code (letters separated by space, words by /):");
                    string morseInput = Console.ReadLine();
                    string text = Morse.FromMorse(morseInput);
                    Console.WriteLine("\nTranslated text:");
                    Console.WriteLine(text);
                }
                else
                {
                    Console.WriteLine("Invalid option. Please enter 1 or 2.");
                }
            }
        }
    }
}

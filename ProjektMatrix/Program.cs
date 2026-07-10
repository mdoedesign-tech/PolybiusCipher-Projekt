namespace ProjektMatrix
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Give me a keyword: ");
            string keyword = Console.ReadLine();

            PolybiusCipher cipher = new PolybiusCipher(keyword);


            Console.Write("Type any text: ");
            string text = Console.ReadLine();

            int[] encrypted = cipher.Encrypt(text);

            Console.WriteLine("Encrypted data: ");

            foreach (int number in encrypted)
            {
                Console.Write(number + " ");
            }

            string decrypted = cipher.Decrypt(encrypted);

            Console.WriteLine("Decrypted: ");
            Console.WriteLine(decrypted);
        }
    }
}
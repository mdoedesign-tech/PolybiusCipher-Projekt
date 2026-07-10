using System;
using System.Collections.Generic;
using System.Text;

namespace ProjektMatrix
{
    internal class PolybiusCipher
    {
        private string keyword;
        private char[,] myMatrix = new char[6, 6];


        //method to intvite all the funktions to work
        public PolybiusCipher(string keyword)
        {
            this.keyword = keyword;

            CreateMatrix();

            PrintMatrix();
        }


        //function to create the secret matrix with the secret alphabet
        private void CreateMatrix()
        {
            string alphabet = CreateAlphabet(keyword);

            int index = 0;

            for (int row = 0; row < 6; row++)
            {
                for (int col = 0; col < 6; col++)
                {
                    myMatrix[row, col] = alphabet[index];
                    index++;
                }
            }
        }


        //function to remove the duplicate letters from any given text
        private string RemoveDuplicates(string text)
        {
            string result = "";

            foreach(char c in text)
            {
                if(!result.Contains(c))
                {
                    result += c;
                }
            }

            return result;
        }


        //function to create the secret alhabet from the keyword and the defoult alphabet
        //adding the two togeather then removing the duplicate letters with RemoveDuplictes()
        private string CreateAlphabet (string keyword)
        {
            keyword = keyword.ToUpper();

            string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ?;:)(-!,. ";

            string result = RemoveDuplicates(keyword + alphabet);

            return result;
        }

        // function to print out matrix to the console
        private void PrintMatrix()
        {
            for (int row = 0; row < 6; row++)
            {
                for (int col = 0; col < 6; col++)
                {
                    //Console.Write(myMatrix[row, col] + " ");
                    Console.Write($"[{myMatrix[row, col]}] ");
                }
                Console.WriteLine();
            }
        }

        //function to encrypt a given text
        public int[] Encrypt(string text)
        {
            text = text.ToUpper();

            List<int> result = new List<int>();

            foreach (char c in text)
            {
                int[] position = FindCharacterPosition(c);

                result.Add(position[0]);
                result.Add(position[1]);
            }

            return result.ToArray();

        }
        
        //function to find the position in the matrix for any character
        private int[] FindCharacterPosition(char character)
        {
            for (int row = 0; row < 6; row++)
            {
                for (int col = 0; col < 6; col++)
                {
                    if (myMatrix[row, col] == character)
                    {
                        return new int[] { row, col };
                    }
                }
            }

            return null;
        }

        //function to decrypt the encrypted text
        public string Decrypt(int [] encrypted)
        {
            string result = "";

            for (int i = 0; i < encrypted.Length; i += 2)
            {
                int row = encrypted[i];
                int col = encrypted[i + 1];

                char character = myMatrix[row, col];

                result += character;
            }

            return result;
        }

    }
}

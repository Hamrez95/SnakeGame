using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace SnakeGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int width = 50;
            int height = 20;

            char[,] board = new char[height, width];

            InitializeBoard(board, width, height);

            DrawBoard(board, width, height);

            Console.ReadKey();

        }

        private static void DrawBoard(char[,] board, int width, int height)
        {
            Console.Clear();

            StringBuilder screenBuffer = new StringBuilder();

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    screenBuffer.Append(board[y, x]);
                }
                screenBuffer.AppendLine();
            }

           
            Console.SetCursorPosition(0, 0);
            Console.Write(screenBuffer.ToString());

        }

        private static void InitializeBoard(char[,] board, int width, int height)
        {
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (y == 0 || y == height - 1)
                    {
                        board[y, x] = '#';
                    }
                    else if (x == 0 || x == width - 1)
                    {
                        board[y, x] = '#';
                    }
                    else
                    {
                        board[y, x] = ' ';
                    }
                }
            }

        }
    }
}

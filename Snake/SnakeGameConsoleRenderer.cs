using Snake.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    public class SnakeGameConsoleRenderer : ISnakeGameRenderer
    {
        private const char HorizontalWallSymbol = '-';
        private const char VerticalWallSymbol = '|';
        private const char SnakeSymbol = '*';
        private const char FoodSymbol = '@';

        private int maxWidth;
        private int maxHeight;
        public void Initialize(int maxWidth, int maxHeight)
        {
            Console.CursorVisible= false;
            Console.Clear();
            this.maxWidth = maxWidth;
            this.maxHeight = maxHeight;

            Console.SetWindowSize(maxWidth, maxHeight);

        }

        public void RenderFood(Point food)
        {
            Console.SetCursorPosition( food.Left, food.Top );
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write(FoodSymbol);
            Console.ForegroundColor = ConsoleColor.White;
        }

        public void RenderGameOver()
        {
            Console.SetCursorPosition(maxWidth / 2 - 5, maxHeight / 2 - 2);
            Console.Write("GAME OVER!");
            Console.SetCursorPosition(maxWidth / 2 - 13, maxHeight / 2);
            Console.Write("Press 'enter' to restart...");
          
        }

        public void RenderSnake(Snake snake, Point toRemove = null)
        {
            if (toRemove != null)
            {
                Console.SetCursorPosition(toRemove.Left, toRemove.Top );
                Console.Write(' ');
            }
            foreach (var point in snake.Body)
            {
              
                Console.SetCursorPosition(point.Left, point.Top);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(SnakeSymbol);
                Console.ForegroundColor= ConsoleColor.White;
            }
        }

        public void RenderWalls(int maxWidth, int maxHeight)
        {
                //Top wall
           for (int i = 0; i < maxWidth; i++)
            {
                Console.SetCursorPosition(i, 0);
                Console.Write(HorizontalWallSymbol);
            }
            //Bottom wall
            for (int i = 0; i < maxWidth; i++)
            {
                Console.SetCursorPosition(i, maxHeight- 1);
                Console.Write(HorizontalWallSymbol);
            }
            //Left wall
            for (int i = 0; i < maxHeight; i++)
            {
                Console.SetCursorPosition(0, i);
                Console.Write(VerticalWallSymbol);
            }
            //Right wall
            for (int i = 0; i < maxHeight; i++)
            {
                Console.SetCursorPosition(maxWidth-1, i);
                Console.Write(VerticalWallSymbol);
            }
        }
    }
}

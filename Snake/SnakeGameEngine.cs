using Snake.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    public class SnakeGameEngine
    {
        private const int InitialGameSpeed = 130;
        private const int PlayAreaWidth = 61;
        private const int PlayAreaHeight = 30;

        private const int SnakeStartHeadLeft = 7;
        private const int SnakeStartHeadTop = 1;
        private const int SnakeLength = 6;

        private ISnakeGameRenderer renderer;
        private ISnakeGameInput input;
        private IRandomGenerator randomGenerator;

        private Snake snake;
        private Point availableFood;

        private int gameSpeed;
        public SnakeGameEngine(ISnakeGameRenderer renderer,ISnakeGameInput input, IRandomGenerator randomGenerator)
        {
            this.renderer = renderer;
            this.input = input;
            this.randomGenerator = randomGenerator;
         
        }
        public void Run()
        {
            this.InitializeGame();
            while (true)
            {
                Thread.Sleep(this.gameSpeed);
               
               var removedPoint = this.snake.Move();
              
                var inputDirection = this.input.CheckForInput();
                if (inputDirection != null)
                {
                    this.snake.ChangeDirection(inputDirection.Value);
                }
               
                if(!this.SnakePositionIsValid())
                {
                    this.renderer.RenderGameOver();
                    break;
                }
               
                this.CheckForFood();
               
                this.renderer.RenderSnake(this.snake, removedPoint);
               
            }
            if (this.input.WaitForRestart())
            {
                this.Run();
            }
        }
        public void InitializeGame()
        {
            this.gameSpeed = InitialGameSpeed;

            this.snake = new Snake(SnakeStartHeadLeft, SnakeStartHeadTop, SnakeLength);

            this.renderer.Initialize(PlayAreaWidth, PlayAreaHeight);
            this.renderer.RenderWalls(PlayAreaWidth, PlayAreaHeight);

            this.renderer.RenderSnake(this.snake);
            this.GenerateNewFood();

        }
        private bool SnakePositionIsValid()
        {
            var countHeadPoints = 0;
            foreach (var point in this.snake.Body)
            {
                if (point.Left < 1 ||
                    point.Left >= PlayAreaWidth||
                    point.Top < 1 ||
                    point.Top >= PlayAreaHeight)
                {
                    return false;
                   
                }
                var snakeHead = this.snake.Head;
                if (point.Left == snakeHead.Left && point.Top == snakeHead.Top)
                {
                    countHeadPoints++;
                }
            }
            if (countHeadPoints > 1)
            {
                return false;
            }
            return true;
        }
        private void CheckForFood()
        {
            var snakeHead = this.snake.Head;
            if(this.availableFood.Left == snakeHead.Left &&
                this.availableFood.Top == snakeHead.Top)
            {
                this.snake.IncreaseLength();
                this.gameSpeed -= 5;

                this.GenerateNewFood();

            }
        }
        private void GenerateNewFood()
        {           
            while (true)
            {
                var isValidFood = true;
                var foodLeft = this.randomGenerator.NextNumber(1, PlayAreaWidth-1);
                var foodTop = this.randomGenerator.NextNumber(1, PlayAreaHeight-1);

                if(foodLeft % 2 == 0)
                {
                    foodLeft++;
                }

                foreach (var point in this.snake.Body)
                {
                    if (point.Left == foodLeft && point.Top == foodTop)
                    {
                        isValidFood = false;
                        break;
                    }
                }

                if (isValidFood)
                {
                    this.availableFood = new Point(foodLeft, foodTop);
                    break;
                }
            }
            this.renderer.RenderFood(this.availableFood);
        }
      
    }
}


using System;
using System.Collections.Generic;
using System.Threading;

public class Snake
{
    private const int Width = 40;
    private const int Height = 20;

    private List<Pixel> player1 = new List<Pixel>();
    private List<Pixel> player2 = new List<Pixel>();

    private Obstakel food = new Obstakel();
    private Random random = new Random();

    private int direction1X = 1;
    private int direction1Y = 0;

    private int direction2X = -1;
    private int direction2Y = 0;

    private int score1 = 0;
    private int score2 = 0;

    private bool gameOver = false;

    public void Start()
    {
        Console.CursorVisible = false;
        Console.Clear();

        player1.Add(new Pixel
        {
            xPos = Width / 4,
            yPos = Height / 2,
            karacter = "O",
            schermKleur = ConsoleColor.Green
        });

        player2.Add(new Pixel
        {
            xPos = Width * 3 / 4,
            yPos = Height / 2,
            karacter = "O",
            schermKleur = ConsoleColor.Cyan
        });

        SpawnFood();

        while (!gameOver)
        {
            HandleInput();

            if (gameOver)
                break;

            if (!MoveSnake(player1, player2,
                direction1X, direction1Y, ref score1))
            {
                gameOver = true;
                break;
            }

            if (!MoveSnake(player2, player1,
                direction2X, direction2Y, ref score2))
            {
                gameOver = true;
                break;
            }

            Draw();
            Thread.Sleep(150);
        }

        Console.SetCursorPosition(0, Height + 3);
        Console.WriteLine("Koniec gry!");
        Console.WriteLine("Gracz 1 - wynik: " + score1);
        Console.WriteLine("Gracz 2 - wynik: " + score2);

        if (score1 > score2)
            Console.WriteLine("Wygrywa gracz 1!");
        else if (score2 > score1)
            Console.WriteLine("Wygrywa gracz 2!");
        else
            Console.WriteLine("Remis!");

        Console.WriteLine("Nacisnij dowolny klawisz...");
        Console.ReadKey();
        Console.CursorVisible = true;
    }

    private void HandleInput()
    {
        while (Console.KeyAvailable)
        {
            ConsoleKey key = Console.ReadKey(true).Key;

            switch (key)
            {
                // Gracz 1 - strzalki
                case ConsoleKey.UpArrow:
                    if (direction1Y != 1)
                    {
                        direction1X = 0;
                        direction1Y = -1;
                    }
                    break;

                case ConsoleKey.DownArrow:
                    if (direction1Y != -1)
                    {
                        direction1X = 0;
                        direction1Y = 1;
                    }
                    break;

                case ConsoleKey.LeftArrow:
                    if (direction1X != 1)
                    {
                        direction1X = -1;
                        direction1Y = 0;
                    }
                    break;

                case ConsoleKey.RightArrow:
                    if (direction1X != -1)
                    {
                        direction1X = 1;
                        direction1Y = 0;
                    }
                    break;

                // Gracz 2 - W, A, S, D
                case ConsoleKey.W:
                    if (direction2Y != 1)
                    {
                        direction2X = 0;
                        direction2Y = -1;
                    }
                    break;

                case ConsoleKey.S:
                    if (direction2Y != -1)
                    {
                        direction2X = 0;
                        direction2Y = 1;
                    }
                    break;

                case ConsoleKey.A:
                    if (direction2X != 1)
                    {
                        direction2X = -1;
                        direction2Y = 0;
                    }
                    break;

                case ConsoleKey.D:
                    if (direction2X != -1)
                    {
                        direction2X = 1;
                        direction2Y = 0;
                    }
                    break;

                case ConsoleKey.Escape:
                    gameOver = true;
                    break;
            }
        }
    }

    private bool MoveSnake(
        List<Pixel> snake,
        List<Pixel> otherSnake,
        int directionX,
        int directionY,
        ref int score)
    {
        int newX = snake[0].xPos + directionX;
        int newY = snake[0].yPos + directionY;

        if (newX <= 0 || newX >= Width - 1 ||
            newY <= 0 || newY >= Height - 1)
        {
            return false;
        }

        bool eating = newX == food.Xpos && newY == food.Ypos;

        int checkLength = eating ? snake.Count : snake.Count - 1;

        for (int i = 0; i < checkLength; i++)
        {
            if (snake[i].xPos == newX && snake[i].yPos == newY)
                return false;
        }

        foreach (Pixel part in otherSnake)
        {
            if (part.xPos == newX && part.yPos == newY)
                return false;
        }

        snake.Insert(0, new Pixel
        {
            xPos = newX,
            yPos = newY,
            karacter = "O",
            schermKleur = snake == player1
                ? ConsoleColor.Green
                : ConsoleColor.Cyan
        });

        if (eating)
        {
            score += 10;
            SpawnFood();
        }
        else
        {
            snake.RemoveAt(snake.Count - 1);
        }

        return true;
    }

    private void SpawnFood()
    {
        do
        {
            food.Xpos = random.Next(1, Width - 1);
            food.Ypos = random.Next(1, Height - 1);
        }
        while (
            player1.Exists(p =>
                p.xPos == food.Xpos && p.yPos == food.Ypos)
            ||
            player2.Exists(p =>
                p.xPos == food.Xpos && p.yPos == food.Ypos)
        );
    }

    private void Draw()
    {
        Console.SetCursorPosition(0, 0);

        Console.WriteLine(
            "Gracz 1: " + score1 +
            "       Gracz 2: " + score2 + "       ");

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (x == 0 || x == Width - 1 ||
                    y == 0 || y == Height - 1)
                {
                    Console.ForegroundColor = ConsoleColor.Gray;
                    Console.Write("#");
                }
                else if (player1.Exists(p =>
                    p.xPos == x && p.yPos == y))
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("■");
                }
                else if (player2.Exists(p =>
                    p.xPos == x && p.yPos == y))
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write("■");
                }
                else if (food.Xpos == x && food.Ypos == y)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("*");
                }
                else
                {
                    Console.Write(" ");
                }
            }

            Console.WriteLine();
        }

        Console.ResetColor();
    }
}

using System;
using System.Collections.Generic;
using System.Threading;

public class Snake
{
    private const int Width = 40;
    private const int Height = 20;

    private List<Pixel> body = new List<Pixel>();
    private Obstakel food = new Obstakel();
    private Random random = new Random();

    private int directionX = 1;
    private int directionY = 0;
    private int score = 0;
    private bool gameOver = false;

    public void Start()
    {
        Console.CursorVisible = false;
        Console.Clear();

        body.Add(new Pixel
        {
            xPos = Width / 2,
            yPos = Height / 2,
            karacter = "O",
            schermKleur = ConsoleColor.Green
        });

        SpawnFood();

        while (!gameOver)
        {
            HandleInput();
            Move();
            Draw();
            Thread.Sleep(150);
        }

        Console.SetCursorPosition(0, Height + 3);
        Console.WriteLine("Koniec gry! Wynik: " + score);
        Console.WriteLine("Nacisnij dowolny klawisz...");
        Console.ReadKey();
        Console.CursorVisible = true;
    }

    private void HandleInput()
    {
        if (!Console.KeyAvailable)
            return;

        ConsoleKey key = Console.ReadKey(true).Key;

        switch (key)
        {
            case ConsoleKey.UpArrow:
                if (directionY != 1)
                {
                    directionX = 0;
                    directionY = -1;
                }
                break;

            case ConsoleKey.DownArrow:
                if (directionY != -1)
                {
                    directionX = 0;
                    directionY = 1;
                }
                break;

            case ConsoleKey.LeftArrow:
                if (directionX != 1)
                {
                    directionX = -1;
                    directionY = 0;
                }
                break;

            case ConsoleKey.RightArrow:
                if (directionX != -1)
                {
                    directionX = 1;
                    directionY = 0;
                }
                break;

            case ConsoleKey.Escape:
                gameOver = true;
                break;
        }
    }

    private void Move()
    {
        if (gameOver)
            return;

        int newX = body[0].xPos + directionX;
        int newY = body[0].yPos + directionY;

        if (newX <= 0 || newX >= Width - 1 ||
            newY <= 0 || newY >= Height - 1)
        {
            gameOver = true;
            return;
        }

        bool eating = newX == food.Xpos && newY == food.Ypos;

        int checkLength = eating ? body.Count : body.Count - 1;

        for (int i = 0; i < checkLength; i++)
        {
            if (body[i].xPos == newX && body[i].yPos == newY)
            {
                gameOver = true;
                return;
            }
        }

        body.Insert(0, new Pixel
        {
            xPos = newX,
            yPos = newY,
            karacter = "O",
            schermKleur = ConsoleColor.Green
        });

        if (eating)
        {
            score += 10;
            SpawnFood();
        }
        else
        {
            body.RemoveAt(body.Count - 1);
        }
    }

    private void SpawnFood()
    {
        do
        {
            food.Xpos = random.Next(1, Width - 1);
            food.Ypos = random.Next(1, Height - 1);
        }
        while (body.Exists(p =>
            p.xPos == food.Xpos && p.yPos == food.Ypos));
    }

    private void Draw()
    {
        Console.SetCursorPosition(0, 0);

        Console.WriteLine("Wynik: " + score + "       ");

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
                else if (body.Exists(p => p.xPos == x && p.yPos == y))
                {
                    Console.ForegroundColor = ConsoleColor.Green;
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
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace Oyun
{
    class Program
    {
        static int width = 40;
        static int height = 20;
        static int playerX = 20;
        static int playerY = 19;
        static int score = 0;
        static int targetScore = 50;
        static int maxTimeSeconds = 30;
        static string logFile = "game_log.txt";
        static Random rnd = new Random();

        class Item
        {
            public int X { get; set; }
            public int Y { get; set; }
            public char Symbol { get; set; }
        }

        static List<Item> items = new List<Item>();

        static void Main(string[] args)
        {
            File.WriteAllText(logFile, "--- OYUN BAŞLADI ---\n");

            Console.CursorVisible = false;
            Stopwatch timer = new Stopwatch();
            timer.Start();

            bool isGameOver = false;

            while (!isGameOver)
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKey key = Console.ReadKey(true).Key;
                    Log($"INPUT -> key={key} playerX={playerX} playerY={playerY}");

                    if (key == ConsoleKey.LeftArrow && playerX > 0)
                    {
                        playerX--;
                        Log($"UPDATE -> playerMoved playerX={playerX} playerY={playerY}");
                    }
                    else if (key == ConsoleKey.RightArrow && playerX < width - 1)
                    {
                        playerX++;
                        Log($"UPDATE -> playerMoved playerX={playerX} playerY={playerY}");
                    }
                    else if (key == ConsoleKey.Escape)
                    {
                        isGameOver = true;
                        Log("GAME_OVER -> reason=PlayerQuit");
                    }
                }

                if (rnd.Next(0, 100) < 15)
                {
                    int spawnX = rnd.Next(0, width);
                    char symbol = rnd.Next(0, 2) == 0 ? '*' : 'O';
                    items.Add(new Item { X = spawnX, Y = 0, Symbol = symbol });
                    Log($"UPDATE -> itemSpawned x={spawnX} y=0 symbol={symbol}");
                }

                for (int i = items.Count - 1; i >= 0; i--)
                {
                    items[i].Y++;
                    Log($"UPDATE -> itemMoved x={items[i].X} y={items[i].Y}");

                    if (items[i].Y >= height)
                    {
                        items.RemoveAt(i);
                    }
                }

                for (int i = items.Count - 1; i >= 0; i--)
                {
                    Log($"COLLISION_CHECK -> itemX={items[i].X} itemY={items[i].Y} playerX={playerX} playerY={playerY}");

                    if (items[i].X == playerX && items[i].Y == playerY)
                    {
                        score += 10;
                        Log($"COLLISION -> score={score}");
                        items.RemoveAt(i);
                    }
                }

                if (score >= targetScore)
                {
                    Log($"GAME_OVER -> reason=TargetScoreReached finalScore={score}");
                    isGameOver = true;
                }
                if (timer.Elapsed.TotalSeconds >= maxTimeSeconds)
                {
                    Log($"GAME_OVER -> reason=TimeUp finalScore={score}");
                    isGameOver = true;
                }

                DrawScreen(timer.Elapsed.TotalSeconds);
                Thread.Sleep(100);
            }

            Console.Clear();
            Console.WriteLine("Oyun Bitti!");
            Console.WriteLine($"Final Skorunuz: {score}");
            Console.WriteLine($"Log dosyası ({logFile}) kaydedildi.");
            Console.ReadLine();
        }

        static void DrawScreen(double elapsedSeconds)
        {
            Console.SetCursorPosition(0, 0);
            string[] screen = new string[height];
            for (int y = 0; y < height; y++)
            {
                char[] row = new string(' ', width).ToCharArray();
                foreach (var item in items)
                {
                    if (item.Y == y) row[item.X] = item.Symbol;
                }
                if (y == playerY) row[playerX] = '@';
                screen[y] = new string(row);
            }

            foreach (var line in screen)
            {
                Console.WriteLine(line);
            }

            Console.WriteLine(new string('-', width));
            Console.WriteLine($"Skor: {score} / {targetScore}  |  Süre: {(int)elapsedSeconds} / {maxTimeSeconds}s    ");
        }

        static void Log(string message)
        {
            try
            {
                File.AppendAllText(logFile, message + Environment.NewLine);
            }
            catch { }
        }
    }
}
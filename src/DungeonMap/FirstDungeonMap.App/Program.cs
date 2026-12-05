using FirstDungeonMap.App.UI;
using FirstDungeonMap.Core.Maps;

namespace FirstDungeonMap.App;

public static class Program
{
    private const int PlayerX = 2;
    private const int PlayerY = 2;

    public static void Main()
    {
        Console.WriteLine("=== PIERWSZA MAPA LOCHU ===");
        Console.WriteLine("Wybierz zadanie 1–7:");

        if (!int.TryParse(Console.ReadLine(), out int taskNumber) || taskNumber < 1 || taskNumber > 7)
        {
            Console.WriteLine("Niepoprawny numer zadania.");
            return;
        }

        switch (taskNumber)
        {
            case 1: Task1(); break;
            case 2: Task2(); break;
            case 3: Task3(); break;
            case 4: Task4(); break;
            case 5: Task5(); break;
            case 6: Task6(); break;
            case 7: Task7(); break;
        }
    }

    private static void Task1()
    {
        char[,] map =
        {
            { '#', '#', '#', '#', '#' },
            { '#', '.', '.', '>', '#' },
            { '#', '.', '.', '.', '#' },
            { '#', '#', '#', '#', '#' }
        };

        for (int y=0; y<map.GetLength(0);y++)
        {
            for (int x=0;x<map.GetLength(1);x++)
            {
                Console.Write(map[y,x]);
            }
            Console.WriteLine();
        }
        Console.WriteLine($"Liczba pól (map.Length): {map.Length}");
        Console.WriteLine($"Mapa ma {map.GetLength(0)} wiersze i {map.GetLength(1)} kolumn.");
        Console.WriteLine($"Wartość z pola (x=3, y=1) to: {map[1,3]}");
    }

    private static void Task2()
    {
        const int width = 12;
        const int height = 7;
        char[,] map = new char[height, width];
        for (int y=0; y<map.GetLength(0);y++)
        {
            for (int x=0;x<map.GetLength(1);x++)
            {
                if (y==0 || y==map.GetLength(0)-1 || x==0 || x==map.GetLength(1)-1)
                {
                    map[y,x]='#';
                }
                else
                {
                    map[y,x]='.';
                }
            }
        }
        MapRenderer.Print(map);
    }

    private static void Task3()
    {
        char[,] map = DungeonMap.Create(12, 7);
        map[3,9]='#';
        map[5,2]='#';
        map[2,9]='#';
        map[1,10]='>'; // y = 1, x = 10
        map[4,8]='$';  // y = 4, x = 8
        MapRenderer.Print(map);
        MapRenderer.PrintLegend();
    }

    private static void Task4()
    {
        char[,] map = DungeonMap.Create(12,7);
        map[1,10]='>';
        int playerX = 2;
        int playerY = 2;
        MapRenderer.Print(map, playerX, playerY);
        Console.WriteLine($"Wartość pod graczem ({playerX}, {playerY}): {map[playerY, playerX]}");

        Console.WriteLine();
        playerX = 10;
        playerY = 1;
        MapRenderer.Print(map, playerX, playerY);
        Console.WriteLine($"Wartość pod graczem ({playerX}, {playerY}): {map[playerY, playerX]}");

    }

    private static void Task5()
    {
        char[,] map = DungeonMap.CreateSample();
        int[,] coordinates = { { 2, 2 }, { 0, 0 }, { 20, 3 }, { 10, 5 }, {-1,2}, {2,-1}, {12,3}, {3,7}, {10,1} };

        for (int i = 0; i < coordinates.GetLength(0); i++)
        {
            int x = coordinates[i, 0];
            int y = coordinates[i, 1];
            Console.WriteLine($"({x}, {y}) -> wewnątrz: {DungeonMap.IsInside(map, x, y)}, dostępne: {DungeonMap.IsWalkable(map, x, y)}");
        }
    }

    private static void Task6()
    {
        char[,] map = DungeonMap.CreateSample();
        MapRenderer.Print(map, PlayerX, PlayerY);
        Console.WriteLine("\n=== RAPORT ===");
        Console.WriteLine($"Rozmiar: {map.GetLength(1)} x {map.GetLength(0)}");
        int walls = DungeonMap.CountSymbol(map, '#');
        int floors = DungeonMap.CountSymbol(map, '.');
        int treasures = DungeonMap.CountSymbol(map, '$');
        int exits = DungeonMap.CountSymbol(map, '>');
        Console.WriteLine($"Ściany: {walls}");
        Console.WriteLine($"Podłoga: {floors}");
        Console.WriteLine($"Skarby: {treasures}");
        if (DungeonMap.TryFindSymbol(map,'>', out int exitX, out int exitY))
        {
            Console.WriteLine($"Wyjście: x={exitX}, y={exitY}");
        }
        else
        {
            Console.WriteLine("Wyjście: brak");
        }

        int sum = walls + floors + treasures + exits;
        Console.WriteLine($"Suma liczników: {sum}, map.Length: {map.Length} -> {(sum == map.Length ? "zgodne" : "NIEZGODNE")}");

        Console.WriteLine("=== TEST ! ===");
        if (DungeonMap.TryFindSymbol(map,'!', out int testExitX, out int testExitY))
        {
            Console.WriteLine($"! : ({testExitX}, {testExitY})");
        }
        else
        {
            Console.WriteLine("! : brak");
        }

    }

    private static void Task7()
    {
        char[,] map = CreateCartographerMap();
        int playerX = 2;
        int playerY = 6;

        Console.WriteLine("=== KARTOGRAF LOCHU ===");
        MapRenderer.Print(map, playerX, playerY);
        MapRenderer.PrintLegend();

        PrintReport(map, playerX, playerY);
        AskForField(map);
    }

    private static char[,] CreateCartographerMap()
    {
        char[,] map = DungeonMap.Create(20, 10);
        int width = map.GetLength(1);
        int height = map.GetLength(0);

        int wallX = 7;
        for (int y = 1; y < height - 1; y++)
        {
            map[y, wallX] = '#';
        }
        map[4, wallX] = '.';

        int wallY = 5;
        for (int x = wallX + 1; x < width - 1; x++)
        {
            map[wallY, x] = '#';
        }
        map[wallY, 13] = '.';

        map[1, 18] = '>';
        map[2, 4] = '$';
        map[7, 15] = '$';
        return map;
    }

    private static void PrintReport(char[,] map, int playerX, int playerY)
    {
        int width = map.GetLength(1);
        int height = map.GetLength(0);
        int walls = DungeonMap.CountSymbol(map, '#');
        int floors = DungeonMap.CountSymbol(map, '.');
        int treasures = DungeonMap.CountSymbol(map, '$');
        int exits = DungeonMap.CountSymbol(map, '>');

        Console.WriteLine("\n=== RAPORT ===");
        Console.WriteLine($"Rozmiar: {width} x {height} ({map.Length} pól)");
        Console.WriteLine($"Ściany: {walls}");
        Console.WriteLine($"Podłoga: {floors}");
        Console.WriteLine($"Skarby: {treasures}");
        Console.WriteLine($"Wyjścia: {exits}");
        Console.WriteLine($"Suma liczników: {walls + floors + treasures + exits} (map.Length = {map.Length})");
        Console.WriteLine($"Gracz: x={playerX}, y={playerY}");

        if (DungeonMap.TryFindSymbol(map, '>', out int exitX, out int exitY))
        {
            Console.WriteLine($"Wyjście: x={exitX}, y={exitY}");
        }
        else
        {
            Console.WriteLine("Wyjście: brak");
        }

        Console.WriteLine($"Start dostępny: {(DungeonMap.IsWalkable(map, playerX, playerY) ? "tak" : "nie")}");

        if (DungeonMap.TryValidate(map, playerX, playerY, out string error))
        {
            Console.WriteLine("Mapa jest poprawna.");
        }
        else
        {
            Console.WriteLine($"Mapa jest niepoprawna: {error}");
        }
    }

    private static void AskForField(char[,] map)
    {
        Console.WriteLine("\n=== SPRAWDŹ POLE ===");
        Console.Write("Podaj x: ");
        bool xOk = int.TryParse(Console.ReadLine(), out int x);
        Console.Write("Podaj y: ");
        bool yOk = int.TryParse(Console.ReadLine(), out int y);

        if (!xOk || !yOk)
        {
            Console.WriteLine("Współrzędne muszą być liczbami całkowitymi.");
        }
        else if (DungeonMap.IsInside(map, x, y))
        {
            Console.WriteLine($"Pole (x={x}, y={y}) zawiera: {map[y, x]}");
        }
        else
        {
            Console.WriteLine($"Pole (x={x}, y={y}) leży poza mapą {map.GetLength(1)} x {map.GetLength(0)}.");
        }
    }


    private static void PrintValidation(string name, char[,] map, int playerX, int playerY)
    {
        if (DungeonMap.TryValidate(map, playerX, playerY, out string error))
        {
            Console.WriteLine($"{name,-18} -> poprawna");
        }
        else
        {
            Console.WriteLine($"{name,-18} -> błąd: {error}");
        }
    }
}

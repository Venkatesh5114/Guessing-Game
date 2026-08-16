using System.Text;
using static System.Console;

class Program
{
    static void Main()
    {        
        Console.OutputEncoding = new UnicodeEncoding();
        Write("Enter Number of rows: ");
        int.TryParse(ReadLine(), out int n);
        List<List<int>> results = new();
        List<int> rows = new();
        Solve(rows);
        WriteLine($"Total solutions for {n} queens: {results.Count}");
        int solution = 0;
        while(solution < results.Count)
        {
            rows = results[solution];
            WriteLine($"{solution + 1}{(solution == 0 ? "st" : solution == 1 ? "nd" : solution == 2 ? "rd" : "th")} solution");
            DisplayBoard(n);
            WriteLine("\nPress \u279C to see the next solution... \nPress \u2190 to see the previous solution... \nPress esc to exit... ");
            var key = ReadKey().Key;
            while (!(key == ConsoleKey.RightArrow || key == ConsoleKey.LeftArrow || key == ConsoleKey.Escape)) key = ReadKey().Key;
            if(key == ConsoleKey.Escape) break;
            solution = key == ConsoleKey.RightArrow ? solution < results.Count - 1 
                                                    ? solution + 1 : solution : solution > 0 ? solution - 1 : 0;
        }

        void Solve(List<int> rows)
        {
            if (rows.Count == n)
            {
                results.Add([.. rows]);
                return;
            }
            for (int col = 0; col < n; col++)
            {
                if (IsSafe(rows.Count, col))
                {
                    rows.Add(col);
                    Solve(rows);
                    rows.RemoveAt(rows.Count - 1);
                }
            }
        }

        bool IsSafe(int row, int col)
        {
            for(int i = 0; i < rows.Count; i++)
            {
                if (rows[i] == col) return false;
                if (Math.Abs(col - rows[i]) == Math.Abs(row - i)) return false;            
            }
            return true;
        }

        void DisplayBoard(int num)
        {
            const string TLC = "┌", TE = "────┬", TRC = "────┐", ML = "├", ME = "────┼", MR = "────┤",
                         BLC = "└", BE = "────┴", BRC = "────┘", VERT = "│", EMPTY = "    │", QUEEN = " ♕  │";
            for(int i = 0;i <= num * 2; i++)
            {
                for (int j = 0; j <= num ; j++)
                {
                    if (i == 0) Write(j == 0 ? TLC : j == num ? TRC : TE);
                    else if (i == num * 2) Write(j == 0 ? BLC : j == num ? BRC : BE);
                    else if (i % 2 == 0) Write(j == 0 ? ML : j == num ? MR : ME);
                    else Write(j == 0 ? VERT : rows[i / 2] == j - 1 ? QUEEN : EMPTY);
                }
                WriteLine();
            }

        }
    }
}
Mode mode = GetMode();
Console.WriteLine(mode);
int num = MaxValue(mode, out int loop);
int power = 1;
int rem = 0;
string bin = "";
Console.WriteLine($"Think of a number between 1 and {num}");
for(int i = 0; i < loop - 1; i++)
{
    GuessResult guessResult = YesOrNo(power, rem);
    Console.WriteLine(guessResult);
    if(guessResult == GuessResult.Yes)
    {
        bin = '0' + bin;
    }
    else
    {
        bin = '1' + bin;
        rem += power;
    }
    //rem += power;
    power *= 2;
}
Console.WriteLine(BinToInt(bin));
for(; ; ) { }


int BinToInt(string bin)
{
    int result = 0;
    foreach (char c in bin)
    {
        result = result * 2 + (c == '1' ? 1 : 0);
    }
    return result;
}

GuessResult YesOrNo(int power, int rem)
{
    Console.Write($"The number when divided by {power * 2} is remainder {rem} (Y/N): ");
    for(; ; )
    {
        var key = Console.ReadKey(true).Key;
        switch (key)
        {
            case ConsoleKey.Y:
                return GuessResult.Yes;
            case ConsoleKey.N:
                return GuessResult.No;
        }
    }
}



Mode GetMode()
{
    Console.Write("Enter Mode((E)asy, (M)edium, (H)ard): ");
    for(; ; )
    {
        var key = Console.ReadKey(true).Key;
        switch(key)
        {
            case ConsoleKey.E:
                return Mode.Easy;
            case ConsoleKey.M:
                return Mode.Medium;
            case ConsoleKey.H:
                return Mode.Hard;
        }
    }
}

int MaxValue(Mode mode, out int loop)
{
    switch(mode)
    {
        case Mode.Easy:
            loop = 7;
            return 127;            
        case Mode.Hard:
            loop = 10;
            return 1023;
        default:
            loop = 9;
            return 511;
    }
}

enum Mode { Easy, Medium, Hard };

enum GuessResult {Yes, No };

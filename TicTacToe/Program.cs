char[] table = new char[9];
Console.WriteLine("Welcome to Tic Tac Toe! Player 1 goes first. Must enter a number between 0 and 8");
for (int i = 0; i <table.Length; i++)
{
    table[i] = ' ';
}

PrintTable(table); // empty table

char currentMove = 'X';
int turns = 0;
while (true)
{
    Console.WriteLine("Player " + currentMove + ", enter your move (0-8):");
    int square = int.Parse(Console.ReadLine());
    if (square < 0 || square > 8)
    {
        Console.WriteLine("Nah dude lol. Must be between 0 and 8.");
        }
        else if (table[square] != ' ')
        {
            Console.WriteLine("Too late! Already taken. Try again.");
            }
            else
            {
                // place the mark, print, win check, switch
                table[square] = currentMove;
                turns++;
                PrintTable(table);
                if (Win(table, currentMove))
                {
                    break;
                    }
                    else if (turns == 9)
                    {
                        Console.WriteLine("It's a tie!");
                        break;
                    }
                currentMove = (currentMove == 'X') ? 'O' : 'X';
            }
    }

bool Win(char[] table, char mark)

{
    mark = char.ToUpper(mark);
    if (mark != 'X' && mark != 'O')
    {
        Console.WriteLine("Invalid mark. Must be 'X' or 'O'.");
        return false;
    }

    if ((table[0] == mark && table[1] == mark && table[2] == mark) ||
        (table[3] == mark && table[4] == mark && table[5] == mark) ||
        (table[6] == mark && table[7] == mark && table[8] == mark) ||
        (table[0] == mark && table[3] == mark && table[6] == mark) ||
        (table[1] == mark && table[4] == mark && table[7] == mark) ||
        (table[2] == mark && table[5] == mark && table[8] == mark) ||
        (table[0] == mark && table[4] == mark && table[8] == mark) ||
        (table[2] == mark && table[4] == mark && table[6] == mark))
    {
        Console.WriteLine("Player "+ mark + "wins!");
        return true;
    }
    else
    {
        return false;
    }
}

void PrintTable(char[] table)

{
    Console.WriteLine( table[0] + " | " + table[1] + " | " + table[2]);
    Console.WriteLine("--+---+--");
    Console.WriteLine( table[3] + " | " + table[4] + " | " + table[5]);
    Console.WriteLine("--+---+--");
    Console.WriteLine( table[6] + " | " + table[7] + " | " + table[8]);
}
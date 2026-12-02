using System.Diagnostics;

const string pattern = "roygbv";

string? program = Console.ReadLine();
if (string.IsNullOrWhiteSpace(program))
{
    Console.WriteLine("No input provided.");
    return;
}

if (!program.All(pattern.Contains))
{
    Console.WriteLine($"Invalid input. Please enter a string containing only the characters {pattern}.");
    return;
}

Console.WriteLine(CalculateTotalDistance(pattern, program));
return;

static int CalculateTotalDistance(string pattern, string program)
{
    string paddedPattern = pattern + pattern;
    int distance = 0;
    int currentIndex = 0;
    for (int i = 0; i < program.Length; i++)
    {
        int newIndex = paddedPattern.IndexOf(program[i], currentIndex + 1);
        if (newIndex == -1)
        {
            throw new UnreachableException();
        }

        distance += newIndex - currentIndex;
        currentIndex = newIndex % pattern.Length;
    }

    return distance;
}
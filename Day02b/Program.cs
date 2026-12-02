using System.Diagnostics;

// The allowed symbols, in their circular order.
const string pattern = "roygbv";

// Read and validate the sequence before calculating its distance.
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

// Sort the symbols into the required order, then measure the total circular distance.
Console.WriteLine(CalculateTotalDistance(pattern, SortProgram(pattern, program)));

return;

// Sum the forward steps needed to visit each symbol in the program.
static int CalculateTotalDistance(string pattern, string program)
{
    // Repeating the pattern lets IndexOf find a symbol after wrapping around.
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

// Reorder the program according to the rotated pattern's symbol positions to ensure we always take the longest route.
static string SortProgram(string pattern, string program)
{
    string updatedPattern = pattern[1..] + pattern[0];
    int[] updatedProgram = [.. program.Select(c => updatedPattern.Contains(c) ? updatedPattern.IndexOf(c) : throw new UnreachableException()).OrderByDescending(i => i)];
    return new string([.. updatedProgram.Select(i => updatedPattern[i])]);
}

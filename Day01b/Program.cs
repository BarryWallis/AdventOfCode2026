/* 
 * Read standard input and determine the product of the top three numbers in the input.
 */
using System.Net.Http.Headers;

string? line;
Dictionary<int, int> numbers = [with(1000)];
while ((line = Console.ReadLine()) is not null)
{
    // Process the input line
    if (int.TryParse(line, out int number))
    {
        if (numbers.TryGetValue(number, out int value1))
        {
            numbers[number] = ++value1;
        }
        else
        {
            numbers[number] = 1;
        }
    }
}

IEnumerable<KeyValuePair<int, int>> largestThreeEntries = numbers
    .Where(entry => entry.Value > 0)
    .OrderBy (entry => entry.Value)
    .Take(3);

int product = 1;
foreach (KeyValuePair<int, int> entry in largestThreeEntries)
{
    product *= entry.Key;
}
Console.WriteLine(product);



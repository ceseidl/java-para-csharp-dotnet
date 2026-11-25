var numbers = new List<int> { 1, 2, 3, 4, 5, 6 };
var result = numbers
    .Where(n => n % 2 == 0)
    .Select(n => n * n)
    .ToList();
Console.WriteLine(string.Join(", ", result));

using System.Text.RegularExpressions;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter path to C# file:");
        string path = Console.ReadLine();

        if (!File.Exists(path))
        {
            Console.WriteLine("File not found.");
            return;
        }

        var lines = File.ReadAllLines(path);
        string content = File.ReadAllText(path);

        // Count methods
        var methodPattern = @"(public|private|protected|internal|static|\s)+\s+\w+\s+\w+\s*\(";
        int methodCount = Regex.Matches(content, methodPattern).Count;

        // Count loops
        int loopCount =
            Regex.Matches(content, @"\bfor\s*\(").Count +
            Regex.Matches(content, @"\bforeach\s*\(").Count +
            Regex.Matches(content, @"\bwhile\s*\(").Count;

        // Count conditionals
        int ifCount = Regex.Matches(content, @"\bif\s*\(").Count;
        int switchCount = Regex.Matches(content, @"\bswitch\s*\(").Count;

        // Simple cyclomatic complexity
        int complexity = 1 + ifCount + loopCount + switchCount;

        // Find longest method (by lines)
        int longestMethod = GetLongestMethod(lines);

        Console.WriteLine("\n===== Code Complexity Report =====");
        Console.WriteLine($"Methods Found: {methodCount}");
        Console.WriteLine($"Longest Method (lines): {longestMethod}");
        Console.WriteLine($"Loops: {loopCount}");
        Console.WriteLine($"Conditionals (if): {ifCount}");
        Console.WriteLine($"Switch Statements: {switchCount}");
        Console.WriteLine($"Estimated Cyclomatic Complexity: {complexity}");
    }

    static int GetLongestMethod(string[] lines)
    {
        int maxLength = 0;
        int currentLength = 0;
        int braceCount = 0;
        bool insideMethod = false;

        var methodSignaturePattern = new Regex(@"\b(public|private|protected|internal|static)\s+[\w<>

\[\]

,\s]+\s+\w+\s*\(");

        foreach (var line in lines)
        {
            // Detect method signature
            if (!insideMethod && methodSignaturePattern.IsMatch(line))
            {
                insideMethod = true;
                currentLength = 0;
                braceCount = 0;
            }

            if (insideMethod)
            {
                // Count this line
                currentLength++;

                // Count braces
                if (line.Contains("{"))
                    braceCount++;

                if (line.Contains("}"))
                    braceCount--;

                // Method ends when braces return to zero AFTER at least one {
                if (braceCount == 0 && currentLength > 1)
                {
                    maxLength = Math.Max(maxLength, currentLength);
                    insideMethod = false;
                }
            }
        }

        return maxLength;
    }


}

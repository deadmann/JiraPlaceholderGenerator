using System.Text;

// Launch example:
// dotnet run -- -n 150 -c TWC

string? projectKey = null;
int? maxIssueNumber = null;

// Parse arguments
for (int i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
       case "-n":
        {
            if (i + 1 >= args.Length)
            {
                ExitWithUsage("Missing value for -n.");
            }

            i++;

            if (!int.TryParse(args[i], out int number))
            {
                ExitWithUsage($"'{args[i]}' is not a valid number.");
            }

            maxIssueNumber = number;
            break;
        }

        case "-c":
            if (i + 1 >= args.Length || string.IsNullOrWhiteSpace(args[++i]))
            {
                ExitWithUsage("Invalid value for -c.");
            }

            projectKey = args[i].Trim().ToUpperInvariant();
            break;

        default:
            ExitWithUsage($"Unknown argument: {args[i]}");
            break;
    }
}

// Enforce mandatory arguments
if (projectKey is null)
{
    ExitWithUsage("Missing required argument: -c");
}

if (maxIssueNumber is null)
{
    ExitWithUsage("Missing required argument: -n");
}

var sb = new StringBuilder();

sb.AppendLine("Summary,Issue Type,Status,Resolution,Description");

for (int i = 1; i <= maxIssueNumber.Value; i++)
{
    string summary = $"{projectKey}-{i} Historical Placeholder";

    string description =
        $"Issue {projectKey}-{i} existed in a previous Jira Cloud instance. " +
        "The original issue data is unavailable. " +
        "This placeholder exists solely to preserve historical issue numbering continuity.";

    sb.AppendLine(
        $"\"{summary}\",\"Task\",\"Done\",\"Historical\",\"{description}\"");
}

string fileName = $"{projectKey}-jira-placeholders.csv";

File.WriteAllText(fileName, sb.ToString());

Console.WriteLine($"Generated {maxIssueNumber.Value} placeholder issues.");
Console.WriteLine($"Output: {fileName}");

return;

static void ExitWithUsage(string error)
{
    Console.Error.WriteLine($"Error: {error}");
    Console.Error.WriteLine();

    Console.Error.WriteLine("Required arguments:");
    Console.Error.WriteLine("  -n <number>    Highest issue number to generate");
    Console.Error.WriteLine("  -c <code>      Jira project code/key");
    Console.Error.WriteLine();

    Console.Error.WriteLine("Example:");
    Console.Error.WriteLine("  dotnet run -- -n 150 -c TWC");

    Environment.Exit(1);
}
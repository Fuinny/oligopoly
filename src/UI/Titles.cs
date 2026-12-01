namespace Oligopoly.UI;

internal static class Titles
{
    private static readonly string[] Subtitles = [
            "Sample subtitle 1",
            "Sample subtitle 2",
            "A slightly longer sample subtitle 3"
    ];

    private static string GenerateRandomSubtitle(int lineWidth)
    {
        string subtitle = Subtitles[Random.Shared.Next(Subtitles.Length)];

        string result = subtitle.PadLeft(
            (lineWidth + subtitle.Length) / 2
        );

        return result.PadRight(lineWidth);
    }

    internal static string[] MainTitle { get; } =
    [
        " ██████╗ ██╗     ██╗ ██████╗  ██████╗ ██████╗  ██████╗ ██╗  ██╗   ██╗",
        "██╔═══██╗██║     ██║██╔════╝ ██╔═══██╗██╔══██╗██╔═══██╗██║  ╚██╗ ██╔╝",
        "██║   ██║██║     ██║██║  ███╗██║   ██║██████╔╝██║   ██║██║   ╚████╔╝ ",
        "██║   ██║██║     ██║██║   ██║██║   ██║██╔═══╝ ██║   ██║██║    ╚██╔╝  ",
        "╚██████╔╝███████╗██║╚██████╔╝╚██████╔╝██║     ╚██████╔╝███████╗██║   ",
        " ╚═════╝ ╚══════╝╚═╝ ╚═════╝  ╚═════╝ ╚═╝      ╚═════╝ ╚══════╝╚═╝   ",
        GenerateRandomSubtitle(71),
        new string(' ', 71)
    ];
}

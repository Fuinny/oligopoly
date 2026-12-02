namespace Oligopoly.UI;

internal static class Titles
{
    private static readonly string[] Subtitles = [
            "Thank you for playing!",
            "Welcome to the game!",
            "Oh hey, this is my favorite player!",
            "All events are fictional, I swear!",
            "The board can eat my bankrupt...",
            "Last guy lost everything. Tragic... but informative or so I'm told."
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

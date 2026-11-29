using Oligopoly.UI;

namespace Oligopoly.Core;

internal static class Engine
{
    internal enum GameState
    {
        MainMenu,
        Exit
    }

    private static int s_lastMainMenuSelected = 0;
    private static GameState s_currentGameState = GameState.MainMenu;

    internal static void Run()
    {
        while (s_currentGameState != GameState.Exit)
        {
            s_currentGameState = s_currentGameState switch
            {
                GameState.MainMenu => HandleMainMenu(),
                _ => GameState.Exit
            };
        }
    }

    private static GameState HandleMainMenu()
    {
        SelectionMenu mainMenu = new(Titles.MainTitle,
            new("Play"),
            new("Load"),
            new("Settings"),
            new("About Game"),
            new("Exit")
        )
        {
            SelectedIndex = s_lastMainMenuSelected
        };

        s_lastMainMenuSelected = mainMenu.Run();

        return s_lastMainMenuSelected switch
        {
            0 => GameState.MainMenu,
            1 => GameState.MainMenu,
            2 => GameState.MainMenu,
            3 => GameState.MainMenu,
            _ => GameState.Exit
        };
    }
}

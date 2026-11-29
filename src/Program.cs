using Oligopoly.Core;
using Oligopoly.UI;

try
{
    Terminal.Setup();

    Engine.Run();
}
finally
{
    Terminal.Reset();
}

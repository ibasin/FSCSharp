using System.Numerics;
using FSCSharp;
using Raylib_cs;

namespace BlastyBird;

public class BlastyBirdGame : Game<BlastyBirdGame>
{
    #region Constructors
    public BlastyBirdGame() : base("Blasty Bird", 1150, 750, Color.SkyBlue)
    {
        var location = new Vector2(WindowWidth * 0.1f, WindowHeight / 2f);
        
        Bird = new Bird(location);
        GameObjects.Add(Bird);

        Ground = new Ground();
        GameObjects.Add(Ground);
    }
    #endregion

    #region Properties
    public Bird Bird { get; }    
    public Ground Ground { get; }    
    #endregion
}

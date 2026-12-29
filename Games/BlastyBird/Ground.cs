using FSCSharp;
using Raylib_cs;

namespace BlastyBird;

public class Ground : VisibleGameObject
{
    #region Constructors
    public Ground()
    {
        GroundY = (int)MathF.Round(BlastyBirdGame.Current.WindowHeight * 0.95f);
    }
    #endregion
    
    #region Overrides
    public override void Update(float delta)
    {
        //do nothing
    }
    public override void Draw(float delta)
    {
        Raylib.DrawRectangle(0, GroundY, BlastyBirdGame.Current.WindowWidth, (int)(BlastyBirdGame.Current.WindowHeight * 0.2f), Color.DarkGreen);
    }
    #endregion

    #region Properties
    public int GroundY { get; }
    #endregion
}
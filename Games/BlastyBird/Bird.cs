using FSCSharp;
using Raylib_cs;
using System.Data.Common;
using System.Numerics;

namespace BlastyBird;

public class Bird : VisibleGameObject
{
    #region Constructor
    public Bird(Vector2 location)
    {
        Location = location;

        var tilesTexture = Raylib.LoadTexture("Resources/bird-tiles.png");
        
        var frames = new List<Vector2>();
        for (var y = 118; y <= 290; y += 168)
        {
            for (var x = 105; x <= 520; x += 201)
            {
                frames.Add(new Vector2(x, y));
            }
        }
        var size = new Vector2(176, 168);

        Body = new AnimatedTilesSprite(tilesTexture, frames.ToArray(), size, 0.1f, 0.5f);
        Body.StartAnimation(true);
    }
    #endregion

    #region Overrides
    public override void Update(float delta)
    {
        YVelocity += 15;
        if (Game.KeyboardManager.IsKeyPressed(KeyboardKey.Space)) YVelocity = -500;
        
        Location = Location.Move(Go.Down, YVelocity * delta);
    }
    public override void Draw(float delta)
    {
        //Body.DrawAllTiles();
        Body.DrawAnimation(Location, delta);
    }
    #endregion

    #region Properties
    public Vector2 Location { get; set; }
    public AnimatedTilesSprite Body { get; set; }

    public float YVelocity { get; set; }
    #endregion
}

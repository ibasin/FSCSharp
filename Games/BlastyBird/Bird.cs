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

        var deadTexture = Raylib.LoadTexture("Resources/dead-bird.png");
        DeadBody = new Sprite(deadTexture, 0.075f);
    }
    #endregion

    #region Overrides
    public override void Update(float delta)
    {
        YVelocity += 15;
        if (Game.KeyboardManager.IsKeyPressed(KeyboardKey.Space)) 
        {
            YVelocity = -500;
            BlastyBirdGame.Current.PlaySound("Resources/swoosh.wav");
        }
        if (!IsInGameOverMode) Location = Location.Move(Go.Down, YVelocity * delta);

        var bottomOfTheBirdY = Location.Y + Body.Size.Y / 2;
        if (!IsInGameOverMode && bottomOfTheBirdY > BlastyBirdGame.Current.Ground.GroundY)
        {
            IsInGameOverMode = true;
            BlastyBirdGame.Current.PlaySound("Resources/crash.wav");
            throw new GameOverException("You crashed and died!", 0.65f);
        }
    }
    public override void Draw(float delta)
    {
        //Body.DrawAllTiles();
        if (IsInGameOverMode) DeadBody.Draw(Location);
        else Body.DrawAnimation(Location, delta);
    }
    #endregion

    #region Properties
    public Vector2 Location { get; set; }
    public AnimatedTilesSprite Body { get; set; }
    public Sprite DeadBody { get; set; }

    public float YVelocity { get; set; }
    public bool IsInGameOverMode { get; set;}
    #endregion
}

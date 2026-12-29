using System.Numerics;
using PingPong.Api;
using PingPong.Api.ApiClient;
using PingPong.Api.ApiServer;
using Raylib_cs;

namespace PingPong;

public class LeftPaddleRemoteComputer : LeftPaddle, IComputerPaddle
{
    #region Constrcutors
    public LeftPaddleRemoteComputer(Vector2 location, Color color) : base(location, color) { }
    #endregion

    #region Overrides
    public override void Update(float delta)
    {
        //Do nothing, this paddle is updated by the web server
    }
    //public override void PostUpdate(float delta)
    //{
    //    if (!HasToken)
    //    {
    //        var webApiDataContext = new PingPongWebApiDataContext();
    //        _ = webApiDataContext.TokenAsync(new TokenInput
    //        {
    //            BallLocation = PingPongGame.Current.Ball.Location.ToVector2AsClass(),
    //            BallVelocity = PingPongGame.Current.Ball.Velocity.ToVector2AsClass(),
    //            PaddleLocation = PingPongGame.Current.RightPaddle.Location.ToVector2AsClass(),
    //        });
    //        HasToken = true;
    //    }
    //}
    #endregion

    //#region Properties
    //public bool HasToken { get; set; }
    //#endregion
}
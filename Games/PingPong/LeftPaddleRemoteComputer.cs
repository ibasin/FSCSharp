using System.Numerics;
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
        //Do nothing, this paddle is updated by the Communicator
    }
    #endregion
}
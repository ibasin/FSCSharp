using Supermodel.Client.CodeGen;
using Supermodel.Presentation.WebMonk.Controllers.Api;
using static PingPong.Ball;

namespace PingPong.Api.ApiServer;

[ExcludeFromApiClient]
public class TokenInput
{
    public Serving BallServingState { get; set; }

    public Vector2AsClass BallLocation { get; set; } = null!;
    public Vector2AsClass BallVelocity { get; set; } = null!;

    public Vector2AsClass PaddleLocation { get; set; } = null!;
}

[ExcludeFromApiClient]
public class TokenOutput;

public class TokenApiController : CommandApiController<TokenInput, TokenOutput>
{
    protected override Task<TokenOutput> ExecuteAsync(TokenInput input)
    {
        // ReSharper disable once ConditionalAccessQualifierIsNonNullableAccordingToAPIContract
        PingPongGame.Current?.Communicator?.ProcessRemoteUpdate(input);

        return Task.FromResult(new TokenOutput());
    }
}

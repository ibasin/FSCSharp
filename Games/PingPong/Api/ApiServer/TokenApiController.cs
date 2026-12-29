using Supermodel.Presentation.WebMonk.Controllers.Api;

namespace PingPong.Api.ApiServer;

public class TokenInput
{
    public Vector2AsClass BallLocation { get; set; } = null!;
    public Vector2AsClass BallVelocity { get; set; } = null!;

    public Vector2AsClass PaddleLocation { get; set; } = null!;
}

public class TokenOutput;

public class TokenApiController : CommandApiController<TokenInput, TokenOutput>
{
    protected override Task<TokenOutput> ExecuteAsync(TokenInput input)
    {
        // ReSharper disable once ConditionalAccessQualifierIsNonNullableAccordingToAPIContract
        PingPongGame.Current?.Communicator?.ProcessUpdate(input);

        return Task.FromResult(new TokenOutput());
    }
}

using CardVerificator.Api.Services;
using CardVerificator.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CardVerificator.Api.Controllers;

/// <summary>Endpoints for card verification.</summary>
[ApiController]
[Route("cards")]
[Authorize]
[EnableRateLimiting("tokenBucket")]
public class CardsController : ControllerBase
{
    private readonly CardService _cardService;

    /// <summary>Initializes a new instance of <see cref="CardsController"/>.</summary>
    public CardsController(CardService cardService)
        => _cardService = cardService;

    /// <summary>Returns validity and state of a card.</summary>
    /// <param name="request">Card number (8–20 digits).</param>
    /// <param name="cancellationToken"></param>
    [HttpGet("{CardNumber}")]
    [ProducesResponseType(typeof(CardInfoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CardInfoResponse>> GetCardInfo([FromRoute] CardInfoRequest request, CancellationToken cancellationToken)
    {
        if (!request.CardNumber.All(char.IsDigit))
            return BadRequest("Card number must contain digits only.");

        var result = await _cardService.GetCardInfo(request.CardNumber, cancellationToken);
        return Ok(result);
    }
}

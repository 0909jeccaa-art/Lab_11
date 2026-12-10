using Microsoft.AspNetCore.Mvc;
using OnlineLibrary.Application.DTOs;
using OnlineLibrary.Application.Interfaces;

namespace OnlineLibrary.API.Controllers;

/// <summary>
/// REST API контролер для управління підписками користувачів.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class SubscriptionsController : ControllerBase
{
    private readonly ISubscriptionService _subscriptionService;

    public SubscriptionsController(ISubscriptionService subscriptionService)
    {
        _subscriptionService = subscriptionService;
    }

    [HttpGet("user/{userId:int}")]
    public async Task<IActionResult> GetUserSubscriptions(int userId)
    {
        var subscriptions = await _subscriptionService.GetUserSubscriptionsAsync(userId);
        return Ok(subscriptions);
    }

    [HttpGet("user/{userId:int}/active")]
    public async Task<IActionResult> GetActiveSubscription(int userId)
    {
        var subscription = await _subscriptionService.GetActiveSubscriptionAsync(userId);
        return subscription is null
            ? NotFound(new { Message = "Активної підписки для користувача не знайдено." })
            : Ok(subscription);
    }

    [HttpPost]
    public async Task<IActionResult> Subscribe([FromBody] CreateSubscriptionDto dto)
    {
        try
        {
            var created = await _subscriptionService.SubscribeAsync(dto);
            return CreatedAtAction(nameof(GetActiveSubscription), new { userId = created.UserId }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Cancel(int id)
    {
        var cancelled = await _subscriptionService.CancelSubscriptionAsync(id);
        return cancelled
            ? NoContent()
            : NotFound(new { Message = "Активну підписку не знайдено або вже скасовано." });
    }
}

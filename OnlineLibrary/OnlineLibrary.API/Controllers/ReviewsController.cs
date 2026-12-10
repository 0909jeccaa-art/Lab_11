using Microsoft.AspNetCore.Mvc;
using OnlineLibrary.Application.DTOs;
using OnlineLibrary.Application.Interfaces;

namespace OnlineLibrary.API.Controllers;

/// <summary>
/// REST API контролер для відгуків, рейтингів та обговорень літератури.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly IDiscussionService _discussionService;

    public ReviewsController(IDiscussionService discussionService)
    {
        _discussionService = discussionService;
    }

    [HttpGet("book/{bookId:int}")]
    public async Task<IActionResult> GetByBook(int bookId)
    {
        var reviews = await _discussionService.GetBookDiscussionAsync(bookId);
        var averageRating = await _discussionService.GetAverageRatingAsync(bookId);
        return Ok(new { BookId = bookId, AverageRating = averageRating, Reviews = reviews });
    }

    [HttpPost]
    public async Task<IActionResult> AddReview([FromBody] CreateReviewDto dto)
    {
        try
        {
            var created = await _discussionService.AddReviewOrReplyAsync(dto);
            return CreatedAtAction(nameof(GetByBook), new { bookId = created.BookId }, created);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { Error = ex.Message });
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _discussionService.DeleteReviewAsync(id);
        return deleted ? NoContent() : NotFound(new { Message = "Коментар не знайдено." });
    }
}

using Microsoft.AspNetCore.Mvc;
using OnlineLibrary.Application.DTOs;
using OnlineLibrary.Application.Interfaces;

namespace OnlineLibrary.API.Controllers;

/// <summary>
/// REST API контролер для управління електронними книгами та процесом читання.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search)
    {
        var books = string.IsNullOrWhiteSpace(search)
            ? await _bookService.GetAllBooksAsync()
            : await _bookService.SearchBooksAsync(search);

        return Ok(books);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var book = await _bookService.GetBookByIdAsync(id);
        return book is null ? NotFound(new { Message = "Книгу не знайдено." }) : Ok(book);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookDto dto)
    {
        try
        {
            var created = await _bookService.AddBookAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateBookDto dto)
    {
        try
        {
            var updated = await _bookService.UpdateBookAsync(id, dto);
            return updated ? NoContent() : NotFound(new { Message = "Книгу не знайдено." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _bookService.DeleteBookAsync(id);
        return deleted ? NoContent() : NotFound(new { Message = "Книгу не знайдено." });
    }

    [HttpGet("{id:int}/read")]
    public async Task<IActionResult> RequestReadAccess(int id, [FromQuery] int userId)
    {
        var result = await _bookService.RequestBookReadingAsync(userId, id);
        if (!result.HasAccess)
            return StatusCode(StatusCodes.Status403Forbidden, result);

        return Ok(result);
    }

    [HttpPut("{id:int}/progress")]
    public async Task<IActionResult> UpdateProgress(int id, [FromBody] UpdateReadingProgressDto dto)
    {
        if (id != dto.BookId)
            return BadRequest(new { Error = "Ідентифікатор книги в маршруті не збігається з тілом запиту." });

        try
        {
            var completionPercentage = await _bookService.UpdateReadingProgressAsync(dto);
            return Ok(new { dto.BookId, dto.UserId, dto.CurrentPage, CompletionPercentage = completionPercentage });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { Error = ex.Message });
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }
}

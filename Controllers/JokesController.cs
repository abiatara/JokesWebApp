using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JokesWebApp.Data;
using JokesWebApp.Models;

namespace JokesWebApp.Controllers;

public class JokesController : Controller
{
    private readonly ApplicationDbContext _context;

    public JokesController(ApplicationDbContext context)
    {
        _context = context;
    }
    [Authorize]
    public async Task<IActionResult> Index()
    {
        return View(await _context.Joke.Include(j => j.Comments).ToListAsync());
    }

    [Authorize]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var joke = await _context.Joke
            .Include(j => j.Comments)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (joke == null) return NotFound();

        return View(joke);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Like(int id, string? returnUrl)
    {
        var joke = await _context.Joke.FindAsync(id);
        if (joke == null) return NotFound();

        joke.Likes += 1;
        await _context.SaveChangesAsync();

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Dislike(int id, string? returnUrl)
    {
        var joke = await _context.Joke.FindAsync(id);
        if (joke == null) return NotFound();

        if (joke.Dislikes < int.MaxValue) joke.Dislikes += 1;
        await _context.SaveChangesAsync();

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> AddComment(int jokeId, string commentText)
    {
        if (string.IsNullOrWhiteSpace(commentText))
        {
            ModelState.AddModelError("commentText", "Comment text is required.");
            return RedirectToAction(nameof(Details), new { id = jokeId });
        }

        var joke = await _context.Joke.FindAsync(jokeId);
        if (joke == null) return NotFound();

        var comment = new JokeComment
        {
            JokeId = jokeId,
            Text = commentText.Trim(),
            CreatedAt = DateTime.UtcNow,
            UserId = User.FindFirst("sub")?.Value ?? User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value ?? string.Empty,
            UserName = User.Identity?.Name ?? "Anonymous"
        };

        _context.JokeComment.Add(comment);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = jokeId });
    }

    [Authorize]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Create([Bind("Id,JokesQuestion,JokesAnswer")] Joke joke)
    {
        if (ModelState.IsValid)
        {
            _context.Add(joke);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(joke);
    }

    [Authorize]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var joke = await _context.Joke.FindAsync(id);
        if (joke == null) return NotFound();
        return View(joke);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Edit(int id, [Bind("Id,JokesQuestion,JokesAnswer")] Joke joke)
    {
        if (id != joke.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(joke);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!JokeExists(joke.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(joke);
    }

    [Authorize]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var joke = await _context.Joke.FirstOrDefaultAsync(m => m.Id == id);
        if (joke == null) return NotFound();

        return View(joke);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var joke = await _context.Joke.FindAsync(id);
        if (joke != null)
        {
            _context.Joke.Remove(joke);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    public IActionResult ShowSearchForm()
    {
        return View();
    }

    [Authorize]
    public async Task<IActionResult> ShowSearchResults(string SearchPhrase)
    {
        var results = string.IsNullOrWhiteSpace(SearchPhrase)
            ? await _context.Joke.ToListAsync()
            : await _context.Joke
                .Where(j => j.JokesQuestion.Contains(SearchPhrase) || j.JokesAnswer.Contains(SearchPhrase))
                .ToListAsync();

        ViewData["SearchPhrase"] = SearchPhrase;
        return View(results);
    }

    private bool JokeExists(int id)
    {
        return _context.Joke.Any(e => e.Id == id);
    }
}

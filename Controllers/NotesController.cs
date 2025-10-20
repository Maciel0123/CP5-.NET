using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeScribe.Api.Models;

namespace SafeScribe.Api.Controllers;

[ApiController]
[Route("api/notes")]
public class NotesController : ControllerBase
{
    private static readonly List<NoteDto> _notes = new()
    {
        new(Guid.NewGuid(), "Welcome", "Primeira nota visível para usuários autenticados.")
    };

    // Qualquer usuário autenticado pode listar
    [HttpGet]
    [Authorize]
    public ActionResult<IEnumerable<NoteDto>> GetAll() => Ok(_notes);

    // Apenas Editor e Admin podem criar
    [HttpPost]
    [Authorize(Policy = "CanWrite")]
    public ActionResult<NoteDto> Create(NoteDto input)
    {
        var note = new NoteDto(Guid.NewGuid(), input.Title, input.Content);
        _notes.Add(note);
        return CreatedAtAction(nameof(GetById), new { id = note.Id }, note);
    }

    // Apenas autenticado
    [HttpGet("{id:guid}")]
    [Authorize]
    public ActionResult<NoteDto> GetById(Guid id)
    {
        var note = _notes.FirstOrDefault(n => n.Id == id);
        return note is null ? NotFound() : Ok(note);
    }

    // Apenas Admin pode apagar
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(Guid id)
    {
        var removed = _notes.RemoveAll(n => n.Id == id);
        return removed == 0 ? NotFound() : NoContent();
    }
}

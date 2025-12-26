
using BusinessLogicLayer.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ModelLayer.DTOs;
using ModelLayer.Entities;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CollaboratorController : ControllerBase
{
    private readonly ICollaboratorService _collaboratorService;

    public CollaboratorController(ICollaboratorService collaboratorService)
    {
        _collaboratorService = collaboratorService;
    }

    // POST /api/collaborator  (body: { noteId, email })
    /// <summary>
    /// Adds a collaborator to the specified note using the provided email address.
    /// </summary>
    /// <remarks>This action requires authentication. The collaborator will be associated with the note
    /// identified by the provided note ID. If the collaborator already exists for the note or the note does not exist,
    /// the request will fail.</remarks>
    /// <param name="request">An object containing the note identifier and the email address of the collaborator to add. The note must exist,
    /// and the email must not already be associated with an existing collaborator for the note.</param>
    /// <returns>An ActionResult containing the newly created Collaborator if successful; otherwise, a BadRequest result if the
    /// note is not found or the collaborator already exists.</returns>
    [HttpPost]
    public async Task<ActionResult<Collaborator>> AddCollaborator([FromBody] AddCollaboratorRequest request)
    {
        var userId = GetUserId();

        var collaborator = await _collaboratorService.AddCollaboratorAsync(
            request.NoteId, request.Email, userId);

        if (collaborator == null)
            return BadRequest("Note not found or collaborator already exists");

        return CreatedAtAction(nameof(GetCollaborators),
            new { noteId = request.NoteId }, collaborator);
    }

    // GET /api/collaborator/{noteId}
    /// <summary>
    /// Retrieves the list of collaborators associated with the specified note.
    /// </summary>
    /// <remarks>Only collaborators accessible to the current user are returned. The caller must have
    /// permission to view the specified note.</remarks>
    /// <param name="noteId">The unique identifier of the note for which to retrieve collaborators.</param>
    /// <returns>An <see cref="ActionResult{T}"/> containing a collection of <see cref="Collaborator"/> objects for the specified
    /// note. Returns an empty collection if the note has no collaborators.</returns>
    [HttpGet("{noteId}")]
    public async Task<ActionResult<IEnumerable<Collaborator>>> GetCollaborators(int noteId)
    {
        var userId = GetUserId();

        var collaborators = await _collaboratorService.GetCollaboratorsAsync(noteId, userId);

        return Ok(collaborators);
    }

    // DELETE /api/collaborator/{collaboratorId}
    /// <summary>
    /// Removes the specified collaborator from the current user's account.
    /// </summary>
    /// <param name="collaboratorId">The unique identifier of the collaborator to remove. Must be a valid collaborator ID associated with the current
    /// user.</param>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the operation. Returns <see cref="NoContentResult"/> if
    /// the collaborator was successfully removed; otherwise, returns <see cref="NotFoundResult"/> if the collaborator
    /// does not exist for the current user.</returns>
    [HttpDelete("{collaboratorId:int}")]
    public async Task<IActionResult> RemoveCollaborator(int collaboratorId)
    {
        var userId = GetUserId();

        var success = await _collaboratorService.RemoveCollaboratorAsync(collaboratorId, userId);

        if (!success)
            return NotFound("Collaborator not found for this user");

        return NoContent();
    }

    // DELETE /api/collaborator/by-email/{noteId}/{email}
    /// <summary>
    /// Removes a collaborator from the specified note using the collaborator's email address.
    /// </summary>
    /// <remarks>This action requires the caller to be authorized to modify the specified note. The operation
    /// is idempotent; attempting to remove a non-existent collaborator will result in a Not Found response.</remarks>
    /// <param name="noteId">The unique identifier of the note from which the collaborator will be removed.</param>
    /// <param name="email">The email address of the collaborator to remove from the note. Cannot be null or empty.</param>
    /// <returns>An HTTP 204 No Content response if the collaborator was successfully removed; otherwise, an HTTP 404 Not Found
    /// response if no collaborator matching the specified note and email was found.</returns>
    [HttpDelete("by-email/{noteId:int}/{email}")]
    public async Task<IActionResult> RemoveCollaboratorByEmail(int noteId, string email)
    {
        var userId = GetUserId();

        var success = await _collaboratorService.RemoveCollaboratorByEmailAsync(
            noteId, email, userId);

        if (!success)
            return NotFound("Collaborator not found for this note and email");

        return NoContent();
    }

    // GET /api/collaborator/shared-notes
    /// <summary>
    /// Retrieves the collection of notes that have been shared with the current user.
    /// </summary>
    /// <remarks>This endpoint requires authentication. The returned notes are those explicitly shared with
    /// the authenticated user by other collaborators.</remarks>
    /// <returns>An <see cref="ActionResult{T}"/> containing an enumerable collection of <see cref="Note"/> objects shared with
    /// the user. Returns an empty collection if no notes are shared.</returns>
    [HttpGet("shared-notes")]
    public async Task<ActionResult<IEnumerable<Note>>> GetSharedNotes()
    {
        var userId = GetUserId();

        var notes = await _collaboratorService.GetSharedNotesAsync(userId);

        return Ok(notes);
    }

    private int GetUserId()
    {
        // adjust claim type based on your JWT
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                          ?? User.FindFirst("userId")?.Value;

        return int.Parse(userIdClaim ?? "0");
    }
}

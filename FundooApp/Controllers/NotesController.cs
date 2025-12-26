using BusinessLogicLayer.Interface;
using BusinessLogicLayer.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ModelLayer.DTOs.NotesDto;
using System.Security.Claims;
using System.Threading.Tasks;

namespace FundooApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class NotesController : ControllerBase
    {
        private readonly INotesService _noteService;

        public NotesController(INotesService noteService)
        {
            _noteService = noteService;
        }

        // GET: api/notes - Admin only (all notes)
        /// <summary>
        /// Gets all notes for the current user.
        /// </summary>
        /// <returns>List of notes.</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<NoteResponse>>> GetAllNotes()
        {
            var notes = await _noteService.GetAllNotes();   // IMPORTANT
            return Ok(notes);
        }


        //// GET: api/notes/user/{userId}
        //[HttpGet("notes")]
        //public ActionResult<IEnumerable<NoteResponse>> GetUserNotes()
        //{
        //    var userIdClaim = User.FindFirst(ClaimTypes.Sid)?.Value;
        //    if (userIdClaim == null || !int.TryParse(userIdClaim, out int userId))
        //    {
        //        return Unauthorized("Invalid user token");
        //    }

        //    var notes = _noteService.GetUserNotes(userId);
        //    return Ok(notes);
        //}

        // GET: api/notes/{noteId}/user/{userId}
        /// <summary>
        /// get note by id
        /// </summary>
        /// <param name="noteId"></param>
        /// <returns></returns>
        [HttpGet("{noteId}")]
        public ActionResult<NoteResponse> GetNoteById(int noteId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.Sid)?.Value;
            if (userIdClaim == null || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("Invalid user token");
            }

            var note = _noteService.GetNoteById(noteId, userId);
            if (note == null) return NotFound();
            return Ok(note);
        }

        // POST: api/notes
        /// <summary>
        /// Creates a new note for the authenticated user.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<NoteResponse>> CreateNote([FromBody] CreateNoteRequest request)
        {
            // Method 2: Direct from Controller.User (SIMPLEST)
            // Option 2: One-liner with null check
            var userIdClaim = User.FindFirst(ClaimTypes.Sid)?.Value;
            if (userIdClaim == null || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("Invalid user token");
            }

            var note = await _noteService.CreateNote(request, userId);
            return CreatedAtAction(nameof(GetNoteById), new { noteId = note.NotesId, userId }, note);
        }

        // PUT: api/notes/{noteId}/user/{userId}
        /// <summary>
        /// Update the Note by the Id
        /// </summary>
        [HttpPut("{noteId}")]
        public ActionResult<NoteResponse> UpdateNote(int noteId, [FromBody] UpdateNoteRequest request)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.Sid)?.Value;
            if (userIdClaim == null || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("Invalid user token");
            }

            var note = _noteService.UpdateNote(noteId, request, userId);
            if (note == null) return NotFound();
            return Ok(note);
        }

        // DELETE: api/notes/{noteId}/user/{userId}
        /// <summary>
        /// Delete Note by the Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.Sid)?.Value;
            if (userIdClaim == null || !int.TryParse(userIdClaim, out int userId))
                return Unauthorized("Invalid user token");

            bool deleted = _noteService.DeleteNote(id, userId); // bool or similar

            if (!deleted)
                return NotFound();

            return NoContent();
        }


        // POST: api/notes/{noteId}/user/{userId}/archive
        /// <summary>
        /// Archives the specified note for the authenticated user.
        /// </summary>
        [HttpPost("{noteId}/archive")]
        public IActionResult ArchiveNote(int noteId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.Sid)?.Value;
            if (userIdClaim == null || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("Invalid user token");
            }

            var result = _noteService.ArchiveNote(noteId, userId);
            if (!result) return NotFound();
            return Ok(new { message = "Note archived successfully" });
        }

        // POST: api/notes/{noteId}/user/{userId}/unarchive
        /// <summary>
        /// Unarchives the specified note for the currently authenticated user.
        /// </summary>
        [HttpPost("{noteId}/unarchive")]
        public IActionResult UnarchiveNote(int noteId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.Sid)?.Value;
            if (userIdClaim == null || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("Invalid user token");
            }

            var result = _noteService.UnarchiveNote(noteId, userId);
            if (!result) return NotFound();
            return Ok(new { message = "Note unarchived successfully" });
        }

        // POST: api/notes/{noteId}/user/{userId}/pin
        /// <summary>
        /// Toggles the pinned status of the specified note for the currently authenticated user.
        /// </summary>
        /// <remarks>The user must be authenticated to toggle the pin status. The operation is performed
        /// for the user associated with the current authentication context.</remarks>
        /// <param name="noteId">The unique identifier of the note to pin or unpin.</param>
        /// <returns>An HTTP 200 response if the pin status was toggled successfully; HTTP 401 if the user is not authenticated;
        /// or HTTP 404 if the note does not exist.</returns>
        [HttpPost("{noteId}/pin")]
        public IActionResult TogglePinNote(int noteId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.Sid)?.Value;
            if (userIdClaim == null || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("Invalid user token");
            }

            var result = _noteService.TogglePinNote(noteId, userId);
            if (!result) return NotFound();
            return Ok(new { message = "Pin status toggled successfully" });
        }
    }
}

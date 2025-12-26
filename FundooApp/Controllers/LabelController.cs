using BusinessLogicLayer.Interface;
using BusinessLogicLayer.Service;
using Data_Access_Layer.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ModelLayer.Entities;
using System.Security.Claims;

namespace FundooApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LabelController : ControllerBase
    {
        private readonly ILabelService _labelService;
        private readonly IMailService _mailService;
        private readonly IUserRepository _userRepository;

        public LabelController(ILabelService labelService, IMailService mailService, IUserRepository userRepository)
        {
            _labelService = labelService;
            _mailService = mailService;
            _userRepository = userRepository;
        }

        /// <summary>
        /// Create a Label
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<Label>> CreateLabel(string name)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.Sid)?.Value;
            if (userIdClaim == null || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("Invalid user token");
            }

            var label = await _labelService.CreateLabel(name, userId);
            return CreatedAtAction(nameof(GetLabel), new { id = label.LabelId }, label);
        }

        /// <summary>
        /// Get all the  Labels
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Label>>> GetLabels()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.Sid)?.Value;
            if (userIdClaim == null || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("Invalid user token");
            }

            var labels = await _labelService.GetLabels(userId);
            return Ok(labels);
        }

        /// <summary>
        /// Get a Label by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<Label>> GetLabel(int id)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.Sid)?.Value;
            if (userIdClaim == null || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("Invalid user token");
            }

            var labels = await _labelService.GetLabels(userId);
            var label = labels.FirstOrDefault(l => l.LabelId == id);

            if (label == null)
                return NotFound();

            return Ok(label);
        }


        /// <summary>
        /// Updates the label associated with the specified note for the current user.  
        /// </summary>
        /// <param name="noteId">The unique identifier of the note whose label is to be updated.</param>
        /// <param name="label">The new label to assign to the note. Cannot be null.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation. Returns <see cref="OkResult"/> if the
        /// label was updated successfully; <see cref="NotFoundResult"/> if the note does not exist; or <see
        /// cref="UnauthorizedResult"/> if the user is not authenticated.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLabel(int noteId, string label)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.Sid)?.Value;
            if (userIdClaim == null || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("Invalid user token");
            }

            var success = await _labelService.UpdateLabel(noteId, label , userId);

            if (!success)
                return NotFound();

            return Ok("Updated successfully.");
        }

        /// <summary>
        /// Deletes the label with the specified identifier for the authenticated user.
        /// </summary>
        /// <param name="id">The unique identifier of the label to delete.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the delete operation. Returns <see cref="OkResult"/>
        /// if the label was deleted successfully, <see cref="NotFoundResult"/> if the label does not exist, or <see
        /// cref="UnauthorizedResult"/> if the user is not authenticated.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLabel(int id)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.Sid)?.Value;
            if (userIdClaim == null || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("Invalid user token");
            }

            var success = await _labelService.DeleteLabel(id, userId);

            if (!success)
                return NotFound();

            return Ok("Label Delted successfully.");
        }

        /// <summary> 
        ///   Add LAbel TO Note
        /// </summary>
        /// <param name="labelId"></param>
        /// <param name="noteId"></param>
        /// <returns></returns>
        [HttpPost("{labelId}/notes/{noteId}")]
        public async Task<IActionResult> AddLabelToNote(int labelId, int noteId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.Sid)?.Value;
            if (userIdClaim == null || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("Invalid user token");
            }

            var success = await _labelService.AddLabelToNote(labelId, noteId, userId);

            if (!success)
                return BadRequest("Label or note not found, or already linked");
            else
            {
                var user = _userRepository.GetUserById(userId);
                _mailService.Send(user.Email, "Label Added to Note", $"Label with ID {labelId} has been successfully added to your note {noteId}.");
            }
                

                return Ok();
        }

        /// <summary>
        /// Removes the association between a label and a note for the authenticated user.
        /// </summary>
        /// <remarks>Sends an email notification to the user when the label is successfully removed from
        /// the note. This action requires the user to be authenticated.</remarks>
        /// <param name="labelId">The unique identifier of the label to be removed from the note.</param>
        /// <param name="noteId">The unique identifier of the note from which the label will be removed.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation. Returns <see
        /// cref="UnauthorizedResult"/> if the user is not authenticated, <see cref="NotFoundResult"/> if the label-note
        /// link does not exist, or <see cref="NoContentResult"/> if the association is successfully removed.</returns>
        [HttpDelete("{labelId}/notes/{noteId}")]
        public async Task<IActionResult> RemoveLabelFromNote(int labelId, int noteId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.Sid)?.Value;
            if (userIdClaim == null || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("Invalid user token");
            }

            var success = await _labelService.RemoveLabelFromNote(labelId, noteId, userId);

            if (!success)
                return NotFound("Link not found");
            else
            {
                var user = _userRepository.GetUserById(userId);
                _mailService.Send(user.Email, "Label Removed to Note",$"Label with ID {labelId} has been successfully added to your note {noteId}.");
            }

            return NoContent();
        }

        /// <summary>
        /// Retrieves all notes associated with the specified label for the authenticated user.
        /// </summary>
        /// <param name="labelId">The unique identifier of the label whose notes are to be retrieved.</param>
        /// <returns>An <see cref="ActionResult{T}"/> containing a collection of notes linked to the specified label. Returns
        /// <see langword="Unauthorized"/> if the user is not authenticated.</returns>
        [HttpGet("{labelId}/notes")]
        public async Task<ActionResult<IEnumerable<Note>>> GetNotesByLabel(int labelId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.Sid)?.Value;
            if (userIdClaim == null || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("Invalid user token");
            }

            var notes = await _labelService.GetNotesByLabel(labelId, userId);
            return Ok(notes);
        }

        
    }
}

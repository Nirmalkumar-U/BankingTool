using FinPilot.Api.Domain;
using FinPilot.Api.Service;
using FinPilot.Library.Dto.BaseDto;
using FinPilot.Library.Dto.RequestDto.Note;
using FinPilot.Library.Dto.Response;
using FinPilot.Library.Dto.ResponseDto;
using FinPilot.Library.Helper;
using Microsoft.AspNetCore.Mvc;

namespace FinPilot.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class NoteController(
        INoteDomain noteDomain,
        IRequestValidationService requestValidationService,
        ILogger<NoteController> logger) : ControllerBase
    {
        private readonly INoteDomain _noteDomain = noteDomain;
        private readonly IRequestValidationService _requestValidationService = requestValidationService;
        private readonly ILogger<NoteController> _logger = logger;

        [HttpGet]
        [ProducesResponseType<ResponseDto<List<NoteDto>>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAllNotes(CancellationToken cancellationToken)
        {
            try
            {
                var response = await _noteDomain.GetAllNotes(cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<List<NoteDto>>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<List<NoteDto>>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(GetAllNotes));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(GetAllNotes) }]
                });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<int?>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SaveNote([FromBody] SaveNoteRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(SaveNote));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _noteDomain.SaveNote(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<int?>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<int?>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(SaveNote));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(SaveNote) }]
                });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteNote([FromBody] DeleteNoteRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(DeleteNote));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _noteDomain.DeleteNote(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(DeleteNote));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(DeleteNote) }]
                });
            }
        }
    }
}

using FinPilot.Api.Domain;
using FinPilot.Api.Service;
using FinPilot.Library.Dto.BaseDto;
using FinPilot.Library.Dto.RequestDto.BudgetPlanner;
using FinPilot.Library.Dto.Response;
using FinPilot.Library.Dto.ResponseDto;
using FinPilot.Library.Helper;
using Microsoft.AspNetCore.Mvc;

namespace FinPilot.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class BudgetPlannerController(
        IBudgetPlannerDomain budgetPlannerDomain,
        IRequestValidationService requestValidationService,
        ILogger<BudgetPlannerController> logger) : ControllerBase
    {
        private readonly IBudgetPlannerDomain _budgetPlannerDomain = budgetPlannerDomain;
        private readonly IRequestValidationService _requestValidationService = requestValidationService;
        private readonly ILogger<BudgetPlannerController> _logger = logger;

        [HttpPost]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateBudgetPlanner([FromBody] CreateBudgetPlannerRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(CreateBudgetPlanner));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _budgetPlannerDomain.CreateBudgetPlanner(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(CreateBudgetPlanner));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(CreateBudgetPlanner) }]
                });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateBudgetPlanner([FromBody] UpdateBudgetPlannerRequestObject request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(UpdateBudgetPlanner));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _budgetPlannerDomain.UpdateBudgetPlanner(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(UpdateBudgetPlanner));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(UpdateBudgetPlanner) }]
                });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<bool>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteBudgetPlanner([FromBody] DeleteBudgetPlannerRequest request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(DeleteBudgetPlanner));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _budgetPlannerDomain.DeleteBudgetPlanner(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<bool>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<bool>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(DeleteBudgetPlanner));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(DeleteBudgetPlanner) }]
                });
            }
        }

        [HttpGet]
        [ProducesResponseType<ResponseDto<GetBudgetPlannerListResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetBudgetPlannerList(CancellationToken cancellationToken)
        {
            try
            {
                var response = await _budgetPlannerDomain.GetBudgetPlannerList(cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<GetBudgetPlannerListResponse>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<GetBudgetPlannerListResponse>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(GetBudgetPlannerList));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(GetBudgetPlannerList) }]
                });
            }
        }

        [HttpPost]
        [ProducesResponseType<ResponseDto<GetBudgetPlannerDetailResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetBudgetPlannerDetail([FromBody] GetBudgetPlannerByIdRequest request, CancellationToken cancellationToken)
        {
            var (isValid, validationErrors) = await _requestValidationService.ValidateAsync(request, cancellationToken);
            if (!isValid)
            {
                _logger.LogWarning("{ActionName} request validation failed.", nameof(GetBudgetPlannerDetail));
                return BadRequest(new ErrorResponse { ValidationErrors = validationErrors });
            }

            try
            {
                var response = await _budgetPlannerDomain.GetBudgetPlannerDetail(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                    return Ok(JsonHelper.DeserializeObject<ResponseDto<GetBudgetPlannerDetailResponse>>(content));

                var errorResponse = JsonHelper.DeserializeErrorResponse<GetBudgetPlannerDetailResponse>(content);
                return StatusCode((int)response.StatusCode, errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing {ActionName}.", nameof(GetBudgetPlannerDetail));
                return BadRequest(new ErrorResponse
                {
                    Errors = [new Errors { ErrorMessage = ex.Message, PropertyName = nameof(GetBudgetPlannerDetail) }]
                });
            }
        }
    }
}

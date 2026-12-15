using FinPilot.Api.Service;
using FinPilot.Library.CosmosModel;
using Microsoft.AspNetCore.Mvc;

namespace FinPilot.Api.Controllers
{
    [ApiController]
    [Route("api/user-logs")]
    [ApiExplorerSettings(GroupName = "cosmos-v1")]
    [Produces("application/json")]
    public class UserLogController(UserLogService userLogService) : ControllerBase
    {
        [HttpPost("login")]
        [Consumes("application/json")]
        [ProducesResponseType<UserLog>(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<UserLog>> Login([FromBody] UserLogLoginRequest request)
        {
            var userLog = await userLogService.LogUserLoginAsync(request.UserId, request.UserName);
            return CreatedAtAction(nameof(GetByUser), new { userId = request.UserId }, userLog);
        }

        [HttpPut("{logId}/logout")]
        [ProducesResponseType<UserLog>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserLog>> Logout(string logId, [FromQuery] int userId)
        {
            var userLog = await userLogService.LogUserLogoutAsync(logId, userId);

            return userLog is null
                ? NotFound()
                : Ok(userLog);
        }

        [HttpGet("{userId:int}")]
        [ProducesResponseType<List<UserLog>>(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<UserLog>>> GetByUser(int userId)
        {
            var logs = await userLogService.GetUserLogsAsync(userId);
            return Ok(logs);
        }
    }

    public record UserLogLoginRequest(int UserId, string UserName);
}

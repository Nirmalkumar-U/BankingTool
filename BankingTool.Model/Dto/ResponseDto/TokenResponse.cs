using FinPilot.Library.Dto.Appsettings;
using FinPilot.Library.Dto.SPDto;

namespace FinPilot.Library.Dto.ResponseDto
{
    public class TokenResponse
    {
        public string AccessToken { get; set; }
        public List<ClaimDto> Claims { get; set; }
        public string ExpireIn { get; set; }
        public List<GetActionsByUserIdDto> ActionPaths { get; set; }
    }
}

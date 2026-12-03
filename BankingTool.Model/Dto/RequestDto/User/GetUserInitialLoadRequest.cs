using FinPilot.Library.Dto.RequestDtos;

namespace FinPilot.Library.Dto.RequestDto.User
{
    public class GetUserInitialLoadRequestObject
    {
        public GetUserInitialLoadRequest Request { get; set; }
    }
    public class GetUserInitialLoadRequest
    {
        public GetUserInitialLoadRequestUser User { get; set; }
    }
    public class GetUserInitialLoadRequestUser : RequestNullableId
    {
    }

}

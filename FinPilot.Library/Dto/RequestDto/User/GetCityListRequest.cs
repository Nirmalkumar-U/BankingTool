using FinPilot.Library.Dto.RequestDtos;

namespace FinPilot.Library.Dto.RequestDto.User
{
    public class GetCityListRequestObject
    {
        public GetCityListRequest Request { get; set; }
    }
    public class GetCityListRequest
    {
        public GetCityListRequestState State { get; set; }
    }
    public class GetCityListRequestState : RequestId
    {
    }
}

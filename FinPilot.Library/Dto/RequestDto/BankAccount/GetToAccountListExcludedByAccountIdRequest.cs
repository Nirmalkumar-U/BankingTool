using FinPilot.Library.Dto.RequestDtos;

namespace FinPilot.Library.Dto.RequestDto.BankAccount
{
    public class GetToAccountListExcludedByAccountIdRequestObject
    {
        public GetToAccountListExcludedByAccountIdRequest Request { get; set; }
    }
    public class GetToAccountListExcludedByAccountIdRequest
    {
        public GetToAccountListExcludedByAccountIdRequestAccount Account { get; set; }
    }
    public class GetToAccountListExcludedByAccountIdRequestAccount : RequestId
    {
    }
}

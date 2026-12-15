using FinPilot.Library.Dto.RequestDtos;

namespace FinPilot.Library.Dto.RequestDto.BankAccount
{
    public class BankDropDownListRequestObject
    {
        public BankDropDownListRequest Request { get; set; }
    }
    public class BankDropDownListRequest
    {
        public BankDropDownListRequestCustomer Customer { get; set; }
    }
    public class BankDropDownListRequestCustomer : RequestId
    {
    }
}

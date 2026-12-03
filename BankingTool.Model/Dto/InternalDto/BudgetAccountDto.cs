using FinPilot.Library.Dto.RequestDtos;

namespace FinPilot.Library.Dto.InternalDto
{
    public class BudgetAccountDto : RequestId
    {
        public decimal Amount { get; set; }
    }
}

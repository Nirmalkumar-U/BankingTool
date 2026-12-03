using FinPilot.Library.Dto.BaseDto;

namespace FinFlow.Service.IService
{
    public interface IValidatorService
    {
        public (bool, List<ValidationResults>) Validate(object obj, List<ValidationRule> rules);
    }
}

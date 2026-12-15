using FinPilot.Library.Dto.BaseDto;
using FinFlow.Service.IService;
using FinFlow.Service.Validator;

namespace FinFlow.Service.Service
{
    public class ValidatorService : IValidatorService
    {
        public (bool, List<ValidationResults>) Validate(object obj, List<ValidationRule> rules)
        {
            var validator = new DataValidator();
            var (isValid, validationResult) = validator.Validate(obj, rules);
            return (isValid, validationResult);
        }
    }
}

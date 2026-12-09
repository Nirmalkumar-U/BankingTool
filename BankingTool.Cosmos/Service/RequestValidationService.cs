using FinPilot.Library.Dto.BaseDto;
using FluentValidation;

namespace FinPilot.Api.Service
{
    public interface IRequestValidationService
    {
        Task<(bool IsValid, List<ValidationResults> ValidationErrors)> ValidateAsync<TRequest>(
            TRequest? request,
            CancellationToken cancellationToken = default);
    }

    public class RequestValidationService(IValidatorFactory validatorFactory) : IRequestValidationService
    {
        public async Task<(bool IsValid, List<ValidationResults> ValidationErrors)> ValidateAsync<TRequest>(
            TRequest? request,
            CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                return (false,
                [
                    new ValidationResults
                    {
                        PropertyName = "Request",
                        PropertyPath = "Request",
                        ErrorMessage = "Request is required."
                    }
                ]);
            }

            var validator = validatorFactory.GetValidator<TRequest>();
            if (validator is null)
                return (true, []);

            var result = await validator.ValidateAsync(new ValidationContext<TRequest>(request), cancellationToken);

            if (result.IsValid)
                return (true, []);

            var validationErrors = result.Errors
                .Select(error => new ValidationResults
                {
                    PropertyName = error.PropertyName,
                    PropertyPath = error.PropertyName,
                    ErrorMessage = error.ErrorMessage
                })
                .ToList();

            return (false, validationErrors);
        }
    }
}

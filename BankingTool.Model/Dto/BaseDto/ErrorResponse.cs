namespace FinPilot.Library.Dto.BaseDto
{
    public class ErrorResponse
    {
        public IEnumerable<Errors> Errors { get; set; } = [];
        public IEnumerable<ValidationResults> ValidationErrors { get; set; } = [];
    }
}

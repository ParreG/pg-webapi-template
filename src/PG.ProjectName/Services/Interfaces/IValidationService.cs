namespace PG.ProjectName.Services.Interfaces
{
    public interface IValidationService
    {
        // Returns all validation messages as a dictionary, used by ValidationController for frontend consumption.
        Task<Dictionary<string, string>> GetAllValidations();

        // Errors
        string NotFound { get; }
        string BadRequest { get; }
        string Unauthorized { get; }
        string Forbidden { get; }
        string Conflict { get; }
        string InternalServer { get; }

        // Validations
        string Required { get; }
        string InvalidEmail { get; }
        string MaxLength { get; }
        string MinLength { get; }
    }
}

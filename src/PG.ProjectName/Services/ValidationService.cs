using PG.ProjectName.Resources;
using PG.ProjectName.Services.Interfaces;
using System.Collections;
using System.Globalization;
using System.Resources;

namespace PG.ProjectName.Services
{
    public class ValidationService : IValidationService
    {
        public Task<Dictionary<string, string>> GetAllValidations()
        {
            ResourceManager resourceManager = new ResourceManager(typeof(Validations));

            var validations = resourceManager.GetResourceSet(CultureInfo.InvariantCulture, true, true);

            var dictionary = new Dictionary<string, string>();

            if (validations == null)
            {
                return Task.FromResult(dictionary);
            }

            foreach (DictionaryEntry entry in validations)
            {
                dictionary.Add(entry.Key?.ToString() ?? string.Empty, entry.Value?.ToString() ?? string.Empty);
            }

            return Task.FromResult(dictionary);
        }

        public string NotFound => Validations.Error_NotFound;
        public string BadRequest => Validations.Error_BadRequest;
        public string Unauthorized => Validations.Error_Unauthorized;
        public string Forbidden => Validations.Error_Forbidden;
        public string Conflict => Validations.Error_Conflict;
        public string InternalServer => Validations.Error_InternalServer;

        public string Required => Validations.Validation_Required;
        public string InvalidEmail => Validations.Validation_InvalidEmail;
        public string MaxLength => Validations.Validation_MaxLength;
        public string MinLength => Validations.Validation_MinLength;
    }
}

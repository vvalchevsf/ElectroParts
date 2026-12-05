namespace ElectroParts.Services.Core.Utilities.Common
{
    using System.ComponentModel.DataAnnotations;

    public class BasicModelValidator
    {
        public IReadOnlyCollection<ValidationResult> ValidateResults { get; private set; }
            = Array.Empty<ValidationResult>();

        public bool IsValid(object model)
        {
            var validationResults = new List<ValidationResult>();

            var validationContext = new ValidationContext(model);

            bool isValid = Validator.TryValidateObject(
                model,
                validationContext,
                validationResults,
                validateAllProperties: true);

            this.ValidateResults = validationResults.AsReadOnly();

            return isValid;
        }

        public static bool IsValid(
            object model,
            ICollection<ValidationResult> validationResults)
        {
            var validationContext = new ValidationContext(model);

            return Validator.TryValidateObject(
                model,
                validationContext,
                validationResults,
                validateAllProperties: true);
        }
    }
}




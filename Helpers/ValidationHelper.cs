using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SalesManagerApp.Helpers
{
    public static class ValidationHelper
    {
        public static bool TryValidate(object obj, out IList<ValidationResult> results)
        {
            var ctx = new ValidationContext(obj);
            results = new List<ValidationResult>();
            return Validator.TryValidateObject(obj, ctx, results, true);
        }
    }
}

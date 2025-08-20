using System.ComponentModel.DataAnnotations;

namespace CoreSystem.Shared.Infrastructure.ValidationAttributes
{
    public class NotStartWith2 : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            string stringValue = value as string;
            if (stringValue != null && stringValue.StartsWith("2"))
            {
                return false;
            }
            return true;
        }
    }

}

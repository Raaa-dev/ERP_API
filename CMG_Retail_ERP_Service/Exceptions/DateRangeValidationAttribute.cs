using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace CMG_Retail_ERP_Service.Exceptions
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class DateRangeValidationAttribute : ValidationAttribute
    {
        private readonly string _startProperty;
        private readonly string _endProperty;

        public int MaxYearsAhead { get; set; } = 10;
        public bool AllowPast { get; set; } = false;

        public DateRangeValidationAttribute(string startProperty, string endProperty)
        {
            _startProperty = startProperty;
            _endProperty = endProperty;
        }

        protected override ValidationResult IsValid(object value, ValidationContext context)
        {
            if (value == null)
                return ValidationResult.Success;

            var type = value.GetType();

            PropertyInfo? startProp = type.GetProperty(_startProperty);
            PropertyInfo? endProp = type.GetProperty(_endProperty);

            if (startProp == null || endProp == null)
                return new ValidationResult($"Invalid property names: {_startProperty}, {_endProperty}");

            var startObj = startProp.GetValue(value);
            var endObj = endProp.GetValue(value);

            if (startObj is not DateTime start)
                return ValidationResult.Success;

            if (endObj is not DateTime end)
                return ValidationResult.Success;

            var today = DateOnly.FromDateTime(DateTime.Today);
            var max = today.AddYears(MaxYearsAhead);

            var startDate = DateOnly.FromDateTime(start);
            var endDate = DateOnly.FromDateTime(end);

            // Rule 1: End >= Start
            if (endDate < startDate)
            {
                return new ValidationResult(
                    "End Date cannot be earlier than Start Date.",
                    new[] { _endProperty }
                );
            }

            // Rule 2: Past date check
            if (!AllowPast && (startDate < today || endDate < today))
            {
                return new ValidationResult(
                    $"Dates cannot be in the past. Allowed range: {today} to {max}"
                );
            }

            // Rule 3: Max future range
            if (startDate > max || endDate > max)
            {
                return new ValidationResult(
                    $"Dates cannot exceed {MaxYearsAhead} years from today. Allowed range: {today} to {max}"
                );
            }

            return ValidationResult.Success;
        }
    }
}

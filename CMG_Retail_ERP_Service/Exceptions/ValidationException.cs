using System;
using System.Collections.Generic;
using System.Net;

namespace CMG_Retail_ERP_Service.Exceptions
{
    public class ValidationException : CustomException
    {
        // Constructor that accepts a single message and defaults to 400 Bad Request
        public ValidationException(string message)
            : base(
                  message: message,
                  errors: null,
                  statusCode: HttpStatusCode.BadRequest // Key: Set the default to 400
                  )
        {
        }

        // Optional: Constructor to handle a list of validation errors
        public ValidationException(string message, List<string>? errors)
            : base(
                  message: message,
                  errors: errors,
                  statusCode: HttpStatusCode.BadRequest // Key: Set the default to 400
                  )
        {
        }
    }
}
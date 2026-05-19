using System;
using System.Collections.Generic;
using System.Net;

namespace CMG_Retail_ERP_Service.Exceptions
{
    public class InternalServerException : CustomException
    {
        // Constructor that accepts a message. 
        // It relies on CustomException's default status code of 500.
        public InternalServerException(string message)
            : base(
                  message: message,
                  errors: null,
                  // Note: No need to explicitly set statusCode here, as 
                  // CustomException defaults to HttpStatusCode.InternalServerError (500)
                  statusCode: HttpStatusCode.InternalServerError
                  )
        {
        }

        // Optional: Constructor that wraps an inner Exception (best practice for 500 errors)
        public InternalServerException(string message, Exception innerException)
            : base(
                  message: message,
                  errors: null,
                  statusCode: HttpStatusCode.InternalServerError
                  )
        {
        }
    }
}
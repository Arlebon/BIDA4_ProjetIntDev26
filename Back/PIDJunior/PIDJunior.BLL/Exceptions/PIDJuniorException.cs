using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions
{
    public class PIDJuniorException: Exception
    {
        public int StatusCode { get; set; }

        public object Content { get; set; }
        public PIDJuniorException(int statusCode, object content)
        {
            StatusCode = statusCode;
            Content = content;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions.Series
{
    public class SeriesAlreadyExistException : ConflitException
    {
        public SeriesAlreadyExistException(object content) : base(content){ }

        public SeriesAlreadyExistException() : base( "This Series Already Exist") { }
    }
}

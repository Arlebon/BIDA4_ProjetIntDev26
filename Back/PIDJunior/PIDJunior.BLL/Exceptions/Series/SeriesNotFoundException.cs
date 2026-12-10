using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions.Series
{
    public class SeriesNotFoundException : NotFoundException
    {
        public SeriesNotFoundException(object content) : base(content) { }

        public SeriesNotFoundException() : base("Series not found") { }
    }
}

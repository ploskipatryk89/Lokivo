using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Application.Exceptions
{
    public class ConflictException : Exception
    {
        public ConflictException(string message) : base(message)
        {

        }
    }
}

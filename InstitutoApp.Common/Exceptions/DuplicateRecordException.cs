using System;
using System.Collections.Generic;
using System.Text;

namespace InstitutoApp.Common.Exceptions
{
    public class DuplicateRecordException : Exception
    {
        public DuplicateRecordException(string message) :base(message) { }
    }
}

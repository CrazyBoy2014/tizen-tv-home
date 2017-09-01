using System;

namespace CoreApp
{
    public class SniperException : Exception
    {
        public SniperException()
        {
        }

        public SniperException(string message)
            : base(message)
        {
        }

        public SniperException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}

/* End of a file */

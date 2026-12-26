namespace biblioteca.exception
{
    internal class TooLargeException : Exception
    {
        internal TooLargeException() {}
        internal TooLargeException(string message) : base(message) {}
        internal TooLargeException(string message, Exception? innerException): base(message, innerException) {}
    }
}
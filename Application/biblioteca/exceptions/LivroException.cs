namespace biblioteca.exception
{
    public class LivroException : Exception
    {
        public LivroException(){}
        public LivroException(string message){}
        public LivroException(string message, Exception? innerException) : base(message, innerException){}
    }
}
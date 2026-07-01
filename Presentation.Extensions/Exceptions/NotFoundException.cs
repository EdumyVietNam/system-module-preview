namespace Presentation.Extensions
{
    public sealed class NotFoundException : Exception
    {
        public NotFoundException()
        {
        }

        private NotFoundException(string message)
            : base(message)
        {
        }

        private NotFoundException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        private NotFoundException(string name, object key)
            : base($"Entity '{name}' {key ?? "(empty)"}) was not found.")
        {
        }

        public static void ThrowNotFoundException(string message)
        {
            throw new NotFoundException(message);
        }

        public static void ThrowNotFoundException(string message, Exception innerException)
        {
            throw new NotFoundException(message, innerException);
        }

        public static void ThrowNotFoundException(string message, object key)
        {
            throw new NotFoundException(message, key);
        }
    }
}

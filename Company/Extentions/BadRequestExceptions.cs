namespace Company.Extentions
{
    public class BadRequestExceptions:Exception
    {
        public BadRequestExceptions(string message) : base(message) { }
    }
}

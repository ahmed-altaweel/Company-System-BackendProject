namespace Company.Extentions
{
    public sealed class RefreshTokenBadRequest:BadRequestExceptions
    {
        public RefreshTokenBadRequest():base("Invalid client request. The tokenDto has some invalid values.")
        {

        }
    }
}

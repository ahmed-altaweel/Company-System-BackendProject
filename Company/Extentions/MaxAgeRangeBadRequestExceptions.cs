namespace Company.Extentions
{
    public class MaxAgeRangeBadRequestExceptions:BadRequestExceptions
    {
        public MaxAgeRangeBadRequestExceptions():base("Max age can't be less than min age") { }
    }
}

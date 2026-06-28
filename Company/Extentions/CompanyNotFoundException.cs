namespace Company.Extentions
{
    public class CompanyNotFoundException:NotFoundExceptions
    {
        public CompanyNotFoundException(Guid id): base($"The Company with id{id} doesn't exist in the database")
        {

        }
    }
}

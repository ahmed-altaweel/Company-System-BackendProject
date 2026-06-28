namespace Company.RequestFeauter
{
    public class LinksCollectionsWrapper<T>:LinksResourceBase
    {
        public List<T> Value { get; set; } = new List<T>();
        public LinksCollectionsWrapper() { }
        public LinksCollectionsWrapper(List<T> value) => Value = value;

    }
}

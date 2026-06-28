namespace Company.RequestFeauter
{
    public class Links
    {
        public string ? Href { get; set; }
        public string? Rel { get; set; }
        public string? Method { get; set; }

        public Links() { }
        public Links(string Hre,string rel,string method)
        {
            Href = Hre;
            Rel = rel;
            Method = method;
        }

    }
}

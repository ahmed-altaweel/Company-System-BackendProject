using Company.Constracts.Repository;
namespace Company.RequestFeauter
{
    public class LinkResponse
    {
        public bool HasLinks { get; set; }
        public List<Entity> ShapedEntity { get; set; }
        public LinksCollectionsWrapper<Entity> LinkedEntities { get; set; }
        public LinkResponse()
        {
            LinkedEntities = new LinksCollectionsWrapper<Entity>();
            ShapedEntity = new List<Entity>();
        }
        
    }
}

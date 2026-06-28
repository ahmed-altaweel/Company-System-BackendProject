using Company.Constracts.Repository;
using System;
namespace Company.Constracts.Repository
{
    public class ShapedEntity
    {
        public ShapedEntity()
        {
            Entity = new Entity();
        }

       public Guid Id { get; set; }
        public Entity Entity { get; set; }
    }
}

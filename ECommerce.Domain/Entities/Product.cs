using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ECommerce.Domain.Entities
{
    public class Product : BaseEntity
    {
        public String Name { get; set; } = null!;

        public String Description { get; set; } = null!;
        public String PictureUrl { get; set; } = null!;
        public decimal Price { get; set; }

        [JsonPropertyName("ProductBrandId")]
        public int BrandId { get; set; }
        public Brand Brand { get; set; }

        [JsonPropertyName("ProductTypeId")] //will convert json name to TypeId
        public int TypeId { get; set; }
        public Type Type { get; set; }

    }
}

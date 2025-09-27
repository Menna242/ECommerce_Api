using ECommerce.Domain.Entities;
using System.Text.Json.Serialization;

namespace ECommerce.Apis.Dtos
{
    public class ProductToReturnDtos
    {
        public String Name { get; set; } = null!;

        public String Description { get; set; } = null!;
        public String PictureUrl { get; set; } = null!;
        public decimal Price { get; set; }

        [JsonPropertyName("ProductBrandId")]
        public int BrandId { get; set; }
        public String Brand { get; set; }

        [JsonPropertyName("ProductTypeId")] //will convert json name to TypeId
        public int TypeId { get; set; }
        public String Type { get; set; }

    }
}

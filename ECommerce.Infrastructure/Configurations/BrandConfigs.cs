using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Configurations
{
    class BrandConfigs : IEntityTypeConfiguration<Brand>
    {
        public void Configure(EntityTypeBuilder<Brand> brand)
        {
            brand.Property(b => b.Id).ValueGeneratedNever(); // ids can I identity not automatic
            brand.Property(b => b.Name).IsRequired().HasMaxLength(100);

        }
    }
}

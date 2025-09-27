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
    class TypeConfigs : IEntityTypeConfiguration<Domain.Entities.Type>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.Type> type)
        {
            type.Property(t => t.Id).ValueGeneratedNever();  // ids can I identity not automatic
            type.Property(p => p.Name).IsRequired().HasMaxLength(100);

        }
    }
}

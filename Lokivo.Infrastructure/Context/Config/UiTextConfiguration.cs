using Lokivo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Infrastructure.Context.Config
{
    public class UiTextConfiguration : IEntityTypeConfiguration<UiText>
    {
        public void Configure(EntityTypeBuilder<UiText> builder)
        {
            builder.ToTable("UiTexts");

            builder.Property(u => u.Key)
                .IsRequired();

            builder.Property(u => u.Value)
                .IsRequired();
        }
    }
}

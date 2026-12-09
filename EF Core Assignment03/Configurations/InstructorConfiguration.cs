using EF_Core_Assignment03.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_Assignment03.Configurations
{
    public class InstructorConfiguration : IEntityTypeConfiguration<Instructors>
    {
        public void Configure (EntityTypeBuilder<Instructors> builder)
        {
            builder.HasKey(i => i.Id);
            
            builder.Property(i => i.FullName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(i => i.Bio)
                .HasMaxLength(500);

            builder.Property(i => i.Email)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(i => i.JoinedDate)
                .IsRequired();
                
        }

    }
    
        
    }


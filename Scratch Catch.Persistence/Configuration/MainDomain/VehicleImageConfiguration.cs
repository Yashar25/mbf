namespace Scratch_Catch.Persistence.Configuration.MainDomain;
internal class VehicleImageConfiguration : IEntityTypeConfiguration<VehicleImage> {
    public void Configure (EntityTypeBuilder<VehicleImage> builder) {
        builder.ToTable(TableNames.VehicleImage);
        builder.HasKey(v => v.Id);
        builder.HasQueryFilter(a => a.DeletedAt == null);

        builder.HasOne(v => v.FrontFile)
               .WithMany()
               .HasForeignKey(v => v.FrontFileId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(v => v.RearFile)
               .WithMany()
               .HasForeignKey(v => v.RearFileId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(v => v.NearSideFrontFile)
               .WithMany()
               .HasForeignKey(v => v.NearSideFrontFileId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(v => v.NearSideRearFile)
               .WithMany()
               .HasForeignKey(v => v.NearSideRearFileId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(v => v.OffsideFrontFile)
               .WithMany()
               .HasForeignKey(v => v.OffsideFrontFileId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(v => v.OffsideRearFile)
               .WithMany()
               .HasForeignKey(v => v.OffsideRearFileId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
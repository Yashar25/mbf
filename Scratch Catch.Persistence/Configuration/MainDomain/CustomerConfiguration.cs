namespace Scratch_Catch.Persistence.Configuration.MainDomain;
internal class CustomerConfiguration : IEntityTypeConfiguration<Customer> {
    public void Configure (EntityTypeBuilder<Customer> builder) {
        builder.ToTable(TableNames.Customer);
        builder.HasQueryFilter(a => a.DeletedAt == null);
        builder.HasIndex(s => s.Id);
    }
}

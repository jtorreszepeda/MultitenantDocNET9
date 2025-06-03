using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace OCR.Infrastucture.DataContext
{
    public class OCRContextFactory : IDesignTimeDbContextFactory<OCRContext>
    {
        public OCRContext CreateDbContext(string[] args)
        {
            var OptionBuilders = new DbContextOptionsBuilder<OCRContext>();
            OptionBuilders.UseNpgsql("Host=localhost;Port=5432;Database=OCR;Username=postgres;Password=postgres;Include Error Detail=true");
            return new OCRContext(OptionBuilders.Options);
        }
    }
}

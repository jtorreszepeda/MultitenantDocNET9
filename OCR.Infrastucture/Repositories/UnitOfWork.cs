using OCR.Domain.Interfaces;
using OCR.Infrastucture.DataContext;

namespace OCR.Infrastucture.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly OCRContext context;
        public UnitOfWork(OCRContext context) => this.context = context;

        public Task<int> SaveChangesAsync()
        {
            return context.SaveChangesAsync();
        }
    }
}

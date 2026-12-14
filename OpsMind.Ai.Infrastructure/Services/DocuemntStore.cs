using Microsoft.EntityFrameworkCore;
using OpsMind.Ai.Application.Contracts;
using OpsMind.Ai.Infrastructure.Persistence.Contexts;
using OpsMind.Ai.Infrastructure.Persistence.Entities;
using OpsMind.Ai.Models.DTO;

namespace OpsMind.Ai.Infrastructure.Services
{
    public class DocumentStore : IDocumentStore
    {
        private readonly MongoContext _context;

        public DocumentStore(MongoContext context)
        {
            _context = context;
        }

        public async Task<DocumentStoreDto> addDocuemnt(DocumentStoreDto document)
        {
            var storedDocument = await _context.orderTriageDocuments
                .FirstOrDefaultAsync(item => item.FileId == document.id);

            if (storedDocument is null)
            {
                storedDocument = new OrderTriageDocumentDbo
                {
                    FileId = document.id
                };
                await _context.orderTriageDocuments.AddAsync(storedDocument);
            }

            storedDocument.Name = document.name;
            storedDocument.Path = document.path;
            storedDocument.Size = document.size;
            storedDocument.Category = document.category;
            storedDocument.Processed = document.processed;

            await _context.SaveChangesAsync();
            return ToDto(storedDocument);
        }

        public async Task<List<DocumentStoreDto>> GetAllDocuments(string category)
        {
            var documents = await _context.orderTriageDocuments
                .AsNoTracking()
                .Where(item => item.Category == category)
                .ToListAsync();

            return documents.Select(ToDto).ToList();
        }

        public async Task<DocumentStoreDto?> GetDocById(Guid fileId)
        {
            var document = await _context.orderTriageDocuments
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.FileId == fileId);

            return document is null ? null : ToDto(document);
        }

        public async Task isProcessed(Guid fileId)
        {
            var document = await _context.orderTriageDocuments
                .FirstOrDefaultAsync(item => item.FileId == fileId);
            if (document is null)
            {
                throw new KeyNotFoundException("The order triage file was not found.");
            }

            document.Processed = true;
            await _context.SaveChangesAsync();
        }

        private static DocumentStoreDto ToDto(OrderTriageDocumentDbo document)
        {
            return new DocumentStoreDto
            {
                id = document.FileId,
                name = document.Name,
                path = document.Path,
                size = document.Size,
                category = document.Category,
                processed = document.Processed
            };
        }
    }
}
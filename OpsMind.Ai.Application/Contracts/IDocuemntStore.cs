using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OpsMind.Ai.Models.DTO;

namespace OpsMind.Ai.Application.Contracts
{
    public interface IDocumentStore
    {
        Task<DocumentStoreDto> addDocuemnt(DocumentStoreDto _data);
        Task<List<DocumentStoreDto>> GetAllDocuments(string category);
        Task<DocumentStoreDto?> GetDocById(Guid fileId);
        Task isProcessed(Guid fileId);
    }
}
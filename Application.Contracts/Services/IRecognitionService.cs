using Application.Contracts.Models;
using Microsoft.AspNetCore.Http;

namespace Application.Contracts.Services;

public interface IRecognitionService
{
    /// <summary>
    ///     Распознать pdf
    /// </summary>
    Task<GetRecognitionResponse> PdfRecognitionAsync(IFormFile file, CancellationToken token);
}
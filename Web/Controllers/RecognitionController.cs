using Application.Contracts.Services;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

[Route("/v1")]
public sealed class RecognitionController(
    IRecognitionService recognitionService) : AppController
{
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    
    [HttpPost("pdf-recognition")]
    public async Task<IResult> GetPdfRecognitionAsync(
        [FromForm] IFormFile file,
        CancellationToken token)
    {
        if (!await _semaphore.WaitAsync(0, token))
        {
            return Results.Problem(
                statusCode: 429,
                title: "Busy",
                detail: "Only one request at a time allowed");
        }

        try
        {
            var result = await recognitionService.PdfRecognitionAsync(file, token);
            return Results.Ok(result);
        }
        finally
        {
            _semaphore.Release();
        }
    }
}
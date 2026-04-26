using System.Text;
using Application.Contracts.Models;
using Application.Contracts.Services;
using Application.Options;
using Assistant.Contracts.Services;
using ImageMagick;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Application.Services;

internal sealed class RecognitionService(
    IOptions<RecognitionOptions> options,
    IAssistantService assistantService) : IRecognitionService
{
    /// <summary>
    ///     Распознавание pdf
    /// </summary>
    public async Task<GetRecognitionResponse> PdfRecognitionAsync(IFormFile file, CancellationToken token)
    {
        ValidateFile(file);

        using var ms = new MemoryStream();
        await file.CopyToAsync(ms, token);

        var pdfBytes = ms.ToArray();
        var images = ConvertPdfToImages(pdfBytes);

        var parallel = options.Value.ParallelBatchesCount;
        var semaphore = new SemaphoreSlim(parallel);

        var tasks = new Task<string>[images.Length];

        for (var i = 0; i < images.Length; i++)
        {
            var image = images[i];

            tasks[i] = ProcessPageAsync(image, semaphore, token);
        }

        var results = await Task.WhenAll(tasks);

        var sb = new StringBuilder();

        foreach (var t in results)
        {
            sb.AppendLine(t);
        }

        return new GetRecognitionResponse
        {
            Text = sb.ToString(),
        };
    }
    
    private async Task<string> ProcessPageAsync(
        string imageBase64,
        SemaphoreSlim semaphore,
        CancellationToken token)
    {
        await semaphore.WaitAsync(token);

        try
        {
            return await assistantService.GetVisionCompletionAsync(imageBase64, token);
        }
        finally
        {
            semaphore.Release();
        }
    }

    private string[] ConvertPdfToImages(byte[] pdfBytes)
    {
        var settings = new MagickReadSettings
        {
            Density = new Density(300)
        };

        using var images = new MagickImageCollection();
        images.Read(pdfBytes, settings);

        var result = new string[images.Count];

        for (var i = 0; i < images.Count; i++)
        {
            using var img = images[i];

            img.Format = MagickFormat.Jpeg;
            img.Quality = 90;

            var bytes = img.ToByteArray();
            var base64 = Convert.ToBase64String(bytes);

            result[i] = base64;
        }

        return result;
    }
    
    private void ValidateFile(IFormFile file)
    {
        if (file == null)
            throw new ArgumentNullException(nameof(file));

        if (file.Length == 0)
            throw new ArgumentException("Файл пустой", nameof(file));

        if (file.ContentType != "application/pdf")
            throw new ArgumentException("Файл не является pdf", nameof(file));
    }
}
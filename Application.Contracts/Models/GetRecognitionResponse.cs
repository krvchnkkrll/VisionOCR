namespace Application.Contracts.Models;

public sealed class GetRecognitionResponse
{
    /// <summary>
    ///     Распознанный текст
    /// </summary>
    public required string Text { get; init; }
}
namespace Assistant.Contracts.Services;

public interface IAssistantService
{
    /// <summary>
    ///     Отправить запрос в vision модель
    /// </summary>
    Task<string> GetVisionCompletionAsync(string image, CancellationToken token);
}
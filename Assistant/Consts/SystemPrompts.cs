namespace Assistant.Consts;

public static class SystemPrompts
{
    public const string VisionPrompt = """
                                       Извлеки весь видимый текст с изображения.
                                       
                                       Формат ответа:
                                       - Таблицы → Markdown таблица
                                       - Обычный текст → Markdown абзацы
                                       - Заголовки → Markdown (#, ##)
                                       - Списки → Markdown список (-)
                                       - Нумерованные списки → Markdown (1., 2., 3.)
                                       
                                       Правила:
                                       - Не добавляй пояснения
                                       - Не добавляй комментарии
                                       - Не добавляй вводный текст
                                       - Не используй код-блоки
                                       - Верни только результат
                                       """;
}
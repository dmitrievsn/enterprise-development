namespace FitnessClub.Application.Contracts;

/// <summary>
/// Результат удаления элемента
/// </summary>
public enum DeleteResult
{
    /// <summary>
    /// Элемент успешно удалён
    /// </summary>
    Success,
    /// <summary>
    /// Элемент не найден
    /// </summary>
    NotFound,
    /// <summary>
    /// Элемент нельзя удалить из-за связанных записей
    /// </summary>
    Conflict
}
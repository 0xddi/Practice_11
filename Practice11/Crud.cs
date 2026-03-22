namespace Practice11;

using Microsoft.EntityFrameworkCore;

public class Crud
{
    /// <summary>
    /// Создаёт новую заметку и сохраняет его в БД.
    /// </summary>
    public static async Task<Note> Create(string text, DateTimeOffset createdAt, CancellationToken ct = default)
    {
        await using var db = new DataContext();
        var note = new Note
        {
            Text = text,
            CreatedAt = createdAt
        };
        // В этот момент Id равен 0, так как сущность не сохранена в БД
        db.Notes.Add(note);
        await db.SaveChangesAsync(ct);
        // Здесь Id выставлен в корректное значение
        return note;
    }
    
    // Перегрузка для тестов
    public static async Task<Note> Create(DataContext db, string text, 
        DateTimeOffset createdAt, CancellationToken ct = default)
    {
        var note = new Note
        {
            Text = text,
            CreatedAt = createdAt
        };
        db.Notes.Add(note);
        await db.SaveChangesAsync(ct);
        return note;
    }

    /// <summary>
    /// Получает список заметок с поиском по частичному совпадению с текстом.
    /// </summary>
    public static async Task<List<Note>> Read(string search, CancellationToken ct = default)
    {
        await using var db = new DataContext();
        var result = await db.Notes
            .Where(x => EF.Functions.Like(x.Text, $"%{search}%"))
            .ToListAsync(ct);
        return result;
    }
    // Перегрузка для тестов (поиск по тексту)
    public static async Task<List<Note>> Read(DataContext db, string search, CancellationToken ct = default)
    {
        var result = await db.Notes
            .Where(x => EF.Functions.Like(x.Text, $"%{search}%"))
            .ToListAsync(ct);
        return result;
    }
    
    /// Ищет конкретную заметку по её ID.
    public static async Task<Note?> Read(int id, CancellationToken ct = default)
    {
        await using var db = new DataContext();
        return await db.Notes.FirstOrDefaultAsync(x => x.Id == id, ct);
    }
    // Перегрузка для тестов (по ID)
    public static async Task<Note?> Read(DataContext db, int id, CancellationToken ct = default)
    {
        return await db.Notes.FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    /// <summary>
    /// Обновляет сущность заметки в БД. Меняет данные в той же сущности, не создаёт новый инстанс.
    /// </summary>
    public static async Task Update(Note note, string text, DateTimeOffset createdAt, CancellationToken ct = default)
    {
        await using var db = new DataContext();
        note.Text = text;
        note.CreatedAt = createdAt;
        db.Notes.Update(note);
        await db.SaveChangesAsync(ct);
    }
    // Перегрузка для тестов
    public static async Task Update(DataContext db, Note note, string text, DateTimeOffset createdAt, CancellationToken ct = default)
    {
        note.Text = text;
        note.CreatedAt = createdAt;
        db.Notes.Update(note);
        await db.SaveChangesAsync(ct);
    }

    /// <summary>
    /// Удаляет сущность заметки из БД.
    /// </summary>
    public static async Task Delete(Note note, CancellationToken ct = default)
    {
        await using var db = new DataContext();
        db.Notes.Remove(note);
        await db.SaveChangesAsync(ct);
    }
    // Перегрузка для тестов
    public static async Task Delete(DataContext db, Note note, CancellationToken ct = default)
    {
        db.Notes.Remove(note);
        await db.SaveChangesAsync(ct);
    }
}

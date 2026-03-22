using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Practice11;

namespace TestPractice11;

public class CrudTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DataContext _context;
    
    // Method for isolating every test. 
    public CrudTests()
    {
        
        // Create and open SQLite in-memory connection
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();
        
        // Create context with the in-memory connection
        var options = new DbContextOptionsBuilder<DataContext>()
            .UseSqlite(_connection)
            .Options;
        
        _context = new DataContext(options);
        
        // Ensure database is created
        _context.Database.EnsureCreated();
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
    
    private async Task<Note> CreateTestNote(string text, DateTimeOffset createdAt)
    {
        var note = new Note
        {
            Text = text,
            CreatedAt = createdAt
        };
        _context.Notes.Add(note);
        await _context.SaveChangesAsync();
        return note;
    }

    [Fact]
    public async Task Create_ValidNote_Success()
    {
        // Arrange
        var text = "Test note";
        var createdAt = DateTimeOffset.UtcNow;

        // Act
        var result = await Crud.Create(_context, text, createdAt, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.NotEqual(0, result.Id);
        Assert.Equal(text, result.Text);
        Assert.Equal(createdAt, result.CreatedAt);
    }    
    
    [Fact]
    public async Task Create_WithEmptyText_Success()
    {
        // Arrange
        var text = "";
        var createdAt = DateTimeOffset.UtcNow;

        // Act
        var result = await Crud.Create(_context, text, createdAt, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(text, result.Text);
    }
    
    [Fact]
    public async Task Create_WithNullText_ShouldThrowException()
    {
        // Arrange
        string? text = null;
        var createdAt = DateTimeOffset.UtcNow;

        // Act & Assert
        await Assert.ThrowsAsync<DbUpdateException>(() => 
            Crud.Create(_context, text!, createdAt, CancellationToken.None));
    }
    
    [Fact]
    public async Task Read_SearchWithMatchingText_Success()
    {
        // Arrange
        var note1 = await CreateTestNote("Hello world", DateTimeOffset.UtcNow);
        var note2 = await CreateTestNote("Goodbye world", DateTimeOffset.UtcNow);
        var note3 = await CreateTestNote("Hello universe", DateTimeOffset.UtcNow);
        
        var search = "world";

        // Act
        var result = await Crud.Read(_context, search, CancellationToken.None);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, n => n.Text == "Hello world");
        Assert.Contains(result, n => n.Text == "Goodbye world");
        Assert.DoesNotContain(result, n => n.Text == "Hello universe");
    }
    
    [Fact]
    public async Task Read_SearchWithNoMatches_Failure()
    {
        // Arrange
        var note1 = await CreateTestNote("Hello world", DateTimeOffset.UtcNow);
        var note2 = await CreateTestNote("Goodbye world", DateTimeOffset.UtcNow);
        
        var search = "ne_sushestvuet";

        // Act
        var result = await Crud.Read(_context, search, CancellationToken.None);

        // Assert
        Assert.Empty(result);
    }
    
    [Fact]
    public async Task Read_ByExistingId_Success()
    {
        // Arrange
        var createdNote = await CreateTestNote("Test note", DateTimeOffset.UtcNow);
        
        // Act
        var result = await Crud.Read(_context, createdNote.Id, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(createdNote.Id, result.Id);
        Assert.Equal(createdNote.Text, result.Text);
        Assert.Equal(createdNote.CreatedAt, result.CreatedAt);
    }
    
    [Fact]
    public async Task Read_ByNonExistentId_Failure()
    {
        // Arrange
        var nonExistentId = 99999;
        
        // Act
        var result = await Crud.Read(_context, nonExistentId, CancellationToken.None);

        // Assert
        Assert.Null(result);
    }
    
    [Fact]
    public async Task Update_ValidNote_Success()
    {
        // Arrange
        var originalNote = await CreateTestNote("Original text", DateTimeOffset.UtcNow);
        var newText = "Updated text";
        var newCreatedAt = DateTimeOffset.UtcNow.AddHours(1);
        
        // Act
        await Crud.Update(_context, originalNote, newText, newCreatedAt, CancellationToken.None);
        
        // Assert
        Assert.Equal(newText, originalNote.Text);
        Assert.Equal(newCreatedAt, originalNote.CreatedAt);
        
        // Verify changes in db
        var updatedNote = await _context.Notes.FindAsync(originalNote.Id);
        Assert.NotNull(updatedNote);
        Assert.Equal(newText, updatedNote.Text);
        Assert.Equal(newCreatedAt, updatedNote.CreatedAt);
    }
    
    [Fact]
    public async Task Update_WithSameValues_ShouldNotChangeNote()
    {
        // Arrange
        var originalText = "Original text";
        var originalCreatedAt = DateTimeOffset.UtcNow;
        var originalNote = await CreateTestNote(originalText, originalCreatedAt);
        
        // Act
        await Crud.Update(_context, originalNote, originalText, originalCreatedAt, CancellationToken.None);
        
        // Assert
        Assert.Equal(originalText, originalNote.Text);
        Assert.Equal(originalCreatedAt, originalNote.CreatedAt);
        
        // Verify no changes in db
        var unchangedNote = await _context.Notes.FindAsync(originalNote.Id);
        Assert.NotNull(unchangedNote);
        Assert.Equal(originalText, unchangedNote.Text);
        Assert.Equal(originalCreatedAt, unchangedNote.CreatedAt);
    }
    
    [Fact]
    public async Task Update_WithEmptyText_Success()
    {
        // Arrange
        var originalNote = await CreateTestNote("Original text", DateTimeOffset.UtcNow);
        var newText = "";
        var newCreatedAt = DateTimeOffset.UtcNow;
        
        // Act
        await Crud.Update(_context, originalNote, newText, newCreatedAt, CancellationToken.None);
        
        // Assert
        Assert.Equal(newText, originalNote.Text);
        
        var updatedNote = await _context.Notes.FindAsync(originalNote.Id);
        Assert.NotNull(updatedNote);
        Assert.Equal(newText, updatedNote.Text);
    }
    
    [Fact]
    public async Task Update_WithNullText_Failure()
    {
        // Arrange
        var originalNote = await CreateTestNote("Original text", DateTimeOffset.UtcNow);
        string? newText = null;
        var newCreatedAt = DateTimeOffset.UtcNow;
        
        // Act & Assert
        await Assert.ThrowsAsync<DbUpdateException>(() => 
            Crud.Update(_context, originalNote, newText!, newCreatedAt, CancellationToken.None));
    }
    
    [Fact]
    public async Task Delete_ExistingNote_Success()
    {
        // Arrange
        var note = await CreateTestNote("Note to delete", DateTimeOffset.UtcNow);
        
        // Act
        await Crud.Delete(_context, note, CancellationToken.None);
        
        // Assert
        var deletedNote = await _context.Notes.FindAsync(note.Id);
        Assert.Null(deletedNote);
    }
    
    [Fact]
    public async Task Delete_AfterUpdate_Success()
    {
        // Arrange
        var note = await CreateTestNote("Original text", DateTimeOffset.UtcNow);
        await Crud.Update(_context, note, "Updated text", DateTimeOffset.UtcNow, CancellationToken.None);
        
        // Act
        await Crud.Delete(_context, note, CancellationToken.None);
        
        // Assert
        var deletedNote = await _context.Notes.FindAsync(note.Id);
        Assert.Null(deletedNote);
    }
    
    [Fact]
    public async Task AllCrudMethods_CreateReadUpdateDelete_Success()
    {
        // Arrange & Act - Create
        var text = "Test note";
        var createdAt = DateTimeOffset.UtcNow;
        var createdNote = await Crud.Create(_context, text, createdAt, CancellationToken.None);
        
        // Act - Read by ID
        var readNote = await Crud.Read(_context, createdNote.Id, CancellationToken.None);
        Assert.NotNull(readNote);
        Assert.Equal(createdNote.Id, readNote.Id);
        
        // Act - Update
        var newText = "Updated note";
        var newCreatedAt = DateTimeOffset.UtcNow.AddHours(2);
        await Crud.Update(_context, readNote, newText, newCreatedAt, CancellationToken.None);
        
        // Act - Read by search
        var searchResults = await Crud.Read(_context, "Updated", CancellationToken.None);
        Assert.Single(searchResults);
        Assert.Equal(newText, searchResults[0].Text);
        
        // Act - Delete
        await Crud.Delete(_context, readNote, CancellationToken.None);
        
        // Assert - Verify deletion
        var deletedNote = await Crud.Read(_context, readNote.Id, CancellationToken.None);
        Assert.Null(deletedNote);
        
        var finalSearchResults = await Crud.Read(_context, "Updated", CancellationToken.None);
        Assert.Empty(finalSearchResults);
    }
}
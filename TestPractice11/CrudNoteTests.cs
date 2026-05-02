using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Practice11;

namespace TestPractice11;

public class CrudNoteTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DataContext _context;
    
   
    public CrudNoteTests()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();
        
        var options = new DbContextOptionsBuilder<DataContext>()
            .UseSqlite(_connection)
            .Options;
        
        _context = new DataContext(options);
        
        _context.Database.EnsureCreated();
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
    
    private async Task<User> CreateTestUser(string name)
    {
        var user = new User { Name = name };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }
    
    private async Task<Note> CreateTestNote(string text, DateTimeOffset createdAt, int userId)
    {
        var note = new Note
        {
            Text = text,
            CreatedAt = createdAt,
            UserId = userId
        };
        _context.Notes.Add(note);
        await _context.SaveChangesAsync();
        return note;
    }

    [Fact]
    public async Task Create_ValidNote_Success()
    {
        // Arrange
        var user = await CreateTestUser("Test User");
        var text = "Test note";
        var createdAt = DateTimeOffset.UtcNow;

        // Act
        var result = await CrudNote.Create(_context, user.Id, text, createdAt, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.NotEqual(0, result.Id);
        Assert.Equal(text, result.Text);
        Assert.Equal(createdAt, result.CreatedAt);
        Assert.Equal(user.Id, result.UserId);
    }    
    
    [Fact]
    public async Task Create_WithEmptyText_Success()
    {
        // Arrange
        var user = await CreateTestUser("Test User");
        var text = "";
        var createdAt = DateTimeOffset.UtcNow;

        // Act
        var result = await CrudNote.Create(_context, user.Id, text, createdAt, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(text, result.Text);
        Assert.Equal(user.Id, result.UserId);
    }
    
    [Fact]
    public async Task Create_WithNullText_ShouldThrowException()
    {
        // Arrange
        var user = await CreateTestUser("Test User");
        string? text = null;
        var createdAt = DateTimeOffset.UtcNow;

        // Act & Assert
        await Assert.ThrowsAsync<DbUpdateException>(() => 
            CrudNote.Create(_context, user.Id, text!, createdAt, CancellationToken.None));
    }
    
    [Fact]
    public async Task Create_WithNonExistentUser_ShouldThrowException()
    {
        // Arrange
        var nonExistentUserId = 99999;
        var text = "Test note";
        var createdAt = DateTimeOffset.UtcNow;

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => 
            CrudNote.Create(_context, nonExistentUserId, text, createdAt, CancellationToken.None));
    }
    
    [Fact]
    public async Task Read_SearchWithMatchingText_Success()
    {
        // Arrange
        var user = await CreateTestUser("Test User");
        var note1 = await CreateTestNote("Hello world", DateTimeOffset.UtcNow, user.Id);
        var note2 = await CreateTestNote("Goodbye world", DateTimeOffset.UtcNow, user.Id);
        var note3 = await CreateTestNote("Hello universe", DateTimeOffset.UtcNow, user.Id);
        
        var search = "world";

        // Act
        var result = await CrudNote.Read(_context, search, CancellationToken.None);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, n => n.Text == "Hello world");
        Assert.Contains(result, n => n.Text == "Goodbye world");
        Assert.DoesNotContain(result, n => n.Text == "Hello universe");
    }
    
    [Fact]
    public async Task Read_SearchWithNoMatches_ReturnsEmpty()
    {
        // Arrange
        var user = await CreateTestUser("Test User");
        var note1 = await CreateTestNote("Hello world", DateTimeOffset.UtcNow, user.Id);
        var note2 = await CreateTestNote("Goodbye world", DateTimeOffset.UtcNow, user.Id);
        
        var search = "ne_sushestvuet";

        // Act
        var result = await CrudNote.Read(_context, search, CancellationToken.None);

        // Assert
        Assert.Empty(result);
    }
    
    [Fact]
    public async Task Read_ByExistingId_Success()
    {
        // Arrange
        var user = await CreateTestUser("Test User");
        var createdNote = await CreateTestNote("Test note", DateTimeOffset.UtcNow, user.Id);
        
        // Act
        var result = await CrudNote.Read(_context, createdNote.Id, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(createdNote.Id, result.Id);
        Assert.Equal(createdNote.Text, result.Text);
        Assert.Equal(createdNote.CreatedAt, result.CreatedAt);
        Assert.Equal(user.Id, result.UserId);
    }
    
    [Fact]
    public async Task Read_ByNonExistentId_ReturnsNull()
    {
        // Arrange
        var nonExistentId = 99999;
        
        // Act
        var result = await CrudNote.Read(_context, nonExistentId, CancellationToken.None);

        // Assert
        Assert.Null(result);
    }
    
    [Fact]
    public async Task Update_ValidNote_Success()
    {
        // Arrange
        var user = await CreateTestUser("Test User");
        var originalNote = await CreateTestNote("Original text", DateTimeOffset.UtcNow, user.Id);
        var newText = "Updated text";
        var newCreatedAt = DateTimeOffset.UtcNow.AddHours(1);
        
        // Act
        await CrudNote.Update(_context, originalNote, newText, newCreatedAt, CancellationToken.None);
        
        // Assert
        Assert.Equal(newText, originalNote.Text);
        Assert.Equal(newCreatedAt, originalNote.CreatedAt);
        
        // Verify changes in db
        var updatedNote = await _context.Notes.FindAsync(originalNote.Id);
        Assert.NotNull(updatedNote);
        Assert.Equal(newText, updatedNote.Text);
        Assert.Equal(newCreatedAt, updatedNote.CreatedAt);
        Assert.Equal(user.Id, updatedNote.UserId);
    }
    
    [Fact]
    public async Task Update_WithSameValues_ShouldNotChangeNote()
    {
        // Arrange
        var user = await CreateTestUser("Test User");
        var originalText = "Original text";
        var originalCreatedAt = DateTimeOffset.UtcNow;
        var originalNote = await CreateTestNote(originalText, originalCreatedAt, user.Id);
        
        // Act
        await CrudNote.Update(_context, originalNote, originalText, originalCreatedAt, CancellationToken.None);
        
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
        var user = await CreateTestUser("Test User");
        var originalNote = await CreateTestNote("Original text", DateTimeOffset.UtcNow, user.Id);
        var newText = "";
        var newCreatedAt = DateTimeOffset.UtcNow;
        
        // Act
        await CrudNote.Update(_context, originalNote, newText, newCreatedAt, CancellationToken.None);
        
        // Assert
        Assert.Equal(newText, originalNote.Text);
        
        var updatedNote = await _context.Notes.FindAsync(originalNote.Id);
        Assert.NotNull(updatedNote);
        Assert.Equal(newText, updatedNote.Text);
    }
    
    [Fact]
    public async Task Update_WithNullText_ShouldThrowException()
    {
        // Arrange
        var user = await CreateTestUser("Test User");
        var originalNote = await CreateTestNote("Original text", DateTimeOffset.UtcNow, user.Id);
        string? newText = null;
        var newCreatedAt = DateTimeOffset.UtcNow;
        
        // Act & Assert
        await Assert.ThrowsAsync<DbUpdateException>(() => 
            CrudNote.Update(_context, originalNote, newText!, newCreatedAt, CancellationToken.None));
    }
    
    [Fact]
    public async Task Delete_ExistingNote_Success()
    {
        // Arrange
        var user = await CreateTestUser("Test User");
        var note = await CreateTestNote("Note to delete", DateTimeOffset.UtcNow, user.Id);
        
        // Act
        await CrudNote.Delete(_context, note, CancellationToken.None);
        
        // Assert
        var deletedNote = await _context.Notes.FindAsync(note.Id);
        Assert.Null(deletedNote);
    }
    
    [Fact]
    public async Task Delete_AfterUpdate_Success()
    {
        // Arrange
        var user = await CreateTestUser("Test User");
        var note = await CreateTestNote("Original text", DateTimeOffset.UtcNow, user.Id);
        await CrudNote.Update(_context, note, "Updated text", DateTimeOffset.UtcNow, CancellationToken.None);
        
        // Act
        await CrudNote.Delete(_context, note, CancellationToken.None);
        
        // Assert
        var deletedNote = await _context.Notes.FindAsync(note.Id);
        Assert.Null(deletedNote);
    }
    
    [Fact]
    public async Task AllCrudMethods_CreateReadUpdateDelete_Success()
    {
        // Arrange
        var user = await CreateTestUser("Test User");
        
        // Act - Create
        var text = "Test note";
        var createdAt = DateTimeOffset.UtcNow;
        var createdNote = await CrudNote.Create(_context, user.Id, text, createdAt, CancellationToken.None);
        
        // Act - Read by ID
        var readNote = await CrudNote.Read(_context, createdNote.Id, CancellationToken.None);
        Assert.NotNull(readNote);
        Assert.Equal(createdNote.Id, readNote.Id);
        
        // Act - Update
        var newText = "Updated note";
        var newCreatedAt = DateTimeOffset.UtcNow.AddHours(2);
        await CrudNote.Update(_context, readNote, newText, newCreatedAt, CancellationToken.None);
        
        // Act - Read by search
        var searchResults = await CrudNote.Read(_context, "Updated", CancellationToken.None);
        Assert.Single(searchResults);
        Assert.Equal(newText, searchResults[0].Text);
        
        // Act - Delete
        await CrudNote.Delete(_context, readNote, CancellationToken.None);
        
        // Assert - Verify deletion
        var deletedNote = await CrudNote.Read(_context, readNote.Id, CancellationToken.None);
        Assert.Null(deletedNote);
        
        var finalSearchResults = await CrudNote.Read(_context, "Updated", CancellationToken.None);
        Assert.Empty(finalSearchResults);
    }
}
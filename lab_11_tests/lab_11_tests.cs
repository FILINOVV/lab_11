using lab11;

namespace lab_11_tests;

public class CrudTests : IAsyncLifetime
{
    // будем чистить БД, чтоб тесты не сломались
    public async Task InitializeAsync()
    {
        await using var db = new DataContext();
        db.Notes.RemoveRange(db.Notes);
        await db.SaveChangesAsync();
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask; // вернет пустую задачу
    }

    [Fact]
    public async Task Create_Note_Success()
    {
        // Arrange
        string text = "Тестовая заметка";
        var createdAt = DateTimeOffset.Now;

        // Act 
        var createdNote = await Crud.Create(text, createdAt);

        // Assert 
        Assert.True(createdNote.Id > 0, "ID заметки равен 0"); // проверяем Id
        Assert.Equal(text, createdNote.Text); // проверяем текст
        Assert.Equal(createdAt, createdNote.CreatedAt); // проверяем дату
    }

    [Fact]
    public async Task Read_All_WithSearch()
    {
        // Arrange
        var now = DateTimeOffset.Now;
        await Crud.Create("ironu", now);
        await Crud.Create("i dont no", now);
        await Crud.Create("i dont know", now);

        // Act
        var results = await Crud.Read("no"); // ищем по слову "no"

        // Assert
        Assert.Equal(2, results.Count); // должно быть 2 заметки
    }

    [Fact]
    public async Task Read_ById_Success()
    {
        // Arrange
        var now = DateTimeOffset.Now;
        var noteToFind = await Crud.Create("I_zametka", now);

        // Act
        var foundNote = await Crud.Read(noteToFind.Id); // ищем по Id

        // Assert
        Assert.NotNull(foundNote); // проверяем что нашли
        Assert.Equal(noteToFind.Id, foundNote.Id); // сверяем Id
        Assert.Equal("I_zametka", foundNote.Text); // сверяем текст
    }

    [Fact]
    public async Task Read_ById_NotFound_ReturnsNull()
    {
        // Act
        var foundNote = await Crud.Read(99999); // ищем несуществующий Id

        // Assert
        Assert.Null(foundNote); // должно вернуться null
    }

    [Fact]
    public async Task Update_Note_Success()
    {
        // Arrange
        var note = await Crud.Create("Старый текст", DateTimeOffset.Now);
        string newText = "Новый текст";
        var updateTime = DateTimeOffset.Now;

        // Act
        await Crud.Update(note, newText, updateTime); // обновляем
        var updatedNote = await Crud.Read(note.Id);

        // Assert
        Assert.NotNull(updatedNote); // проверяем что нашли
        Assert.Equal(newText, updatedNote.Text); // проверяем текст
        Assert.Equal(updateTime, updatedNote.CreatedAt); // проверяем дату
    }

    [Fact]
    public async Task Delete_Note_Success()
    {
        // Arrange
        var note = await Crud.Create("Заметка для удаления", DateTimeOffset.Now);

        // Act
        await Crud.Delete(note); // удаляем
        var deletedNote = await Crud.Read(note.Id);

        // Assert
        Assert.Null(deletedNote);
    }
}
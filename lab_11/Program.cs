using lab11;

Console.WriteLine("Hello, World!");
await using var db = new DataContext();
await db.Database.EnsureCreatedAsync();
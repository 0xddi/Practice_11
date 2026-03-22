namespace Practice11;
using System.Threading.Tasks;
class Program
{
    static async Task Main(string[] args)
    {
        await using var db = new DataContext();
        await db.Database.EnsureCreatedAsync();
    }
}
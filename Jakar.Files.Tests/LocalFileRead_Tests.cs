// Jakar.Extensions :: Jakar.Files.Tests
// 12/13/2026

using System.IO;
using System.Threading.Tasks;



namespace Jakar.Extensions.Tests;


/// <summary> The byte readers return exactly the file's contents (before 11.1.0 they returned MemoryStream.GetBuffer(), zero-padded, and the sync AsMemory recursed forever). </summary>
[TestFixture]
public sealed class LocalFileRead_Tests
{
    private static readonly byte[] __payload = [1, 2, 3, 4, 5, 6, 7];


    [Test] public async Task Reads_Exactly_The_File()
    {
        string path = Path.Combine(Path.GetTempPath(), $"jakar-{Guid.NewGuid():N}.bin");
        await File.WriteAllBytesAsync(path, __payload);

        try
        {
            LocalFile file = new(path);

            Assert.That(file.Read().AsBytes(),                           Is.EqualTo(__payload));
            Assert.That(file.Read().AsMemory().ToArray(),                Is.EqualTo(__payload));
            Assert.That(await file.ReadAsync().AsBytes(),                Is.EqualTo(__payload));
            Assert.That(( await file.ReadAsync().AsMemory() ).ToArray(), Is.EqualTo(__payload));
        }
        finally { File.Delete(path); }
    }


    [Test] public async Task Reads_An_Empty_File()
    {
        string path = Path.Combine(Path.GetTempPath(), $"jakar-{Guid.NewGuid():N}.bin");
        await File.WriteAllBytesAsync(path, []);

        try
        {
            LocalFile file = new(path);

            Assert.That(file.Read().AsBytes(),            Is.Empty);
            Assert.That(await file.ReadAsync().AsBytes(), Is.Empty);
        }
        finally { File.Delete(path); }
    }
}

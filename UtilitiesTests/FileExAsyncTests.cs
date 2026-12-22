using System.Diagnostics;

namespace ptr727.Utilities.Tests;

/// <summary>
/// Serializes tests that read or mutate the process-global <see cref="FileEx.Options"/> state.
/// </summary>
[CollectionDefinition("FileExOptions", DisableParallelization = true)]
public sealed class FileExOptionsCollectionDefinition { }

[Collection("FileExOptions")]
public class FileExAsyncTests
{
    [Fact]
    public async Task DeleteFileAsync_WithExistingFile_ShouldReturnTrue()
    {
        string tempFile = Path.GetTempFileName();

        try
        {
            bool result = await FileEx.DeleteFileAsync(
                tempFile,
                TestContext.Current.CancellationToken
            );

            _ = result.Should().BeTrue();
            _ = File.Exists(tempFile).Should().BeFalse();
        }
        finally
        {
            if (File.Exists(tempFile))
            {
                File.Delete(tempFile);
            }
        }
    }

    [Fact]
    public async Task DeleteDirectoryAsync_WithExistingDirectory_ShouldReturnTrue()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}");
        _ = Directory.CreateDirectory(tempDir);

        try
        {
            bool result = await FileEx.DeleteDirectoryAsync(
                tempDir,
                TestContext.Current.CancellationToken
            );

            _ = result.Should().BeTrue();
            _ = Directory.Exists(tempDir).Should().BeFalse();
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir);
            }
        }
    }

    [Fact]
    public async Task DeleteDirectoryAsync_Recursive_ShouldDeleteAllContents()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}");
        _ = Directory.CreateDirectory(tempDir);
        string subDir = Path.Combine(tempDir, "subdir");
        _ = Directory.CreateDirectory(subDir);
        string testFile = Path.Combine(subDir, "test.txt");
        await File.WriteAllTextAsync(
            testFile,
            "test content",
            TestContext.Current.CancellationToken
        );

        try
        {
            bool result = await FileEx.DeleteDirectoryAsync(
                tempDir,
                recursive: true,
                TestContext.Current.CancellationToken
            );

            _ = result.Should().BeTrue();
            _ = Directory.Exists(tempDir).Should().BeFalse();
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }

    [Fact]
    public async Task RenameFileAsync_WithValidPaths_ShouldRenameFile()
    {
        string tempFile = Path.GetTempFileName();
        string newPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.txt");

        try
        {
            bool result = await FileEx.RenameFileAsync(
                tempFile,
                newPath,
                TestContext.Current.CancellationToken
            );

            _ = result.Should().BeTrue();
            _ = File.Exists(tempFile).Should().BeFalse();
            _ = File.Exists(newPath).Should().BeTrue();
        }
        finally
        {
            if (File.Exists(tempFile))
            {
                File.Delete(tempFile);
            }
            if (File.Exists(newPath))
            {
                File.Delete(newPath);
            }
        }
    }

    [Fact]
    public async Task RenameFolderAsync_WithValidPaths_ShouldRenameFolder()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}");
        _ = Directory.CreateDirectory(tempDir);
        string newPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}");

        try
        {
            bool result = await FileEx.RenameFolderAsync(
                tempDir,
                newPath,
                TestContext.Current.CancellationToken
            );

            _ = result.Should().BeTrue();
            _ = Directory.Exists(tempDir).Should().BeFalse();
            _ = Directory.Exists(newPath).Should().BeTrue();
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir);
            }
            if (Directory.Exists(newPath))
            {
                Directory.Delete(newPath);
            }
        }
    }

    [Fact]
    public async Task WaitFileReadableAsync_WithReadableFile_ShouldReturnTrue()
    {
        string tempFile = Path.GetTempFileName();

        try
        {
            await File.WriteAllTextAsync(
                tempFile,
                "test content",
                TestContext.Current.CancellationToken
            );

            bool result = await FileEx.WaitFileReadableAsync(
                tempFile,
                TestContext.Current.CancellationToken
            );

            _ = result.Should().BeTrue();
        }
        finally
        {
            if (File.Exists(tempFile))
            {
                File.Delete(tempFile);
            }
        }
    }

    [Fact]
    public async Task CreateRandomFilledFileAsync_ShouldCreateFile()
    {
        string tempFile = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.dat");
        long fileSize = 1024 * 1024; // 1MB

        try
        {
            bool result = await FileEx.CreateRandomFilledFileAsync(
                tempFile,
                fileSize,
                TestContext.Current.CancellationToken
            );

            _ = result.Should().BeTrue();
            _ = File.Exists(tempFile).Should().BeTrue();
            _ = new FileInfo(tempFile).Length.Should().Be(fileSize);
        }
        finally
        {
            if (File.Exists(tempFile))
            {
                File.Delete(tempFile);
            }
        }
    }

    [Fact]
    public async Task CreateSparseFileAsync_ShouldCreateFile()
    {
        string tempFile = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.dat");
        long fileSize = 1024 * 1024; // 1MB

        try
        {
            bool result = await FileEx.CreateSparseFileAsync(tempFile, fileSize);

            _ = result.Should().BeTrue();
            _ = File.Exists(tempFile).Should().BeTrue();
            _ = new FileInfo(tempFile).Length.Should().Be(fileSize);
        }
        finally
        {
            if (File.Exists(tempFile))
            {
                File.Delete(tempFile);
            }
        }
    }

    [Fact]
    public async Task RetryingAsyncMethods_WithCancelledToken_ThrowBeforeTheCall()
    {
        string tempFile = Path.GetTempFileName();
        string tempDir = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}");
        _ = Directory.CreateDirectory(tempDir);
        using CancellationTokenSource cts = new();
        await cts.CancelAsync();

        try
        {
            _ = await FluentActions
                .Awaiting(() => FileEx.DeleteFileAsync(tempFile, cts.Token))
                .Should()
                .ThrowAsync<OperationCanceledException>();
            _ = await FluentActions
                .Awaiting(() => FileEx.DeleteDirectoryAsync(tempDir, cts.Token))
                .Should()
                .ThrowAsync<OperationCanceledException>();
            _ = await FluentActions
                .Awaiting(() => FileEx.RenameFileAsync(tempFile, tempFile + ".new", cts.Token))
                .Should()
                .ThrowAsync<OperationCanceledException>();
            _ = await FluentActions
                .Awaiting(() => FileEx.RenameFolderAsync(tempDir, tempDir + "New", cts.Token))
                .Should()
                .ThrowAsync<OperationCanceledException>();
            _ = await FluentActions
                .Awaiting(() => FileEx.WaitFileReadableAsync(tempFile, cts.Token))
                .Should()
                .ThrowAsync<OperationCanceledException>();

            _ = File.Exists(tempFile).Should().BeTrue();
            _ = Directory.Exists(tempDir).Should().BeTrue();
        }
        finally
        {
            File.Delete(tempFile);
            Directory.Delete(tempDir);
        }
    }

    [Fact]
    public async Task DeleteDirectoryAsync_CancelledDuringRetryDelay_Throws()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}");
        _ = Directory.CreateDirectory(tempDir);
        string tempFile = Path.Combine(tempDir, "file.txt");
        await File.WriteAllTextAsync(tempFile, "x", TestContext.Current.CancellationToken);
        int retryCount = FileEx.Options.RetryCount;
        int retryWaitTime = FileEx.Options.RetryWaitTime;
        using CancellationTokenSource cts = new();

        try
        {
            FileEx.Options.RetryCount = 3;
            FileEx.Options.RetryWaitTime = 30;
            cts.CancelAfter(TimeSpan.FromMilliseconds(200));
            Stopwatch watch = Stopwatch.StartNew();

            _ = await FluentActions
                .Awaiting(() => FileEx.DeleteDirectoryAsync(tempDir, cts.Token))
                .Should()
                .ThrowAsync<OperationCanceledException>();

            _ = watch.Elapsed.Should().BeLessThan(TimeSpan.FromSeconds(20));
            _ = Directory.Exists(tempDir).Should().BeTrue();
        }
        finally
        {
            FileEx.Options.RetryCount = retryCount;
            FileEx.Options.RetryWaitTime = retryWaitTime;
            Directory.Delete(tempDir, true);
        }
    }

    [Fact]
    public async Task AsyncMethods_CancelledThroughOptions_ThrowWithoutTouchingFiles()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}");
        _ = Directory.CreateDirectory(tempDir);
        string tempFile = Path.Combine(tempDir, "file.txt");
        await File.WriteAllTextAsync(tempFile, "x", TestContext.Current.CancellationToken);
        CancellationToken original = FileEx.Options.Cancel;
        using CancellationTokenSource cts = new();
        await cts.CancelAsync();

        try
        {
            FileEx.Options.Cancel = cts.Token;

            _ = await FluentActions
                .Awaiting(() => FileEx.DeleteDirectoryAsync(tempDir))
                .Should()
                .ThrowAsync<OperationCanceledException>();
            _ = await FluentActions
                .Awaiting(() => FileEx.DeleteInsideDirectoryAsync(tempDir))
                .Should()
                .ThrowAsync<OperationCanceledException>();
            _ = await FluentActions
                .Awaiting(() => FileEx.RenameFileAsync(tempFile, tempFile + ".new"))
                .Should()
                .ThrowAsync<OperationCanceledException>();
            _ = await FluentActions
                .Awaiting(() => FileEx.RenameFolderAsync(tempDir, tempDir + "New"))
                .Should()
                .ThrowAsync<OperationCanceledException>();
            _ = await FluentActions
                .Awaiting(() => FileEx.CreateRandomFilledFileAsync(tempFile + ".rnd", 1024))
                .Should()
                .ThrowAsync<OperationCanceledException>();

            _ = File.Exists(tempFile).Should().BeTrue();
            _ = File.Exists(tempFile + ".rnd").Should().BeFalse();
        }
        finally
        {
            FileEx.Options.Cancel = original;
            Directory.Delete(tempDir, true);
        }
    }

    [Fact]
    public async Task DeleteFileAsync_CancelledTokenInTestNoModify_Throws()
    {
        using CancellationTokenSource cts = new();
        await cts.CancelAsync();

        try
        {
            FileEx.Options.TestNoModify = true;

            _ = await FluentActions
                .Awaiting(() => FileEx.DeleteFileAsync("unused.tmp", cts.Token))
                .Should()
                .ThrowAsync<OperationCanceledException>();
        }
        finally
        {
            FileEx.Options.TestNoModify = false;
        }
    }

    [Fact]
    public async Task CreateRandomFilledFileAsync_CancelledToken_ThrowsWithoutCreatingFile()
    {
        string tempFile = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}");
        using CancellationTokenSource cts = new();
        await cts.CancelAsync();

        _ = await FluentActions
            .Awaiting(() => FileEx.CreateRandomFilledFileAsync(tempFile, 0, cts.Token))
            .Should()
            .ThrowAsync<OperationCanceledException>();
        _ = File.Exists(tempFile).Should().BeFalse();
    }

    [Fact]
    public async Task DeleteInsideDirectoryAsync_CancelledTokenOnEmptyDirectory_Throws()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}");
        _ = Directory.CreateDirectory(tempDir);
        using CancellationTokenSource cts = new();
        await cts.CancelAsync();

        try
        {
            _ = await FluentActions
                .Awaiting(() => FileEx.DeleteInsideDirectoryAsync(tempDir, cts.Token))
                .Should()
                .ThrowAsync<OperationCanceledException>();
        }
        finally
        {
            Directory.Delete(tempDir);
        }
    }

    [Fact]
    public async Task RetryingAsyncMethods_CancelledThroughOptions_Throw()
    {
        string tempFile = Path.GetTempFileName();
        CancellationToken original = FileEx.Options.Cancel;
        using CancellationTokenSource cts = new();
        await cts.CancelAsync();

        try
        {
            FileEx.Options.Cancel = cts.Token;

            _ = await FluentActions
                .Awaiting(() =>
                    FileEx.DeleteFileAsync(tempFile, TestContext.Current.CancellationToken)
                )
                .Should()
                .ThrowAsync<OperationCanceledException>();
            _ = await FluentActions
                .Awaiting(() =>
                    FileEx.WaitFileReadableAsync(tempFile, TestContext.Current.CancellationToken)
                )
                .Should()
                .ThrowAsync<OperationCanceledException>();
            _ = File.Exists(tempFile).Should().BeTrue();
        }
        finally
        {
            FileEx.Options.Cancel = original;
            File.Delete(tempFile);
        }
    }

    [Fact]
    public async Task DeleteDirectoryAsync_IoFailure_ReturnsFalseWithoutThrowing()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}");
        _ = Directory.CreateDirectory(tempDir);
        await File.WriteAllTextAsync(
            Path.Combine(tempDir, "file.txt"),
            "x",
            TestContext.Current.CancellationToken
        );
        int retryCount = FileEx.Options.RetryCount;
        int retryWaitTime = FileEx.Options.RetryWaitTime;

        try
        {
            FileEx.Options.RetryCount = 1;
            FileEx.Options.RetryWaitTime = 0;

            bool result = await FileEx.DeleteDirectoryAsync(
                tempDir,
                TestContext.Current.CancellationToken
            );

            _ = result.Should().BeFalse();
        }
        finally
        {
            FileEx.Options.RetryCount = retryCount;
            FileEx.Options.RetryWaitTime = retryWaitTime;
            Directory.Delete(tempDir, true);
        }
    }

    [Fact]
    public async Task DeleteInsideDirectoryAsync_ShouldDeleteContentsOnly()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}");
        _ = Directory.CreateDirectory(tempDir);
        string testFile = Path.Combine(tempDir, "test.txt");
        await File.WriteAllTextAsync(
            testFile,
            "test content",
            TestContext.Current.CancellationToken
        );

        try
        {
            bool result = await FileEx.DeleteInsideDirectoryAsync(
                tempDir,
                TestContext.Current.CancellationToken
            );

            _ = result.Should().BeTrue();
            _ = Directory.Exists(tempDir).Should().BeTrue(); // Directory should still exist
            _ = File.Exists(testFile).Should().BeFalse(); // But file should be gone
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }

    [Fact]
    public async Task DeleteInsideDirectoryAsync_UnreadableDirectory_ReturnsFalse()
    {
        if (OperatingSystem.IsWindows())
        {
            Assert.Skip("Unix file modes are not available on Windows.");
            return;
        }
        Assert.SkipWhen(Environment.IsPrivilegedProcess, "Root ignores directory permissions.");

        DirectoryInfo tempDir = Directory.CreateTempSubdirectory();
        UnixFileMode original = tempDir.UnixFileMode;

        try
        {
            tempDir.UnixFileMode = UnixFileMode.None;

            bool result = await FileEx.DeleteInsideDirectoryAsync(
                tempDir.FullName,
                TestContext.Current.CancellationToken
            );

            _ = result.Should().BeFalse();
        }
        finally
        {
            tempDir.UnixFileMode = original;
            tempDir.Delete(recursive: true);
        }
    }
}

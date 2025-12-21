namespace DustInTheWind.DoxDb.DoxFileSystem;

/// <summary>
/// A stream wrapper that creates a backup of the target file and supports commit/rollback operations.
/// When committed, the backup is deleted. When rolled back, the backup is restored.
/// </summary>
public class TransactionalStream : Stream
{
    private readonly string filePath;
    private readonly string backupPath;
    private readonly FileStream underlyingStream;
    private bool isDisposed;
    private bool isCommitted;
    private bool isRolledBack;

    public TransactionalStream(string filePath)
    {
        this.filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
        backupPath = filePath + ".backup";

        if (File.Exists(filePath))
            File.Copy(filePath, backupPath, overwrite: true);

        underlyingStream = File.Open(filePath, FileMode.Create, FileAccess.Write);
    }

    /// <summary>
    /// Commits the changes and deletes the backup file.
    /// </summary>
    public void Commit()
    {
        if (isDisposed)
            throw new ObjectDisposedException(nameof(TransactionalStream));

        if (isCommitted)
            return;

        if (isRolledBack)
            throw new InvalidOperationException("Cannot commit after rollback.");

        underlyingStream.Flush();
        isCommitted = true;

        if (File.Exists(backupPath))
            File.Delete(backupPath);
    }

    /// <summary>
    /// Rolls back the changes and restores the backup file.
    /// </summary>
    public void Rollback()
    {
        if (isDisposed)
            throw new ObjectDisposedException(nameof(TransactionalStream));

        if (isRolledBack)
            return;

        if (isCommitted)
            throw new InvalidOperationException("Cannot rollback after commit.");

        isRolledBack = true;

        underlyingStream.Close();

        if (File.Exists(backupPath))
        {
            File.Copy(backupPath, filePath, overwrite: true);
            File.Delete(backupPath);
        }
        else
        {
            // If no backup exists, delete the file (it was a new file)

            if (File.Exists(filePath))
                File.Delete(filePath);
        }
    }

    public override bool CanRead => false;

    public override bool CanSeek => underlyingStream.CanSeek;

    public override bool CanWrite => underlyingStream.CanWrite;

    public override long Length => underlyingStream.Length;

    public override long Position
    {
        get => underlyingStream.Position;
        set => underlyingStream.Position = value;
    }

    public override void Flush()
    {
        underlyingStream.Flush();
    }

    public override int Read(byte[] buffer, int offset, int count)
    {
        throw new NotSupportedException("BackupStream does not support reading.");
    }

    public override long Seek(long offset, SeekOrigin origin)
    {
        return underlyingStream.Seek(offset, origin);
    }

    public override void SetLength(long value)
    {
        underlyingStream.SetLength(value);
    }

    public override void Write(byte[] buffer, int offset, int count)
    {
        if (isRolledBack)
            throw new InvalidOperationException("Cannot write after rollback.");

        underlyingStream.Write(buffer, offset, count);
    }

    public override async Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        if (isRolledBack)
            throw new InvalidOperationException("Cannot write after rollback.");

        await underlyingStream.WriteAsync(buffer, offset, count, cancellationToken);
    }

    public override async ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
    {
        if (isRolledBack)
            throw new InvalidOperationException("Cannot write after rollback.");

        await underlyingStream.WriteAsync(buffer, cancellationToken);
    }

    protected override void Dispose(bool disposing)
    {
        if (isDisposed)
            return;

        if (disposing)
        {
            // If neither committed nor rolled back, treat as rollback
            if (!isCommitted && !isRolledBack)
            {
                try
                {
                    Rollback();
                }
                catch
                {
                    // Suppress exceptions during disposal
                }
            }
            else if (!isRolledBack)
            {
                underlyingStream.Dispose();
            }
        }

        isDisposed = true;
        base.Dispose(disposing);
    }

    public override async ValueTask DisposeAsync()
    {
        if (isDisposed)
            return;

        // If neither committed nor rolled back, treat as rollback
        if (!isCommitted && !isRolledBack)
        {
            try
            {
                Rollback();
            }
            catch
            {
                // Suppress exceptions during disposal
            }
        }
        else if (!isRolledBack)
        {
            await underlyingStream.DisposeAsync();
        }

        isDisposed = true;
        await base.DisposeAsync();
    }
}

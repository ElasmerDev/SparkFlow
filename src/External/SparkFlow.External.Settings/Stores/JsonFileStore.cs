// -----------------------------------------------------------------------------
// File: JsonFileStore.cs
// Path: ./src/External/SparkFlow.External.Settings/Stores/JsonFileStore.cs
// Summary:
//   Provides atomic JSON file persistence for arbitrary document types.
//
// Responsibilities:
//   - Load and save JSON documents with backup-aware recovery
//   - Support nullable try-load flows for optional local state
//   - Reuse the same disk persistence behavior across SparkFlow applications
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace SettingsStore.Stores;

public sealed class JsonFileStore<TDocument> where TDocument : class
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _serializerOptions;
    private readonly SemaphoreSlim _gate = new(1, 1);

    public JsonFileStore(string filePath, JsonSerializerOptions? serializerOptions = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        _filePath = filePath;
        _serializerOptions = serializerOptions ?? new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            WriteIndented = true
        };
    }

    public string FilePath => _filePath;

    public TDocument? TryLoad()
    {
        return TryLoadAsync().GetAwaiter().GetResult();
    }

    public async Task<TDocument?> TryLoadAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);

        try
        {
            if (!File.Exists(_filePath))
            {
                return null;
            }

            return await TryReadDocumentAsync(_filePath, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _gate.Release();
        }
    }

    public TDocument LoadOrCreate(Func<TDocument> createDefault)
    {
        return LoadOrCreateAsync(createDefault).GetAwaiter().GetResult();
    }

    public async Task<TDocument> LoadOrCreateAsync(
        Func<TDocument> createDefault,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(createDefault);

        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);

        try
        {
            var existing = File.Exists(_filePath)
                ? await TryReadDocumentAsync(_filePath, cancellationToken).ConfigureAwait(false)
                : null;

            if (existing != null)
            {
                return existing;
            }

            var backupPath = _filePath + ".bak";
            if (File.Exists(backupPath))
            {
                var backup = await TryReadDocumentAsync(backupPath, cancellationToken).ConfigureAwait(false);
                if (backup != null)
                {
                    await WriteDocumentCoreAsync(backup, cancellationToken).ConfigureAwait(false);
                    return backup;
                }
            }

            BackupCorruptFile();

            var created = createDefault();
            await WriteDocumentCoreAsync(created, cancellationToken).ConfigureAwait(false);
            return created;
        }
        finally
        {
            _gate.Release();
        }
    }

    public void Save(TDocument document)
    {
        SaveAsync(document).GetAwaiter().GetResult();
    }

    public async Task SaveAsync(TDocument document, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(document);

        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);

        try
        {
            await WriteDocumentCoreAsync(document, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<TDocument?> TryReadDocumentAsync(string path, CancellationToken cancellationToken)
    {
        try
        {
            await using var stream = File.OpenRead(path);
            return await JsonSerializer.DeserializeAsync<TDocument>(stream, _serializerOptions, cancellationToken)
                .ConfigureAwait(false);
        }
        catch
        {
            return null;
        }
    }

    private async Task WriteDocumentCoreAsync(TDocument document, CancellationToken cancellationToken)
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var temporaryPath = _filePath + ".tmp";

        await using (var stream = File.Create(temporaryPath))
        {
            await JsonSerializer.SerializeAsync(stream, document, _serializerOptions, cancellationToken)
                .ConfigureAwait(false);
        }

        if (File.Exists(_filePath))
        {
            var backupPath = _filePath + ".bak";

            try
            {
                File.Replace(temporaryPath, _filePath, backupPath, ignoreMetadataErrors: true);
            }
            catch
            {
                File.Copy(temporaryPath, _filePath, overwrite: true);
                File.Delete(temporaryPath);
            }
        }
        else
        {
            File.Move(temporaryPath, _filePath);
        }
    }

    private void BackupCorruptFile()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                return;
            }

            var directory = Path.GetDirectoryName(_filePath) ?? ".";
            var name = Path.GetFileNameWithoutExtension(_filePath);
            var extension = Path.GetExtension(_filePath);
            var timestamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
            var corruptPath = Path.Combine(directory, $"{name}.corrupt_{timestamp}{extension}");

            File.Copy(_filePath, corruptPath, overwrite: true);
        }
        catch
        {
            // best-effort
        }
    }
}

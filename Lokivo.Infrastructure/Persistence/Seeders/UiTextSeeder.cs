using System.Text.Json;
using Lokivo.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Lokivo.Infrastructure.Persistence.Seeders;

public static class UiTextSeeder
{
    public static async Task SeedAsync(LokivoDbContext context)
    {
        var directory = Path.Combine(
            AppContext.BaseDirectory, "Persistence", "Seeders", "UiTexts");

        var existingKeys = (await context.UiTexts
            .Select(text => text.Key)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var file in Directory.EnumerateFiles(directory, "*.json").OrderBy(file => file))
        {
            await using var stream = File.OpenRead(file);
            var texts = await JsonSerializer
                .DeserializeAsync<Dictionary<string, string>>(stream)
                ?? throw new InvalidDataException($"Brak tekstów w pliku {file}.");

            foreach (var (key, value) in texts)
            {
                if (existingKeys.Add(key))
                {
                    context.UiTexts.Add(new UiText { Key = key, Value = value });
                }
            }
        }

        await context.SaveChangesAsync();
    }
}
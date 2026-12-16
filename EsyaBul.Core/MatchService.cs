using System.Globalization;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace EsyaBul.Core;

public sealed record ItemMatch(ItemRecord Item, double Similarity);

public sealed class MatchService
{
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");
    private readonly MLContext ml = new(seed: 1);

    public IReadOnlyList<ItemMatch> FindMatches(ItemRecord selected, IEnumerable<ItemRecord> records)
    {
        if (selected.Kind != RecordKind.Lost || selected.Status != RecordStatus.Open)
            return [];

        var candidates = records.Where(item => item.Kind == RecordKind.Found &&
                                               item.Status == RecordStatus.Open &&
                                               item.CategoryId == selected.CategoryId).ToList();
        if (candidates.Count == 0)
            return [];

        var samples = new[] { selected }.Concat(candidates).Select(item => new TextSample
        {
            Text = $"{item.Title} {item.Description}".ToLower(Turkish)
        });
        var data = ml.Data.LoadFromEnumerable(samples);
        var estimator = ml.Transforms.Text.FeaturizeText(nameof(FeatureRow.Features), nameof(TextSample.Text));
        var transformed = estimator.Fit(data).Transform(data);
        var vectors = ml.Data.CreateEnumerable<FeatureRow>(transformed, reuseRowObject: false).ToArray();
        var query = vectors[0].Features.DenseValues().ToArray();

        return candidates.Select((item, index) => new ItemMatch(item, CosineSimilarity(query, vectors[index + 1].Features)))
            .Where(match => match.Similarity >= 0.1)
            .OrderByDescending(match => match.Similarity)
            .ThenByDescending(match => match.Item.EventDate)
            .ThenBy(match => match.Item.Id)
            .Take(3)
            .ToList();
    }

    private static double CosineSimilarity(float[] query, VBuffer<float> candidate)
    {
        double dotProduct = 0;
        double queryMagnitude = 0;
        double candidateMagnitude = 0;
        var index = 0;
        foreach (var value in candidate.DenseValues())
        {
            dotProduct += query[index] * value;
            queryMagnitude += query[index] * query[index];
            candidateMagnitude += value * value;
            index++;
        }

        var denominator = Math.Sqrt(queryMagnitude * candidateMagnitude);
        return denominator == 0 ? 0 : Math.Clamp(dotProduct / denominator, 0, 1);
    }

    private sealed class TextSample
    {
        public string Text { get; init; } = "";
    }

    private sealed class FeatureRow
    {
        public VBuffer<float> Features { get; set; }
    }
}

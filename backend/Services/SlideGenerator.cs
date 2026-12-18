using System.Text.RegularExpressions;
using Backend.Models;

namespace Backend.Services;

// Tag 1: einfache Textaufteilung ohne KI (Tag 2 kommt hier die KI rein)
public static partial class SlideGenerator
{
    private const int MaxBulletsPerSlide = 5;
    private const int MaxTitleWords = 6;

    public static List<Slide> Generate(string text, int slideCount)
    {
        var sentences = SentenceSplit().Split(text.Trim())
            .Select(s => s.Trim())
            .Where(s => s.Length > 0)
            .ToList();

        // Nicht mehr Folien als Sätze erzeugen
        var count = Math.Min(slideCount, sentences.Count);
        var slides = new List<Slide>(count);

        for (var i = 0; i < count; i++)
        {
            // Sätze gleichmäßig auf die Folien verteilen
            var start = i * sentences.Count / count;
            var end = (i + 1) * sentences.Count / count;
            var chunk = sentences.GetRange(start, end - start);

            var title = MakeTitle(chunk[0]);
            var bullets = chunk.Take(MaxBulletsPerSlide).ToList();
            slides.Add(new Slide(title, bullets));
        }

        return slides;
    }

    private static string MakeTitle(string sentence)
    {
        var words = sentence.TrimEnd('.', '!', '?').Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var title = string.Join(' ', words.Take(MaxTitleWords));
        return words.Length > MaxTitleWords ? title + " …" : title;
    }

    // Trennt nach Satzende-Zeichen oder Zeilenumbrüchen
    [GeneratedRegex(@"(?<=[.!?])\s+|\r?\n+")]
    private static partial Regex SentenceSplit();
}

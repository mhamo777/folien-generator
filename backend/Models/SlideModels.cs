namespace Backend.Models;

// Anfrage: Rohtext + gewünschte Folienanzahl
public record SlideRequest(string Text, int SlideCount);

// Eine Folie: Titel + Stichpunkte (entspricht frontend/src/app/slide.ts)
public record Slide(string Title, List<string> Bullets);

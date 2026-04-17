namespace DataSeeder;

public static class PolishTexts
{
    private static readonly Random Random = new();

    private static readonly string[] Words =
    [
        "praca", "dom", "nauka", "zakupy", "wydatki", "czas wolny", "spotkania", "pomysły",
        "książki", "filmy", "zapamiętać", "słówka", "dziennik wdzięczności", "sport", "jedzenie",
        "self-care", "sen", "projekt", "zadanie", "raport", "analiza", "plan", "cel", "deadline",
        "spotkanie", "telefon", "email", "dokument", "prezentacja", "spotkanie", "szkolenie",
        "konferencja", "webinar", "spotkanie z klientem", "przegląd", "audyt", "testy", "deploy",
        "refaktoryzacja", "dokumentacja", "kod", "baza danych", "API", "frontend", "backend",
        "design", "UX", "UI", "testy", "CI/CD", "git", "commit", "pull request", "merge",
        "review", "sprint", "planowanie", "retrospektywa", "daily", "standup", "demo", "release",
        "hotfix", "bug", "feature", "improvement", "refactor", "chore", "docs", "style", "perf",
        "test", "build", "deploy", "monitoring", "logging", "alerting", "metrics", "tracing",
        "debugging", "profiling", "optimization", "scaling", "caching", "load balancing", "CDN",
        "database", "migration", "seeding", "backup", "restore", "security", "authentication",
        "authorization", "encryption", "hashing", "salting", "token", "session", "cookie",
        "localStorage", "sessionStorage", "IndexedDB", "WebSQL", "Service Worker", "PWA",
        "responsive", "mobile-first", "desktop", "tablet", "phone", "watch", "TV", "IoT"
    ];

    private static readonly string[] Quotes =
    [
        "Nie ma tego złego, co by na dobre nie wyszło.",
        "Apetyt rośnie w miarę jedzenia.",
        "Co nas nie zabije, to nas wzmocni.",
        "Fortuna sprzyja odważnym.",
        "Gdzie dwóch się bije, tam trzeci korzysta.",
        "Jak się zapowiada, tak się kończy.",
        "Kto pyta, nie błądzi.",
        "Lepszy wróbel w garści niż gołąb na dachu.",
        "Mądry Polak po szkodzie.",
        "Nauka to nie skarb, ale trzeba go zdobyć.",
        "Prawdziwa przyjaźń to skarb, który nie ma ceny.",
        "Raz się żyje.",
        "Słowa są wiatrem, czyny są kamieniem.",
        "Szczerość to klucz do serca.",
        "Tylko krok dzieli od marzeń do rzeczywistości.",
        "Uśmiech to najkrótsza droga do drugiego człowieka.",
        "Wiedza to potęga.",
        "Wytrwałość to klucz do sukcesu.",
        "Zawsze patrz w przyszłość z nadzieją.",
        "Życie to nie sprint, to maraton.",
        "Bez pracy nie ma kołaczy.",
        "Czas to pieniądz.",
        "Darowanemu koniowi w zęby się nie zagląda.",
        "Dość powiedzieć: mam to.",
        "Grono się rozrasta, gdy wino ląduje.",
        "Jak cię widzą, tak cię piszą.",
        "Kto rano wstaje, temu dzień długi.",
        "Lepszy ryba niż nic.",
        "Mądry się po szkodzie uczy.",
        "Nie wszystko złoto, co się świeci.",
        "Oko za oko, ząb za ząb.",
        "Prawda w oczy kole.",
        "Raz na ruski rok.",
        "Słowa nie czują, a człowiek czuje.",
        "Tyle o ile.",
        "Ucz się błędach cudzych.",
        "Wszystko dobre, co się dobrze kończy.",
        "Zagadka to zagadka.",
        "Żyj tak, jakby każdy dzień był ostatnim."
    ];

    private static readonly string[] Titles =
    [
        "Spotkanie z {0}",
        "Zadanie: {0}",
        "Projekt {0}",
        "Analiza {0}",
        "Raport z {0}",
        "Plan na {0}",
        "Cel: {0}",
        "Deadline dla {0}",
        "Przegląd {0}",
        "Audyt {0}",
        "Testy {0}",
        "Deploy {0}",
        "Dokumentacja {0}",
        "Spotkanie z klientem: {0}",
        "Szkolenie: {0}",
        "Konferencja: {0}",
        "Webinar: {0}",
        "Spotkanie zespołu: {0}",
        "Daily: {0}",
        "Standup: {0}",
        "Demo: {0}",
        "Release: {0}",
        "Hotfix: {0}",
        "Bug fix: {0}",
        "Feature: {0}",
        "Improvement: {0}",
        "Refactor: {0}",
        "Chore: {0}",
        "Docs: {0}",
        "Style: {0}",
        "Perf: {0}",
        "Test: {0}",
        "Build: {0}",
        "Deploy: {0}",
        "Monitoring: {0}",
        "Logging: {0}",
        "Alerting: {0}",
        "Metrics: {0}",
        "Tracing: {0}",
        "Debugging: {0}",
        "Profiling: {0}",
        "Optimization: {0}",
        "Scaling: {0}",
        "Caching: {0}",
        "Load balancing: {0}",
        "CDN: {0}",
        "Database: {0}",
        "Migration: {0}",
        "Seeding: {0}",
        "Backup: {0}",
        "Restore: {0}",
        "Security: {0}",
        "Authentication: {0}",
        "Authorization: {0}",
        "Encryption: {0}",
        "Hashing: {0}",
        "Salting: {0}",
        "Token: {0}",
        "Session: {0}",
        "Cookie: {0}"
    ];

    public static string GetRandomWord()
    {
        return Words[Random.Next(Words.Length)];
    }

    public static string GetRandomQuote()
    {
        return Quotes[Random.Next(Quotes.Length)];
    }

    public static string GetRandomTitle()
    {
        var template = Titles[Random.Next(Titles.Length)];
        var word = GetRandomWord();
        return string.Format(template, word);
    }

    public static string GetRandomBody(int minWords = 5, int maxWords = 20)
    {
        var wordCount = Random.Next(minWords, maxWords + 1);
        var words = new List<string>();

        for (var i = 0; i < wordCount; i++) words.Add(GetRandomWord());

        return string.Join(" ", words);
    }

    public static string GetRandomDescription(int minWords = 3, int maxWords = 15)
    {
        var wordCount = Random.Next(minWords, maxWords + 1);
        var words = new List<string>();

        for (var i = 0; i < wordCount; i++) words.Add(GetRandomWord());

        return string.Join(" ", words);
    }
}

# DebugLogger - Systém podmíněného logování

## Popis
DebugLogger je systém pro podmíněné logování, který nahrazuje všechny `Console.WriteLine` v projektu SORGAIR. Umožňuje filtrovat výpisy podle kategorií.

## Použití

### Základní použití
```csharp
// Místo Console.WriteLine("zpráva")
DebugLogger.Log(DebugCategory.LED_CLOCK, "zpráva");

// Místo Console.WriteLine("hodnota: " + promenna)
DebugLogger.Log(DebugCategory.SQL, "hodnota: " + promenna);
```

### Dostupné kategorie
- `LED_CLOCK` - AT příkazy a komunikace s LED hodinami
- `SQL` - SQL dotazy a databázové operace
- `VARIABLES` - Proměnné a jejich hodnoty
- `GENERAL` - Obecné logy
- `TIMER` - Časovače a stopwatch
- `AUDIO` - Audio přehrávání
- `SERIAL_PORT` - Sériová komunikace
- `HARDWARE` - Hardwarové operace
- `PLAYER` - Operace se závodníky
- `ROUND` - Operace s koly
- `SCORE` - Skóre a výsledky
- `CONTEST` - Nastavení soutěže
- `TEAM` - Týmové operace

## Zapínání/vypínání kategorií

### V kódu DebugLogger.cs
V souboru `HH6C\Helper\DebugLogger.cs` na řádcích 33-46 jsou definovány výchozí stavy kategorií:

```csharp
private static Dictionary<DebugCategory, bool> _debugFlags = new Dictionary<DebugCategory, bool>
{
    { DebugCategory.SQL, false },
    { DebugCategory.LED_CLOCK, true },  // Aktuálně povoleno
    { DebugCategory.VARIABLES, false },
    // ... další kategorie
};
```

Změnou `true`/`false` můžete povolit/zakázat konkrétní kategorie.

### Dynamicky za běhu
```csharp
// Zapnutí kategorie
DebugLogger.Enable(DebugCategory.LED_CLOCK);

// Vypnutí kategorie
DebugLogger.Disable(DebugCategory.SQL);

// Zapnutí více kategorií najednou
DebugLogger.EnableMultiple(DebugCategory.LED_CLOCK, DebugCategory.HARDWARE);

// Vypnutí všech kategorií
DebugLogger.DisableAll();

// Zapnutí všech kategorií
DebugLogger.EnableAll();
```

## Příklad: Zobrazení pouze AT příkazů pro LED CLOCK

V souboru `DebugLogger.cs` nastavte:
```csharp
{ DebugCategory.LED_CLOCK, true },  // Zapnuto
{ DebugCategory.SQL, false },       // Vypnuto
{ DebugCategory.GENERAL, false },   // Vypnuto
// ... ostatní na false
```

Nebo za běhu:
```csharp
DebugLogger.DisableAll();
DebugLogger.Enable(DebugCategory.LED_CLOCK);
```

## Výhody
- ✅ Snadné zapínání/vypínání logů podle typu
- ✅ Přehlednější výstup s označením kategorie `[LED_CLOCK] zpráva`
- ✅ Možnost dynamického přepínání za běhu
- ✅ Jeden centrální bod pro správu logování

## Poznámky
- Všechny `Console.WriteLine` v projektu byly automaticky nahrazeny za `DebugLogger.Log`
- Výchozí kategorie je `GENERAL` tam, kde nebylo možné určit specifičtější kategorii
- Pro LED CLOCK AT příkazy je použita kategorie `LED_CLOCK`
- SQL dotazy používají kategorii `SQL`

# DEBUG SYSTEM - Dokumentace

## Přehled

Projekt nyní obsahuje centralizovaný systém pro řízení debug výpisů do konzole. 
Všechny debug výpisy jsou řízeny globálními flagy v `MODEL_ViewModel.cs`.

## Debug Flagy

V souboru `HH6C\Model\MODEL_ViewModel.cs` na začátku třídy `MODEL_ViewModel` jsou definovány následující debug flagy:

```csharp
public static int DEBUG_CLOCK = 1;      // Debug výpisy pro hodiny/časovače
public static int DEBUG_SOUND = 0;      // Debug výpisy pro zvuky
public static int DEBUG_SQL = 0;        // Debug výpisy pro SQL operace
public static int DEBUG_SERIAL = 1;     // Debug výpisy pro sériovou komunikaci
public static int DEBUG_GENERAL = 0;    // Debug výpisy obecné
```

### Použití

- **Hodnota `1`** = Debug výpisy **ZAPNUTY** pro danou kategorii
- **Hodnota `0`** = Debug výpisy **VYPNUTY** pro danou kategorii

## Kategorie Debug Výpisů

### 1. DEBUG_CLOCK (Hodiny/Časovače)
Řídí výpisy související s LED hodinami a časovači:
- AT příkazy pro LED hodiny (AT1+CNT, AT1+CNTSET, AT1+CNTO2, atd.)
- Staré hodiny (binární protokol)
- Změny času, směru odpočtu, vytváření/mazání časovačů

**Příklad výstupu:**
```
[LED] AT1+CNTSET=0,300
[LED] AT1+CNTO2=0,18
[LED_OLD] CLOCK_SET_DIRECTION: direction=2 (DOWN)
```

### 2. DEBUG_SOUND (Zvuky)
Řídí výpisy související se zvuky a audio:
- Přehrávání zvukových souborů
- Načítání audio dat
- Změny hlasitosti
- Audio události

**Použití v kódu:**
```csharp
if (MODEL_ViewModel.DEBUG_SOUND == 1) 
    Console.WriteLine("[SOUND] Playing audio file: " + filename);
```

### 3. DEBUG_SQL (SQL Operace)
Řídí výpisy související s databázovými operacemi:
- SQL dotazy (SELECT, INSERT, UPDATE, DELETE)
- Databázové chyby
- Připojení k databázi

**Použití v kódu:**
```csharp
if (MODEL_ViewModel.DEBUG_SQL == 1) 
    Console.WriteLine("[SQL] Executing: " + sqlQuery);
```

### 4. DEBUG_SERIAL (Sériová komunikace)
Řídí výpisy související se sériovou komunikací:
- Odesílání dat na sériový port
- Příjem dat ze sériového portu
- Stav portu (blokování/odblokování)
- Chyby komunikace

**Příklad výstupu:**
```
Zapisuji na seriový port pouze pokud je pripojeno:AT1+TEXT=...
serialport_blocked:False
NONBLOCKED NONBLoCKED NONBLOCKED
---------BLOCKING SERIAL PORT--------
```

### 5. DEBUG_GENERAL (Obecné)
Řídí obecné debug výpisy, které nepatří do žádné z výše uvedených kategorií:
- Změny stavu aplikace
- Události UI
- Ostatní informace

**Použití v kódu:**
```csharp
if (MODEL_ViewModel.DEBUG_GENERAL == 1) 
    Console.WriteLine("[GENERAL] Application state changed");
```

## Jak Používat Debug Flagy v Kódu

### Pro nové výpisy

Při přidávání nových `Console.WriteLine` výpisů použijte tento vzor:

```csharp
// Pro hodiny/časovače
if (MODEL_ViewModel.DEBUG_CLOCK == 1) 
    Console.WriteLine("[CLOCK] Your message here");

// Pro zvuky
if (MODEL_ViewModel.DEBUG_SOUND == 1) 
    Console.WriteLine("[SOUND] Your message here");

// Pro SQL
if (MODEL_ViewModel.DEBUG_SQL == 1) 
    Console.WriteLine("[SQL] Your message here");

// Pro sériovou komunikaci
if (MODEL_ViewModel.DEBUG_SERIAL == 1) 
    Console.WriteLine("[SERIAL] Your message here");

// Pro obecné
if (MODEL_ViewModel.DEBUG_GENERAL == 1) 
    Console.WriteLine("[GENERAL] Your message here");
```

### Prefix značek

Pro lepší čitelnost výstupů používejte prefixové značky:
- `[LED]` - nové LED hodiny (AT příkazy)
- `[LED_OLD]` - staré LED hodiny (binární protokol)
- `[SOUND]` - zvuky
- `[SQL]` - databáze
- `[SERIAL]` - sériová komunikace
- `[GENERAL]` - obecné

## Změna Debug Nastavení

### Během vývoje

Změňte hodnoty přímo v `MODEL_ViewModel.cs`:

```csharp
public static int DEBUG_CLOCK = 1;    // Zapnuto
public static int DEBUG_SOUND = 1;    // Zapnuto
public static int DEBUG_SQL = 1;      // Zapnuto
```

### V runtime (budoucí rozšíření)

Můžete přidat UI prvky pro změnu debug flagů za běhu aplikace:
```csharp
VM.DEBUG_CLOCK = checkBox_DebugClock.IsChecked ? 1 : 0;
```

## Již Implementované Funkce

Následující funkce již používají DEBUG systém:

### LED Hodiny (DEBUG_CLOCK)
- `FUNCTION_SACLOCK_CREATE_CLOCK`
- `FUNCTION_SACLOCK_SETTIMETO_CLOCK`
- `FUNCTION_SACLOCK_SETPARAMSTO_CLOCK`
- `FUNCTION_SACLOCK_CREATE_SMALLCLOCK_RTC`
- `FUNCTION_SACLOCK_CREATE_SMALLCLOCK`
- `FUNCTION_SACLOCK_DELETE_CLOCK`
- `FUNCTION_SACLOCK_COUNTDOWN`
- `FUNCTION_SACLOCK_COUNTUP`
- `FUNCTION_SACLOCK_SETTEXT`
- `FUNCTION_SACLOCK_STOPCOUNT`
- `FUNCTION_CLOCK_SET_STOPWATCH_TIME`
- `FUNCTION_CLOCK_SET_DIRECTION`
- `FUNCTION_CLOCK_SET_STOPWATCH_MODE`

### Sériová Komunikace (DEBUG_SERIAL)
- `_serialPortWrite`
- `DataReceivedHandler`

## Doporučení

1. **Během vývoje**: Zapněte pouze ty kategorie, které právě potřebujete debugovat
2. **Pro release**: Nastavte všechny flagy na `0` nebo vytvořte preprocessor directive
3. **Organizace kódu**: Vždy používejte příslušnou kategorii a prefix pro lepší orientaci v logu

## TODO - Co ještě zbývá upravit

Následující soubory obsahují Console.WriteLine výpisy, které ještě nejsou kategorizovány:

- `VIEW_Audio.xaml.cs` - audio výpisy (DEBUG_SOUND)
- `VIEW_SelectedRound.xaml.cs` - výpisy kol (DEBUG_GENERAL nebo DEBUG_CLOCK)
- `VIEW_Competitors.xaml.cs` - výpisy závodníků (DEBUG_SQL nebo DEBUG_GENERAL)
- `VIEW_Home.xaml.cs` - obecné výpisy (DEBUG_GENERAL)
- `VIEW_Draw.xaml.cs` - rozlosování (DEBUG_GENERAL)
- Další SQL operace v celém projektu (DEBUG_SQL)

Tyto můžete postupně upravovat podle potřeby.

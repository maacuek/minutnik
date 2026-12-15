# Minutnik — Zadanie 3.1

Aplikacja desktopowa w **C# / Avalonia** (.NET 10) odmierzająca cykle pracy i przerwy, zbudowana zgodnie z siedmioma zasadami lekcji **3a — Budowa 1: co model naprawdę dostaje** oraz blokiem **„Własną ręką: lista”**.

## Spełnione zasady aplikacji

1. **Praca 25 minut, przerwa 5 minut** — obie długości można zmieniać bezpośrednio w oknie.
2. **Jeden przycisk Start / Pauza, drugi Reset**.
3. **Widoczny licznik skończonych cykli** obok zegara oraz lista historii ukończonych cykli z godziną (`HH:mm — cykl N`).
4. **Automatyczny start przerwy** natychmiast po zakończeniu czasu pracy.
5. **Format czasu `mm:ss`**.
6. **Interfejs po polsku, nazwy w kodzie po angielsku**.
7. **Brak dodatkowych bibliotek** — wykorzystany `DispatcherTimer` z Avalonia, cała logika w `MainWindow.axaml.cs`.

---

## Cztery liczby z lekcji (tokeny i limity modelu)

- **Data sprawdzenia:** `2026-12-15`
- **Narzędzie agentowe i model:** **Google Antigravity** (model **Gemini 4 Carbon**)
- **Narzędzie do policzenia tokenów:** [The Tokenizer Playground](https://huggingface.co/spaces/Xenova/the-tokenizer-playground) (tokenizer `o200k_base`)

| Pomiar | Wartość | Szczegóły |
| --- | --- | --- |
| **1. Pierwsza wiadomość po polsku** | **146 tokenów** | 461 znaków (~3,16 znaku na token) |
| **2. Pierwsza wiadomość po angielsku** | **105 tokenów** | 509 znaków (~4,85 znaku na token) |
| **3. Okno kontekstu modelu** | **1 048 576 tokenów** | [Dokumentacja modeli Gemini API](https://ai.google.dev/gemini-api/docs/models) / [Gemini 3 overview](https://ai.google.dev/gemini-api/docs/gemini-3) |
| **4. Maksymalna długość jednej odpowiedzi** | **65 536 tokenów** | Domyślny limit pojedynczej odpowiedzi (`max_output_tokens`, w trybie *long decode* w Gemini 4 do limitu okna kontekstu) — [Dokumentacja modeli Gemini API](https://ai.google.dev/gemini-api/docs/models) / [Gemini 3 overview](https://ai.google.dev/gemini-api/docs/gemini-3) |

### Zmierzone wiadomości

**Wersja polska (146 tokenów):**
> Zbuduj minutnik w tym projekcie Avalonia. Ma odmierzać 25 minut pracy, potem 5 minut przerwy, i liczyć skończone cykle. Obie długości mają być do zmiany w oknie. Jeden przycisk start/pauza, drugi reset. Czas widoczny jako mm:ss, licznik cykli widoczny obok. Po skończonej pracy przerwa ma ruszyć sama. Interfejs po polsku, nazwy w kodzie po angielsku, bez dodatkowych bibliotek. Cała logika wprost w pliku MainWindow.axaml.cs, bez osobnych klas pośredniczących.

**Wersja angielska (105 tokenów):**
> Build a timer in this Avalonia project. It should count down 25 minutes of work, then 5 minutes of break, and count completed cycles. Both durations must be editable in the window. One start/pause button, a second reset button. Time visible as mm:ss, cycle counter visible next to it. After work finishes, the break must start automatically. Interface in Polish, names in code in English, without additional libraries. All logic directly in the MainWindow.axaml.cs file, without separate intermediate classes.

---

## Próba wpisania `25,5` oraz `25.5` w pole długości

Aplikacja odczytuje wartości z pól tekstowych za pomocą `double.TryParse` przy domyślnych ustawieniach regionalnych systemu Windows (`pl-PL`):

1. **Wpisanie `25,5` (z przecinkiem):**
   W polskiej lokalizacji (`pl-PL`) przecinek jest separatorem dziesiętnym, dlatego `double.TryParse` poprawnie rozpoznaje liczbę `25,5` minuty (`1530` sekund). Zegar w oknie ustawia się na **`25:30`** i po uruchomieniu odlicza od 25 minut i 30 sekund w dół.
2. **Wpisanie `25.5` (z kropką):**
   W lokalizacji `pl-PL` kropka nie jest rozpoznawana jako separator dziesiętny, więc `double.TryParse` zwraca `false`. Aplikacja odrzuca niepoprawny zapis i przywraca domyślną długość pracy **`25:00`** (`1500` sekund).

---

## Uruchomienie

```powershell
cd minutnik
dotnet run
```

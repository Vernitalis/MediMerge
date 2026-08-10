# Zadanie Rekrutacyjne: System "MediMerge" – Agregator Wyników Medycznych
## Opis Problemu
Celem zadania jest budowa systemu integrującego dane z różnych laboratoriów medycznych. Każde laboratorium dostarcza dane w innym formacie, a system musi je ujednolicić, ocenić pod kątem medycznym i wyświetlić lekarzowi w zoptymalizowanej formie.
---
## I. Backend (C# / .NET) – Przetwarzanie i Logika
1. **Etapowa obróbka danych**
   - Zaprojektuj proces przetwarzania wyniku jako linię produkcyjną podzieloną na niezależne kroki.
   - Każdy etap (odbiór, ujednolicenie, ocena, przygotowanie do zapisu) musi być osobnym, wymiennym modułem. Dane powinny przepływać przez te moduły w ustalonej kolejności.
2. **Konwerter danych wejściowych**
   - System musi przyjmować dane z dwóch źródeł:
     - **Lab_A (JSON):** `{"test_name": "Glukoza", "result": 115, "scale": "mg/dL"}`
     - **Lab_B (Tekst):** `BADANIE:Cukier;WYNIK:6.2;JEDNOSTKA:mmol/l`
   - Zaimplementuj warstwę, która „tłumaczy” te formaty na wspólny obiekt medyczny (kod badania, wartość, jednostka). Logika systemu nie może pracować bezpośrednio na danych surowych.
3. **Deklaratywny silnik norm**
   - Zamiast rozbudowanych instrukcji warunkowych (`if/else`), stwórz mechanizm pozwalający na opisywanie reguł medycznych w sposób czytelny i zrozumiały, niemal jak w języku naturalnym.
   - Definicje norm (np. zakresy dla Glukozy czy Cholesterolu) powinny być oddzielone od technicznej logiki procesora.
4. **Optymalizacja odczytu (DTO)**
   - Przygotuj dedykowane, „lekkie” modele danych specjalnie dla listy lekarza.
   - Powinny zawierać tylko niezbędne informacje: imię pacjenta, sformatowany wynik oraz kolorowy status (np. zielony/czerwony).
5. **Komunikacja API**
   - Wystaw standardowe punkty końcowe (REST), które pozwolą na dodawanie nowych wyników oraz pobieranie podsumowań dla aplikacji mobilnej.
---
## II. Frontend (Flutter) – UI i Zarządzanie Stanem
6. **Izolacja danych (Warstwa Repozytorium)**
   - Stwórz warstwę pośrednią między API a widokami. Zmiana nazwy pola w odpowiedzi z serwera nie może wymagać edytowania widgetów w całej aplikacji.
7. **Dynamiczny Dashboard**
   - Wyświetl listę pacjentów w formie interaktywnych kart.
   - Jeśli system oznaczył wynik jako krytyczny, interfejs musi zareagować wizualnie (np. zmiana koloru karty, dodatkowa ikona ostrzegawcza).
8. **Obsługa stanów interfejsu**
   - Zaimplementuj czytelną obsługę czterech sytuacji: ładowanie danych, sukces, brak wyników (pusta lista) oraz błąd serwera.
---
## III. Architektura i Wymagania Techniczne
9. **Zastosowane mechanizmy**
   - W rozwiązaniu należy wykorzystać koncepcje takie jak:
     - **Projekcje** (zgodnie z podejściem DDD)
     - **DSL** (Domain Specific Language)
     - **Pipe and Filter**
     - Wzorce projektowe: **Strategy**, **Factory**, **Adapter**.
10. **Prezentacja rozwiązania**
    - Podczas rozmowy technicznej musisz wskazać miejsca w kodzie, w których powyższe mechanizmy zostały użyte, oraz uzasadnić wybór każdego z nich w kontekście rozwiązanych problemów.
11. **Zasada rozszerzalności**
    - Zaprojektuj system tak, aby podpięcie trzeciego laboratorium lub dodanie nowych zestawów reguł medycznych odbywało się bez modyfikowania głównej logiki sterującej aplikacją.
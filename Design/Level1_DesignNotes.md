# Level 1 — Przebudzenie

## Założenie
Gracz budzi się w odciętym skrzydle podziemnego kompleksu badawczego. Zasilanie jest niestabilne. Ma zebrać ogniwa, uruchomić generator i znaleźć wyjście, zanim wyczerpie się bateria. Perspektywa i sterowanie pozostają side-scrollowe: ruch w lewo/prawo oraz skok.

## Przebieg od startu do celu
- **Start (x≈2):** bezpieczny, jasny fragment korytarza; przed graczem widać pierwsze ogniwo i dalsze światło awaryjne.
- **Pierwsza nauka (x≈8–30):** ogniwo na trasie, krótki uskok z bezpieczną półką poniżej, następnie trudniejsza luka z lokalną strefą śmierci. To uczy skoku i pokazuje konsekwencje bez długiego błądzenia.
- **Pierwsza ulga i brama (x≈35–45):** ogniwo na bezpiecznej posadzce, czytelna dźwignia przy zamkniętych drzwiach. Dźwignia otwiera tę bramę.
- **Napięcie i miejsce na punkt kontrolny (x≈49–55):** trudniejszy uskok, a zaraz po nim bezpieczna posadzka i ogniwo jako nagroda. To dobre miejsce na checkpoint, który skróciłby powrót po porażce; system checkpointów wymaga jeszcze implementacji.
- **Sekret (x≈66):** podwyższona półka z opcjonalnym ogniwem, osiągalna skokiem; świecący kryształ sugeruje odgałęzienie.
- **Końcowy odcinek (x≈70–105):** platformy prowadzą przez kolejne luki; czerwone kolce przy x≈95 kontrastują z cyjanowym światłem ogniw.
- **Finał (x≈105–116):** ostatnie ogniwo na trasie, część generatora na końcowym pomoście (x≈109), zamknięta brama wyjściowa (x≈113) i cel (x≈116). Zebrana część otwiera ExitDoor.

## Mechanika skoku w czterech krokach
1. Szeroka posadzka i nisko położone ogniwo pokazują, że można się poruszać.
2. Niewielka luka wymusza pierwszy skok; bezpieczna półka pozwala odzyskać kontrolę po błędzie.
3. Dłuższa luka i kolce wymagają rozpoznania rytmu oraz miejsca lądowania.
4. Opcjonalna półka z kryształem sprawdza opanowanie skoku i nagradza ciekawość.

## Rytm, prowadzenie i emocje
Krótkie zagrożenia przeplatają się z bezpiecznymi odcinkami i ogniwami uzupełniającymi energię. Cyjanowe światło wskazuje zasoby i drogę, czerwony kolor oznacza zagrożenie, a światło przy wyjściu jest landmarkiem widocznym z dalszej części korytarza. Zamknięte drzwi pokazują cel zanim gracz pozna sposób ich otwarcia. Sekret jest widoczny, ale odchodzi od głównej linii.

**MDA:** mechaniki to ruch, skok, zużycie baterii, zbieranie ogniw i otwieranie bram; dynamika wynika z planowania skoków pod presją malejącej energii; zamierzony odbiór to napięcie na lukach, ulga po bezpiecznych punktach oraz satysfakcja z odnalezienia sekretu.

Układ przygotowano według wskazówek z materiału o projektowaniu poziomów: jasny cel, stopniowanie wyzwania, naprzemienne napięcie i ulga, prowadzenie światłem/kolorem oraz landmark.




## Rozbudowa poziomu — grudzień 2026

- Trasa ma teraz 20 podestów, w tym ruchomą windę w luce przy x≈84.1; dodatkowy stopień prowadzi na wysoką półkę z częścią generatora.
- Trzy różnokolorowe rdzenie są rozłożone na początku, na górnej półce i przy końcu trasy (x≈29, 67.6 i 107.5). Wyjście otwiera się dopiero po zebraniu wszystkich trzech.
- Drugi przełącznik przy x≈72.5 otwiera bramę przy x≈78.4. Wcześniejsza dźwignia nadal otwiera pierwszą bramę.
- Dwie pionowe wiązki laserowe przecinają trasę przy x≈53.8 i 99.1; obie mają aktywny killzone i można je przeskoczyć.
- Kamera śledzi bohatera poziomo, nie podąża za skokiem i trzyma kadr wewnątrz panoramy. Dwa kolizyjne ograniczniki zamykają początek i koniec korytarza.
- Skok ustawiono na 10.5 przy gravityScale 3: około 1.87 jednostki wysokości i 3.57 jednostki zasięgu poziomego. Stopnie nad lukami są rozmieszczone z uwzględnieniem tego zasięgu.

- Przy obu końcach panoramy dodano pionowe moduły ścienne oraz kolizyjne granice świata; kamera nie wychodzi poza wnętrze.

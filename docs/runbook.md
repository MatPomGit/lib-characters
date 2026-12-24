# Obsługa

1. Zaimportuj legalne, neutralne modele i animacje do Assets/CharacterInbox. W Unity sprawdź zakładkę Rig i Avatar w źródłowym ModelImporter. Nie twórz automatycznie mapowania kości przy braku danych; zweryfikuj Humanoid, wymaganą pozę i proporcje.
2. Tools > Characters > Prepare Inbox. Powstają katalogi Assets/PreparedCharacters/GUID/hash z character.json i Catalog.asset. Przeczytaj statusy, mapowania, importowaną skalę i ostrzeżenia. Sprawdź aktualne źródła i licencję. Raport nie dowodzi poprawności animacji.
3. Na Catalog.asset można wskazać referencje do oryginalnych klipów. Wybierz oryginalny model/klip w Project i użyj podglądu Animator/Animation w Unity. Jeśli zamierzasz wykorzystać Humanoid clip na innym Avatar, zweryfikuj skale, pozę i ruch w rzeczywistym podglądzie obu źródeł. Generic/Legacy wymagają w szczególności sprawdzenia ścieżek wiązań. 
4. W Timeline lub Animator przypisz jawnie role klipów (np. idle, walk, run, gest). Nie wnioskuj o typie animacji po nazwie. Ruch artystyczny ustaw ręcznie, bez generowania zachowań i nawigacji. Do przygotowania neutralnego prefabu źródła użyj osobnego lib-assets.
5. Windows: `& $UnityExe -batchmode -quit -projectPath $ProjectPath -executeMethod MatPom.Characters.Editor.CharacterIntake.PrepareInbox -logFile $LogPath`. Nie uruchamiaj podczas Play Mode.

Powtórne uruchomienie pomija zgodne wyniki; modyfikacja źródła daje nowy katalog, niespójny wynik wymaga ręcznego odbioru. Odbiór: czysty import Unity, testy EditMode, neutralny klip .anim, licencjonowany model humanoidalny, faktyczna ocena mapowania, retargetingu i animacji. Odbiór Windows/GPU: NOT_RUN (bazowe testy Linux: PASS, docs/testing.md).

## Przykład bez pobierania postaci

Tools > Characters > Prepare Demo albo `-executeMethod MatPom.Characters.Editor.CharacterIntake.PrepareDemo` tworzy Mannequin.prefab i Gesture.anim w nowym folderze Assets/CharacterInbox/MatPomDemo/GUID; raport i katalog klipu zapisuje standardowy CharacterIntake. Wstaw prefab do sceny, przypisz klip do ścieżki Animation Track w Timeline z jego Animator. Klip 2,4 s ma identyczną pozycję początkową i końcową; bez kontrolera i automatycznego odtwarzania. Manekin z brył jest wyłącznie ilustracją Generic, nie posiada Avatar ani skórkowania, a klip jest przeznaczony dla konkretnej hierarchii. Nie wymaga praw do zasobów zewnętrznych. Kolejne wywołania generują osobne foldery; nie nadpisują poprzednich.

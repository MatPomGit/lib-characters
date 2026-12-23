# Kontrakty

CharacterIntake.Inbox = Assets/CharacterInbox; Output = Assets/PreparedCharacters. FindSources(folder) zwraca unikalne ścieżki importowanych modeli (ModelImporter) i .anim. Prepare(sourcePath) tworzy katalog/raport i zwraca true, zgodna istniejąca para zwraca false, a zmodyfikowany albo częściowy wynik blokuje nadpisanie. PrepareInbox przegląda źródła i loguje podsumowanie; błędy pojedyncze nie przerywają kolejki, batch kończy się błędem gdy wystąpiły.

CharacterCatalog zawiera sourcePath/sourceGuid/dependencyHash oraz referencje do Avatar i AnimationClip (bez duplikatów plików). character.json schema 1 zawiera powiązanie ze źródłem i hashem katalogu, konfigurację importera, konfigurację skali, liczby Animator/SkinnedMeshRenderer, dla Avatar: isValid/isHuman, wymagane i brakujące mapowania HumanTrait, identyfikator assetu i status HUMANOID_CANDIDATE/REVIEW, dla klipu: identyfikator, durationSeconds/frameRate, humanMotion, legacy, looping, HUMANOID_CLIP_CANDIDATE/REVIEW_BINDINGS. MissingRequiredBones wykorzystuje wyłącznie jawne mapowania Mecanim.

Statusy są wstępne, nie są potwierdzeniem retargetingu lub jakości ruchu. Starszy Avatar z pustym HumanDescription trafia do REVIEW; pakiet nie reimportuje go automatycznie.

`PrepareDemo()` loguje ścieżkę przykładu. `PrepareDemoAsset(demoFolder)` zwraca ścieżkę nowego Mannequin.prefab w podfolderze GUID pod Assets/CharacterInbox/MatPomDemo domyślnie. Sąsiedni Gesture.anim katalogowany przez Prepare. Generic, brak Avatar, brak kontrolera, kolizji i ruchu automatycznego; ścieżki animacji dotyczą wyłącznie tego prefabu.

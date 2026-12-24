# ROADMAP

Plan pierwszego stabilnego wydania, 2026-12-24. Stan źródła: UPM 0.2.0, Unity 6000.7.1f1. Katalog istniejących postaci, Avatarów i klipów; neutralne animacje pozowane i ręcznie przygotowane w Timeline. Bez powielania importera lib-assets.

Potwierdzono 4/4 testów EditMode w konsumenckim CI Studio na Linux/llvmpipe; wskazany pin 0358fad jest równy main. Odbiór Windows/GPU nie jest potwierdzony. Nie oznacza to wydania.

Kryteria realizuj w kolejności; zadania w Issues, wydania w Milestones. Oznacz [x] wyłącznie po potwierdzeniu i podaj dowód. Postęp: `python scripts/roadmap_progress.py`. [Wspólny plan Studio](https://github.com/MatPomGit/unity-studio/blob/main/ROADMAP.md). Bez duplikowania API ani zbędnych zależności.

## M0 Koncepcja

- [x] M0.1 Cel, odbiorca i granice pakietu opisane w README i architekturze. | evidence: https://github.com/MatPomGit/lib-characters/commit/0358fad07d61aa9bbec6114eed905dc1e1b87837
- [ ] M0.2 MVP: lokalny manekin Generic, jawny klip i kwalifikacja legalnego modelu Humanoid oraz klipu, bez zmiany źródła.

## M1 Architektura

- [x] M1.1 Bramki statyczne scaffold, budżety dokumentacji i regresje Pythona ukończone na bazowym SHA. | evidence: https://github.com/MatPomGit/lib-characters/actions/runs/51223428047
- [ ] M1.2 Utrzymaj CharacterIntake/CharacterCatalog; referencje Avatar/AnimationClip, raport mapowań i kontrola skali, brak zgadywania rigów.

## M2 MVP

- [ ] M2.1 W Windows przygotuj manekin i scenę z klipem, następnie legalny model Humanoid z poprawnym Avatar i osobny .anim.
- [ ] M2.2 Zidentyfikuj brakujące kości, błędny Avatar oraz niezgodne bindingi; brak automatycznej ingerencji w źródło.

## M3 Implementacja

- [x] M3.1 Bazowy zestaw 4 testów Unity EditMode przechodzi w konsumenckim CI na Linux/llvmpipe. | evidence: https://github.com/MatPomGit/unity-studio/actions/runs/51492852111
- [ ] M3.2 Rozwiń panel katalogu i podgląd klipów; jawny wybór postaci, klipu, czasu, pętli i prędkości odtwarzania.
- [ ] M3.3 Dodaj prosty zestaw autorskich neutralnych gestów, pozy, spaceru i spoczynku, z zachowaniem rozgraniczenia Generic/Humanoid; kontrola retargetingu.

## M4 Walidacja

- [ ] M4.1 Zweryfikuj retargeting między dwoma legalnymi, różnej skali modelami Humanoid; kontrola kontaktu stóp i nienaturalnych przeskoków w nagranym klipie.
- [ ] M4.2 Sprawdź synchronię Timeline, wznowienie ujęcia oraz odtwarzanie i ponowny import na przypiętej wersji Unity.
- [ ] M4.3 Sprawdź zależności, licencje i pochodzenie zasobów. Zachowaj dane prywatne lokalnie.

## M5 Użyteczność

- [ ] M5.1 Użytkownik wybiera postać i znany klip, przypisuje je do animacji sceny i nagrywa bez pisania skryptu.
- [ ] M5.2 Utrzymaj raport licencji modeli/klipów i jawny status REVIEW dla niepoprawnych mapowań.

## M6 Stabilizacja

- [ ] M6.1 Sprawdź stabilność publicznego API, SemVer, migrację danych i kompatybilność przypiętego konsumenta; bez zmian historycznych snapshotów.
- [ ] M6.2 Zamknij rzeczywiste regresje, przeprowadź niezależny review i potwierdź dokładny HEAD.

## M7 Wydanie stabilne

- [ ] M7.1 Po osobnej autoryzacji przygotuj wersję stabilną z identyfikowalnym artefaktem i sumą kontrolną.
- [ ] M7.2 Czysta instalacja pakietu i odbiór docelowej sceny Studio po przypięciu nowej wersji przechodzą.

## Kierunek po MVP

Po podstawowym retargetingu rozważ ręczne korekty IK i wyłącznie neutralne animacje filmowe; nie wprowadzaj autonomicznych zachowań, nawigacji ani symulacji.

Publikacja tylko po odbiorze M6, prawach do dystrybucji i zgodzie właściciela.

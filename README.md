# MatPom Characters

Biblioteka UPM 0.2.0 do nieinwazyjnego przeglądu importowanych modeli postaci i animacji w Unity 6.7. Autor: Mateusz Pomianek. Avatar i mapowania wymaganych kości, skala importu, metadane klipów, katalog referencji do istniejących zasobów. Bez własnego importera prefabów, zgadywania rigów, generowania automatycznych zachowań, fizyki czy nawigacji.

[Instalacja](docs/installation.md) · [Obsługa](docs/runbook.md) · [API](docs/contracts.md) · [Roadmapa](ROADMAP.md).

Walidacja: `python scripts/validate_repository.py --phase scaffold`, `python -m unittest discover -s tests -v`. Bazowy test konsumenta: 4/4 EditMode PASS na Unity 6000.7.1f1 (Linux/llvmpipe). Docelowy Windows/GPU i odbiór wydania: NOT_RUN. [Dowód](https://github.com/MatPomGit/unity-studio/actions/runs/51492852111). Brak wydania.

**Gotowy przykład:** Tools > Characters > Prepare Demo zapisuje lokalny prefab uproszczonego manekina, ręcznie zdefiniowany klip gestu i katalog. To przykład Generic, nie rig Humanoid. Przypisz klip do Animatora na Timeline. [Obsługa](docs/runbook.md).

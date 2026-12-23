# Architektura

Jeden moduł Editor w pakiecie Packages/com.matpom.characters. CharacterIntake czyta metadane ModelImporter, Avatar, Animator i klipów bez instancjonowania obiektów. CharacterCatalog wskazuje oryginalne assety. Każdy wariant źródła ma katalog GUID/hash z raportem character.json i Catalog.asset. Zgodna istniejąca para jest pomijana, niespójny wynik blokuje nadpisanie. Nie zmieniamy modelu ani klipów i nie kopiujemy importera prefabów lib-assets. [API](docs/contracts.md) · [przepływ](docs/architecture/data-flow.md) · [testy](docs/testing.md).

Demonstracja tworzy neutralny manekin z brył i autorski klip Generic w lokalnym katalogu. Klip kwalifikuje ten sam CharacterIntake bez nowego importera. Prefab do ręcznej animacji Timeline bez runtime skryptów.

# MatPom Characters

Edytor Unity do ewidencji importowanych modeli postaci i klipów. Assets/CharacterInbox → Tools > Characters > Prepare Inbox. Odczytuje flagi Avatar, wymagane mapowania, importowaną skalę i klipy; zapisuje katalog referencji i raport w Assets/PreparedCharacters/GUID/hash. Nie zmienia importera, nie tworzy ani nie zgaduje rigów, nie duplikuje prefabów. Wstępny kandydat Humanoid wymaga kontroli pozy, skali, zgodności klipu i retargetingu w native Unity. Artyści przypisują role klipów i przygotowują Timeline ręcznie. Bazowy test konsumenta: 4/4 EditMode PASS na Unity 6000.7.1f1 (Linux/llvmpipe). Docelowy Windows/GPU i odbiór wydania: NOT_RUN.

Tools > Characters > Prepare Demo tworzy własny model z brył, klip gestu i katalog referencji. Klip Generic przeznaczony do ręcznej Timeline; manekin bez Avatar i kontrolera.

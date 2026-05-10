# DocumentProcessor - Laborator 6

## Descriere proiect

Proiect realizat la disciplina Metode Avansate de Programare.

Aplicatia implementeaza explicit trei design pattern-uri structurale:
- Adapter
- Decorator
- Facade

Tema proiectului este un sistem de procesare a documentelor care suporta parsare, validare, logare, cache si orchestrare printr-o interfata simplificata.

---

# Structura proiectului

```text
src/
    DocumentProcessor.Core
    DocumentProcessor.App

tests/
    DocumentProcessor.Tests
Pattern-uri implementate
1. Adapter Pattern
Problema rezolvata

Sistemul trebuie sa poata utiliza un parser XML legacy care are o interfata incompatibila cu restul aplicatiei.

Implementare

Au fost implementate:

IDocumentParser
LegacyXmlParser
XmlParserAdapter
JsonDocumentParser
Rolul pattern-ului

Adapter transforma parserul XML legacy astfel incat sa poata fi utilizat prin aceeasi interfata folosita de restul sistemului.

2. Decorator Pattern
Problema rezolvata

Aplicatia trebuie sa poata adauga comportamente optionale la parsare fara modificarea parserelor existente.

Implementare

Au fost implementate:

DocumentParserDecorator
LoggingDocumentParser
ValidationDocumentParser
CachingDocumentParser
Rolul pattern-ului

Decorator permite adaugarea dinamica de functionalitati:

logging
validare
cache

Decoratorii pot fi combinati in lant.

Exemplu:

new LoggingDocumentParser(
    new ValidationDocumentParser(
        new CachingDocumentParser(
            new JsonDocumentParser()
        )
    )
);
3. Facade Pattern
Problema rezolvata

Clientul nu trebuie sa cunoasca toate detaliile legate de parsare, validare si salvare.

Implementare

A fost implementata clasa:

DocumentProcessingFacade
Rolul pattern-ului

Facade simplifica utilizarea subsistemului printr-o singura metoda:

Process(string filePath)

Facade:

detecteaza tipul fisierului
selecteaza parserul potrivit
aplica decoratorii
valideaza documentul
salveaza rezultatul
returneaza ProcessingResult
Functionalitati
Parsare JSON
Parsare XML legacy
Logging
Validare documente
Cache pentru parsare
Salvare fisiere procesate
Tratare erori prin Facade
Teste unitare xUnit
Tehnologii utilizate
C#
.NET
xUnit
Visual Studio 2026
Testare

Proiectul contine teste unitare pentru:

Adapter
Decorator
Facade

Toate testele ruleaza cu succes.

Autor

Iliescu Diana

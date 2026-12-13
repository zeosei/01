# C#-leertraject – Persoonlijk financieel beheersysteem

Vastgelegd op 13 december 2026

## Doel en afbakening

Deze chat wordt gebruikt als C#-leertraject. Het officiële praktijkproject is een persoonlijk financieel beheersysteem in C# en .NET. Het is voorlopig een privéproject, zonder commerciële doelstelling. Het eerdere continuïteitsregister wordt geparkeerd. Professionele bedrijfsboekhouding valt voorlopig buiten de scope.

## Functioneel einddoel

Een lokaal draaiende applicatie met een database en een browsergebaseerde interface voor het registreren van salaris, overige inkomsten en uitgaven, het bekijken van saldi en financiële overzichten. Aanvankelijk worden transacties handmatig ingevoerd. Later kunnen bankafschriften worden geïmporteerd, uiteindelijk ook via foto’s. Herkende transacties worden pas definitief verwerkt na controle en goedkeuring door de gebruiker.

## Leerfasen

1. **C#-fundament**: consoleapplicatie, variabelen, voorwaarden, berekeningen, handmatige inkomsten en uitgaven. Gebruik `decimal` voor geldbedragen.
2. **Objectgeoriënteerd programmeren**: transacties, rekeningen en categorieën modelleren.
3. **Database**: gegevens permanent opslaan, opvragen, wijzigen en verwijderen.
4. **Webinterface**: ASP.NET Core en Blazor als voorlopige technische keuze.
5. **Financieel dashboard**: maandoverzichten, budgetten, grafieken en terugkerende uitgaven.
6. **Bankafschriften**: eerst CSV-import, daarna fotoherkenning en gebruikerscontrole. Dubbele transacties en herkenningsfouten moeten worden voorkomen.

## Technische uitgangspunten

Lokaal kunnen draaien zonder verplichte cloudverbinding. Financiële gegevens blijven onder eigen beheer. Beveiliging, back-ups en herstelbaarheid worden meegenomen zodra permanente opslag wordt ingevoerd. Database en herkenningstechnologie worden later gekozen. Gebruik tijdens het leren fictieve financiële gegevens.

## Lesafspraken

Martin schrijft zelf de code. ChatGPT treedt op als docent en geeft uitleg, oefeningen, feedback en toetsmomenten. Geen kant-en-klare oplossingen voor oefeningen. Huiswerk wordt gecontroleerd vóór een nieuwe les. Mijlpaaltoetsen omvatten ook debugging van bewust foutieve code. Documentatie en officiële bronnen worden gebruikt. Codex wijzigt geen bestanden zonder expliciete opdracht.

## Eerstvolgende stap

Begin met een eenvoudige consoleapplicatie voor handmatige inkomsten en uitgaven en saldoberekening, afgestemd op de bestaande programmeerkennis. Nog geen database, webinterface of fotoherkenning. De fasen zijn leermijlpalen, geen vaste deadlines.

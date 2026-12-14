# Robust inköpslista

## Felrapport

1. **Osäker talinmatning:** `int.Parse` om inmatningen inte var ett giltigt heltal då kraschade varunnumer , menyval och priser. Programmet använder nu `int.TryParse` och visar ett felmeddelande när inmatningen inte är giltig. 
2. **Saknad fil:** `Load` kraschade när `items.txt` inte fanns. Nu startar programmet med en tom lista.
3. **Tomma eller felaktiga rader:** Inläsningen försökte tolka även tomma rader (till exempel efter sista radbrytningen) som varor. Nu ignoreras tomma rader och rader som inte kan tolkas som varor. 
4. **Ogiltigt varunummer:** `RemoveAt` listans nollbaserade index skickade användarens nummer direkt. Nu kontrollerar man intervallet före varan tas bort, sen sen det ger ett felaktiga nummer istället för att krascha.
5. **Fel totalsumma:** summeringen började vid index 1 och missade därför den första varan. Den går nu igenom alla varor.
6. **Dolt sparfel:** ett tomt `catch` dolde fel, samtidigt som programmet alltid sa att listan hade sparats. Nu fångas specifika fil- och sökvägsfel, som visas för användaren, och framgångsmeddelandet visas bara när sparningen lyckas.

Sökningen ignorerar också skillnader mellan stora och små bokstäver.

## Designval: budgettak

`ShoppingList.Add` returnerar `false` när varan skulle överskrida budgettaket. Det är ett förväntat resultat, inte ett undantag: `Program.cs` kontrollerar svaret och förklarar varför varan inte lades till. `Item` kastar däremot `ArgumentException` för ett tomt namn och `ArgumentOutOfRangeException` för ett negativt pris, eftersom sådana värden inte ska kunna skapa ett giltigt objekt.

Programmet använder ett budgettak på **1000 kr**. Listan visar både aktuell totalsumma och taket.

## Klassdiagram

```text
+-------------------+        +--------------------------+        +----------------------+
| Item              |        | ShoppingList             |        | Program              |
+-------------------+        +--------------------------+        +----------------------+
| Name: string      |<-------| items: List<Item>         |<-------| skapar och använder  |
| Price: int        |        | budgetLimit: int          |        | ShoppingList och     |
+-------------------+        | Add / RemoveAt / Find     |        | skapar Item          |
| Item(name, price) |        | Total / Load / Save       |        +----------------------+
+-------------------+        +--------------------------+
```

Kör programmet från projektmappen med `dotnet run`.

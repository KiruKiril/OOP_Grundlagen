# Aufgabe 5 – Vorher/Nachher der Verschleierung

Beide Dateien sind **nicht unser Quellcode**, sondern aus der DLL im eigenen NuGet-Paket
zurückgewonnen. So weit kommt also jemand, der nur das Paket erhält.

| Datei | Woher |
|---|---|
| `Fahrlehrer_vorher.cs` | aus `Gibb.Fahrschule.2.1.0.nupkg` dekompiliert |
| `Fahrlehrer_nachher.cs` | dieselbe Klasse, nachdem die DLL verschleiert wurde |

## Werkzeuge

Statt dotPeek und .NET Reactor, die beide nur unter Windows laufen, haben wir die
gleichwertigen plattformunabhängigen Werkzeuge genutzt: **ILSpy** zum Dekompilieren und
**Obfuscar** zum Verschleiern, eingestellt auf `KeepPublicApi` und `HidePrivateApi`.

## Was der Vergleich zeigt

* Alle privaten Felder heissen nachher `A` – dreimal derselbe Name. In C# ist das verboten,
  in IL erlaubt.
* Die interne Klasse `Alterrechner` ist unter ihrem Namen nicht mehr auffindbar.
* Unsere Fehlermeldungen stehen nicht mehr im Code. Statt des Textes steht dort ein Aufruf
  wie `2C475922-….A()`; der Text entsteht erst zur Laufzeit.
* Lesbar bleiben `Fahrlehrer`, `Name`, `Stundenansatz`, `Kategorien()` und sogar die
  Parameternamen des Konstruktors. Das muss so sein, sonst findet der Aufrufer die Klasse nicht.

Die verschleierte DLL haben wir anschliessend im `.nupkg` gegen die ursprüngliche getauscht.
Ein Projekt, das nur dieses Paket einbindet, lief unverändert weiter – inklusive der
Fehlermeldung, die im Code nicht mehr zu sehen ist.


# FileSortoMania 300
Ett program som bevakar en mapp och automatiskt **flyttar filerna** som hamnar i den till olika mappar beroende på deras **filändelse**.
Programmet använder en konfigurationsfil vid namn (Insällningar.xml) där kan man bestämma:

- *Vilken loggfil som ska användas*
- *Vilken mapp som ska observeras*
- *Vart filerna ska flyttas*
                                            
---

## Så här fungerar det
#### Programmet kör i bakgrunden och reagerar varje gång en ny fil skapas i mappen som bevakas
1. *Programmet kontrollerar filändelsen mot listan i 'Inställningar.xml'*
2. *Om filtypen är tillåten => flyttas filen till rätt målmapp*
3. *Händelsen loggas(dokumenteras) i loggfilen ('log.txt')*

- Exempel på text i logg = Fil: HjälpmenyFlaggor.png flyttades till Bilder

**Här är en visuel demonstration i filen nedan:**
<p align="left">
 ![Animation](https://github.com/user-attachments/assets/2f758c1d-6295-460d-a734-35d3e24b7955)
</p>

---

## Konfigurationsfil (Inställningar.xml)

Filen **måste ligga bredvid programmet** och se ut ungefär så här:

```xml
<?xml version="1.0" encoding="UTF-8" ?>
<Settings>
	<Log>log.txt</Log>

	<Directory>
		<Name>Bilder</Name>
		<Input>C:\Users\linka\Desktop\Dude</Input>
		<Output>C:\Users\linka\Desktop\Bilder</Output>
		<Type>.jpg</Type>
		<Type>.jpeg</Type>
		<Type>.png</Type>
	</Directory>
	
	<Directory>
		<Name>Dokument</Name>
		<Input>C:\Users\linka\Desktop\Dude</Input>
		<Output>C:\Users\linka\Desktop\Dokument</Output>
		<Type>.md</Type>
		<Type>.txt</Type>
		<Type>.pdf</Type>
	</Directory>
</Settings>
```
---
## Installation
1. **Klona projektet:**
```bash
   git clone https://github.com/EduEdugrade/net25-kurs-1-sortomatic-9000-discotomten.git
```
2.  **Gå in i projektmappen**
``` bash
   cd net25-kurs-1-sortomatic-9000-discotomten.git
```
3.  **Bygg projektet:**
``` bash
   dotnet build
```
4.  **Kör programmet**
``` bash
   dotnet run
```

---
## Vanliga problem
<Table>
  <tr><th>Problem</th><th>Lösning</th></tr>
  <tr><th>Programmet avslutas med kod 1</th><th>Kontrollera att Inställningar.xml finns bredvid programmet och att alla värden finns</th></tr>
  <tr><th>Filer flyttas inte</th><th>Kontrollera att filändelsen finns i (Type)-listan</th></tr>
  <tr><th>Loggfilen skapas inte<th>Kontrollera att mappen där loggfilen ska ligga existerar</th></tr>
</Table>

---

## Kontakt

Om man har frågor eller vill bidra till projektet, skapa en issue eller en pull request.

Mejl: evogroup@outlook.com

*Tack för att du använder FileSortoMania 300!*

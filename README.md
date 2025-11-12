# ex_API_R_08 - BimGym Application - Zaawansowany Ribbon UI

## Opis

Przykład zaawansowanego Revit Add-in aplikacji (BimGymApp) demonstrujący profesjonalne tworzenie interfejsu Ribbon z obrazami, tooltipami i złożonymi strukturami przycisków. Alternatywna implementacja klasy `IExternalApplication` z obsługą grafiki i dynamicznego ładowania zasobów.

## Zawartość

- **BimGymApp.cs** - Alternatywna implementacja aplikacji (IExternalApplication)
- **RevitDemoButton.txt** - Dokumentacja demonstracyjna przycisków
- **README.md** - Ten plik
- **.gitignore** - Konfiguracja Git
- **.vscode/** - Konfiguracja Visual Studio Code

## Funkcjonalność

Klasa `BimGymApp` demonstruje:

1. **Zaawansowany UI Ribbon**
   - Tworzenie Tab i Panel
   - Przycisk Split Button
   - Stos przycisków (Stacked Items)
   - Separatory

2. **Zarządzanie Ikonami**
   - Ładowanie PNG z dysku
   - `BitmapImage` - Ikony duże
   - `Image` - Ikony małe
   - ToolTip Obrazy

3. **Struktury Przycisków**
   - `PushButtonData` - Definicja przycisków
   - Split Button - Przycisk z submenu
   - Stacked Items - Przyciski w stosie
   - Separatory - Dzielniki wizualne

4. **Zarządzanie Zasobami**
   - `Assembly.GetExecutingAssembly()` - Lokalizacja assembly
   - Dynamiczne ścieżki do zasobów
   - Integracja z folderem Resources

## Wymagania

- **Revit** - 2019 lub nowsza
- **Visual Studio** - 2015 lub nowsza
- **Revit API SDK** - Zainstalowany
- **.NET Framework** - 4.5 lub nowsza
- **PNG Ikony** - Zasoby graficzne

## Struktura Kodu

```csharp
public class BimGymApp : IExternalApplication
{
    public Result OnShutdown(UIControlledApplication application)
    {
        // Pobranie ścieżki assembly
        String assembleName = Assembly.GetExecutingAssembly().Location;
        string path = System.IO.Path.GetDirectoryName(assembleName);

        // Tworzenie Tab
        application.CreateRibbonTab("New BymGym");

        // Tworzenie Panel
        var demoPanel = application.CreateRibbonPanel("New BymGym", "BymGym");

        // Tworzenie przycisków z ikonami
        PushButtonData btn1 = new PushButtonData("Btn1", "Btn1", assembleName,
                                                  "ex_API_R_03.Command");
        btn1.LargeImage = new BitmapImage(new Uri(path + @"\bunny.png"));
        btn1.ToolTipImage = new BitmapImage(new Uri(path + @"\EX_API_R_I1-01.png"));

        // Dodanie przycisków
        demoPanel.AddItem(btn1);
        demoPanel.AddSeparator();
        demoPanel.AddStackedItems(btn2, btn3);

        // Split Button
        SplitButtonData sbdata = new SplitButtonData("Split", "Split");
        SplitButton sb = demoPanel.AddItem(sbdata) as SplitButton;
        sb.AddPushButton(btn1);

        return Result.Succeeded;
    }

    public Result OnStartup(UIControlledApplication application)
    {
        return Result.Failed;
    }
}
```

## Zarządzanie Ikonami

### Ścieżki do Zasobów

```csharp
// Dynamiczna ścieżka
String assembleName = Assembly.GetExecutingAssembly().Location;
string path = System.IO.Path.GetDirectoryName(assembleName);
string iconPath = path + @"\Resources\icon.png";

// Tworzenie BitmapImage
BitmapImage img = new BitmapImage(new Uri(iconPath));
btn.LargeImage = img;
btn.Image = img; // Mała ikona
```

### Wymiary Ikon

| Typ | Wymiar | Zastosowanie |
|-----|--------|--------------|
| LargeImage | 32x32px | Główny przycisk w Ribbon |
| Image | 16x16px | Malejsze ikony, menu |
| ToolTipImage | 128x128px | Podgląd w tooltip |

## Interfejs Ribbon

### Hierarchia

```
Tab (BymGym)
├── Panel (BymGym)
│   ├── Button 1 (LargeImage 32x32)
│   ├── Button 2
│   ├── Separator
│   ├── Stacked Items
│   │   ├── Button 3
│   │   └── Button 4
│   ├── Separator
│   └── Split Button
│       ├── Option 1
│       └── Option 2
```

## Implementacja BimGym

BimGym jest frameworkiem do nauki i demonstracji Revit API:

- **Nazwa:** BimGym (Building Information Modeling Gymnasium)
- **Cel:** Ćwiczenia i eksperymenty z Revit API
- **Struktura:** Tab > Panel > Buttons

## Integracja w Revit

1. Umieść ikony PNG w folderze roboczym
2. Skompiluj projekt do DLL
3. Utwórz plik .addin:
   ```xml
   <RevitAddIn>
     <Name>BimGym</Name>
     <AssemblyName>ex_API_R_08.dll</AssemblyName>
     <FullClassName>ex_API_R_03.BimGymApp</FullClassName>
     <Text>BimGym</Text>
     <Type>Application</Type>
   </RevitAddIn>
   ```
4. Uruchom Revit

## Zaawansowane Techniki

1. **Dynamiczne Ikony** - Ładowanie z dysku
2. **Multi-Language Support** - Obsługa wielu języków
3. **Dynamic Menu** - Menu zmienia się w zależności od kontekstu
4. **Tooltip Images** - Obrazy w tooltipach
5. **Icon Management** - Zarządzanie dużą liczbą ikon

## Porównanie App vs BimGymApp

| Feature | App.cs | BimGymApp.cs |
|---------|--------|------------|
| OnStartup | Implementuje logikę | Zwraca Failed |
| OnShutdown | Zwraca Succeeded | Implementuje logikę |
| UI Complexity | Średni | Zaawansowany |
| Icon Management | Pack URI | File system |
| Use Case | Startup init | Shutdown cleanup |

## Dokumentacja

Zajrzyj do pliku **RevitDemoButton.txt** aby zobaczyć demonstracyjne instrukcje przycisków.

## Autor

PT (Piotr Trochimiak)

## Licencja

MIT

## Data Utworzenia

2025-11-12

## Powiązane Projekty

- [ex_API_R_06](https://github.com/Trochim86/ex_API_R_06) - App - Podstawowy UI Framework
- [ex_API_R_07](https://github.com/Trochim86/ex_API_R_07) - Command - Komenda zewnętrzna
- [ex_API_R](https://github.com/Trochim86/ex_API_R) - Główne repozytorium

## Zasoby

- [Revit API Documentation](https://www.revitapidocs.com/)
- [IExternalApplication Interface](https://www.revitapidocs.com/)
- [Ribbon User Interface](https://www.revitapidocs.com/)
- [BitmapImage WPF](https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.imaging.bitmapimage)

# Kuryer və Çatdırılma Xidməti Sistemi

Müasir proqramlaşdırma dilləri - 1 fənni üzrə sərbəst iş. C# (.NET 8) + Windows Forms.

## İmkanlar
- Giriş pəncərəsi (istifadəçi: `admin`, şifrə: `1234`)
- Sifarişlər: əlavə et, redaktə, sil, kuryer təyin et, status dəyiş (Yeni → Kuryer təyin edildi → Yolda → Çatdırıldı / Ləğv), axtarış
- Kuryerlər və müştərilər: əlavə et, redaktə, sil
- Statistika paneli: cəmi, aktiv, çatdırılan, ləğv olunan sifarişlər və gəlir
- Məlumatlar `data.json` faylında saxlanır (verilənlər bazası quraşdırmaq lazım deyil)

## İşə salma
1. Visual Studio 2022 (".NET desktop development" iş yükü ilə) və .NET 8 SDK quraşdırın.
2. `CourierDelivery.csproj` faylını Visual Studio ilə açın.
3. `F5` düyməsi ilə işə salın.

Və ya terminalda: `dotnet run`

## Qovluq quruluşu
- `Models/` – sinifləri (Customer, Courier, Order, OrderStatus)
- `Data/DataStore.cs` – məlumatların saxlanması (JSON)
- `Forms/` – pəncərələr (LoginForm, MainForm, OrderForm, FieldsForm)
- `Program.cs` – giriş nöqtəsi

## GitHub-a yükləmək
```
git init
git add .
git commit -m "Kuryer və çatdırılma sistemi"
git branch -M main
git remote add origin https://github.com/ISTIFADECI_ADI/CourierDelivery.git
git push -u origin main
```

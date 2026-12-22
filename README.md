# Tələbə Siyahısı İdxalçısı

**Nihad Əliməmmədov** · C# · I semestr · 12-ci həftə

Proqram `students.json` faylını oxuyub hər tələbəni ayrıca yoxlayır. Düzgün məlumatlar cədvələ yazılır. Səhv olduqda aşağıdakı siyahıda elementin nömrəsi və səbəbi görünür. Proqram növbəti tələbənin yoxlanmasına davam edir.

## Proqramı necə açmaq olar?

1. ZIP arxivini qovluğa çıxarın və `Elimemmedov_Nihad_Bonus_Hefte12.sln` faylını Visual Studio-da açın.
2. NuGet vasitəsilə Newtonsoft.Json paketinin bərpasını gözləyin. Lazım gələrsə, Solution üzərində sağ klikləyib **Restore NuGet Packages** seçin.
3. **F5** düyməsi ilə proqramı başladın və **Faylı yüklə** düyməsinə basın.

Layihədə C# 7.3, Windows Forms, .NET Framework 4.8, System.IO və Newtonsoft.Json istifadə olunur. Visual Studio-da **.NET desktop development** və .NET Framework 4.8 Developer Pack quraşdırılmalıdır.

## Nümunə faylın nəticəsi

Yeddi tələbədən Aysel Həsənova, Rəşad Məmmədov və Elçin Quliyev cədvələ düşür. Digər dörd element üzrə xətalar aşağıda göstərilir.

| Element | Xətanın səbəbi |
| --- | --- |
| 3 | Yaş yerinə `abc` yazılıb. |
| 5 | 200 yaşı 16–60 aralığından kənardadır. |
| 6 | E-poçt ünvanı 2-ci elementdə istifadə olunub. |
| 7 | E-poçt ünvanı yoxdur. |

![Tələbə cədvəli və xəta siyahısı](screenshots/success.png)

## Fayl tapılmadıqda

Build zamanı `students.json` proqramın iş qovluğuna köçürülür. Həmin nüsxə olmadıqda proqram xəbərdarlıq göstərir. Faylı bərpa etdikdən sonra eyni pəncərədə yenidən yükləmək olar.

![Faylın tapılmadığını bildirən pəncərə](screenshots/file-not-found.png)

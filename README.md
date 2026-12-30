<p align="center"><img src="icon.png" width="112" alt="PrintPDF"></p>

# PrintPDF

[العربية](#العربية) · [English](#english) · [Download installer / تحميل المثبّت](https://github.com/music-dj/PrintPDF/releases/latest/download/PrintPDF-Setup.exe) · [Portable / نسخة محمولة](https://github.com/music-dj/PrintPDF/releases/latest/download/PrintPDF.exe)

## العربية

حوّل ملفات PSD وPSB وTIF وTIFF إلى PDF محليًا على ويندوز 10 أو 11 بمعمارية 64 بت. لا تحتاج إلى فوتوشوب أو خدمة تعمل في الخلفية.

1. شغّل **PrintPDF-Setup.exe** واختر العربية أو الإنجليزية للتثبيت لحسابك. واجهة المحوّل بالعربية.
2. انقر بزر الفأرة الأيمن على الملف واختر **تحويل إلى PDF**. في ويندوز 11 قد تجده تحت **إظهار المزيد من الخيارات**. يمكنك أيضًا فتح PrintPDF من قائمة ابدأ وسحب الملفات إليه.
3. ستجد الملف بجانب الأصل وبالاسم نفسه. عند تكرار الاسم يضيف البرنامج رقمًا ويحافظ على الملف السابق.

**جودة الطباعة** — يحفظ البرنامج عدد البكسلات وأبعاد الطباعة حسب الدقة المقروءة، ويضمّن ملف ICC إن وُجد ويستخدم ضغطًا بلا فقد. الناتج صورة مسطحة من صفحة واحدة. لا يحتفظ بالطبقات أو النص القابل للتحرير.

**حدود الصيغ** — يدعم صورة فوتوشوب المدمجة بتدرج رمادي أو RGB أو CMYK، بعمق 8 أو 16 بت وضغط RLE أو دون ضغط. فعّل Maximize Compatibility عند الحفظ. يدعم TIFF أحادي الصفحة بالاتجاه العادي دون شفافية، بتدرج رمادي أو RGB بعمق 8 أو 16 بت أو CMYK بعمق 8 بت. استخدم نسخة مسطحة عند وجود قنوات إضافية.

**التحديث والخصوصية** — لا يرفع البرنامج صورك. يتصل بـ GitHub لفحص رقم الإصدار فقط. افتح النافذة للفحص الكامل، فقد ينتهي التحويل السريع قبل وصول الرد. التحديث يدوي. لإلغاء التثبيت استخدم التطبيقات المثبّتة في إعدادات ويندوز. عند استخدام النسخة المحمولة أزل أمر القائمة من النافذة قبل نقلها.

## English

Convert PSD, PSB, TIF and TIFF files to single-page PDFs on 64-bit Windows 10 or 11. No Photoshop installation or resident service is required.

1. Run **PrintPDF-Setup.exe** for a per-user installation. Setup supports English and Arabic. The converter UI is Arabic.
2. Right-click a supported file and select **تحويل إلى PDF • PrintPDF**. On Windows 11, look under **Show more options**. Alternatively, launch PrintPDF from Start and drop files onto the window.
3. Find the PDF beside the source. Existing PDFs are preserved by numbering new copies.

**Output** preserves the pixel dimensions, physical size based on decoded resolution, color model and embedded ICC profile where present. Compression is lossless. Output is flattened without editable layers or text.

**Supported inputs** include raw or RLE Photoshop composites in grayscale, RGB or CMYK at 8 or 16 bits per channel. Save with Maximize Compatibility enabled. Use single-page, normally oriented TIFFs without alpha in 8/16-bit grayscale or RGB, or 8-bit CMYK. Extra Photoshop channels are omitted.

**Updates and privacy** — Conversion is local. The app requests version.txt from GitHub Releases and offers to open the download page. Short conversions may finish before the check completes. Launch the app directly for a full check. Uninstall from Windows Settings. For portable use, remove the context menu from the app before moving the executable.

### Build and test

Use PowerShell on Windows x64 with .NET Framework 4.8 and Inno Setup 7 with Arabic language files. Run from the repository root with ISCC on PATH.

~~~powershell
.\build.ps1
ISCC.exe setup.iss
python verify.py
~~~

Tests require Pillow and pypdf. The synthetic PSB test runs without external files. For the additional PSD and TIFF checks, place 300 ppi, 8-bit RGB and CMYK PSD samples with embedded ICC profiles in a local folder named ملفات psd. Samples are excluded from Git.

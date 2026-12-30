# الكود
- `App.cs` المدخل الوحيد. `Data.cs` الأنواع والسباقات والعدّة والتهجين (`Breed`) والحفظ (`Save`).
- `BirdSim.cs` قوانين الطيران بلا رسومات. السرعة واللفة واللياقة تُضبط هنا.
- `Fly.cs` السباق والتلواح والكاميرا والنتيجة. `Hud.cs` أزرار اللمس. `Menu.cs` القوائم. `Ui.cs` و`Ar.cs` أدوات الواجهة والعربية.
- `World.cs` الأرض والمسار والحلقات. `Props.cs` الناس والخيام والنخيل والقلعة. `Kit.cs` بناء المجسمات. `FalconModel.cs` الصقر وحركته.
- `Look.cs` الشمس والسماء والضباب. `Sfx.cs` الأصوات المحسوبة.
- صعوبة كل سباق: `rival` في `Data.Courses`. بعد أي تعديل شغّل `tools/check`.
- `Roam.cs` التجوال والمقناص والخريطة الكاملة. `Village.cs` القرية والمخيمات. `CarSim.cs` قوانين القيادة. `CarModel.cs` و`ManModel.cs` الأشكال. `Pay.cs` و`StoreLink.cs` الشراء.
- مقناص جديد: سطر في `Data.Grounds`، ونوع المخيم `camp3` في `Village.Camp`.


## 0.3.0
`Real.cs` قارئ المجسمات والمواد، `Splash.cs` شاشة البداية، `Ads.cs` الإعلانات. `ManModel` و`CarModel` و`FalconModel` صارت مجسمات منحوتة. `Kit.Solid` و`Kit.Ground` بدل `Kit.Toon`.

## 0.4.0
`Props.cs`: `Land` يقرأ `nature`، و`Dress` يركّب المواد (Solid وLeaf وWall) ونسخة البعيد، و`House` و`Bird`. `Kit.Far` للتبديل بين القريب والبعيد. `Kit.Wall` ملمس الجص.

## بعد ملاحظات TestFlight (بناء 5)
- `Roam.cs`: `Home()` رجوع مضمون لليد، `Track()/Chase()` مساعدة الصيد (أسهل لأول 10 صيدات)، `Teach()/Lead()/Guide()` التعليم والسهم، `Welcome()` نافذة البداية.
- `Menu.cs`: صفحة «كيف ألعب» ومفتاح «الاهتزاز». `Buzz.cs` مع `Plugins/iOS/NMBuzz.mm` للاهتزاز (يُختبر على الجوال فقط).
- `Ar.cs`: علامات «» تنعكس مع اتجاه السطر.

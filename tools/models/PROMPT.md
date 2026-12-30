# مجسمات ناموس الواقعية (اعتمدها غيث ودخلت اللعبة)
الملفات في `Assets/Resources/Models` و`Assets/Resources/Art`، ويقرؤها `Real.cs`.

- `nm.py` أدوات مشتركة وصيغة الملف `NMSH`. `look.py` يقرأها ويرسمها.
- `car.py` ثلاث سيارات بتصميم أصلي (شاص غمارة، جيب، غمارتين) مع الإضافات. قرار: لا نسخ لشكل سيارة حقيقية ولو بلا شعار.
- `man.py` ثلاثة وجوه و5 لفّات. الأجسام والثوب الأساسي من `ara3d`، والغترة محاكاة قماش. الوجه 1 هو النشمي بشماغ أحمر.
- `falcon.py` الصقر: `closed` جناح مطوي للجلوس، و`arm`/`hand` للطيران.
- `tent.py` الخيمة والنار.
- `tex.py` صور الوجوه والشماغ والريش.

إعادة البناء (بايثون مع `bpy`): `ara3d export --params people/n1.json ... --no-animations --out nk` للملفات الستة، ثم
`python3 man.py nk ../../Assets/Resources/Models/man.bytes /tmp`، و`python3 tex.py nk ../../Assets/Resources/Art`، و`python3 car.py ...car.bytes`، و`python3 falcon.py ...falcon.bytes`. المعاينة: `see_*.py`.

صور الشخصيات تُصدَّر من ara3d مع `ARA3D_TELEMETRY=0`.

## 0.4.0
- `plants_tex.py` صورة السعف والأوراق (`plants.png`). `nature.py` النخيل والأشجار والصخور والجمل والطرائد والبيوت. مقاسات البيوت `HOUSES` لازم تطابق `Village.House`.
- `far.py` يضيف النسخ الخفيفة `_far` للخيمة والبيوت والسيارات. **شغّله بعد أي إعادة بناء** لـ `tent.py` أو `nature.py` أو `car.py`، وإلا تختفي هذه الأشياء من بعيد.

## البكم الكبير (بانتظار اختيار غيث)
`truck.py` يصنع 3 أشكال أصلية (الدرع، الصقر، القلعة) و`see_truck.py ملف رقم front|back صورة.png` يصوّرها. لم يدخل اللعبة بعد. طلب غيث شكل تندرا؛ لا تُنسخ تصاميم الشركات ولا شعاراتها ولا أسماؤها.

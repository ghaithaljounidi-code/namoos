# متجر ناموس
- `site/` صفحتا الدعم والخصوصية (عربي وإنجليزي). المقرر نشرهما على namoos-support.majedksa.com **بموافقة غيث**. الرابط مكتوب في `App.Privacy` وزر الإعدادات، فإذا تغيّر الدومين غيّره هناك.
- `listing.md` نصوص المتجرين. `answers.md` إجابات الخصوصية والتصنيف وقائمة ما قبل التقديم.
- `screenshots/` صور حقيقية من اللعبة 2622x1206 (آيفون) وتصلح لجوجل بلاي.
- الصور تُؤخذ من `Namoos > 9 - Pictures for the stores` (تعمل وUnity بالخلفية) ثم `python3 tools/store/join.py Shots/Store out`.
- باقي: لقطات سباق ومقناص وقيادة جديدة، أيقونة واقعية بدل الكرتونية، صورة عرض جوجل 1024x500.

## الأيقونة (اختارها غيث 2026-12-30)
- الخيار رقم 1: شاهين حقيقي الشكل مع الغروب (مولّد بـ Canva)، ومكتوب عليه «ناموس» بخط اللعبة.
- `Assets/Icon/icon-1024.png` للعبة وApp Store (بدون شفافية)، `store/icon/google-512.png` لـ Google Play، `store/site/icon.png` لصفحة الدعم.
- المصدر: `store/icon/falcon_top.jpg` و`falcon_bottom.jpg`. إعادة الإنشاء: `python3 tools/store/icon.py store/icon/falcon_top.jpg store/icon/falcon_bottom.jpg Assets/Resources/Fonts/NamoosUI.ttf Assets/Icon/icon-1024.png`
- الاسم داخل دائرة أندرويد فما بينقص.

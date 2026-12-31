# متجر ناموس
- `site/` صفحتا الدعم والخصوصية (عربي وإنجليزي). **منشورتان** على https://namoos-support.digtialsolutionqa.cloud (دومين Digital Solution بطلب غيث، 2026-12-30). الرابط مكتوب في `App.Privacy` وزر الإعدادات، فإذا تغيّر الدومين غيّره هناك.
- `listing.md` نصوص المتجرين. `answers.md` إجابات الخصوصية والتصنيف وقائمة ما قبل التقديم.
- `screenshots/` صور حقيقية من اللعبة 2622x1206 (آيفون). `screenshots/google/` نفسها 2412x1206 لأن Google Play لا يقبل أعرض من 2:1.
- الصور تُؤخذ من `Namoos > 9 - Pictures for the stores` (تعمل وUnity بالخلفية) ثم `python3 tools/store/join.py Shots/Store out`.
- `icon/google-banner-1024x500.png` صورة العرض، من `tools/store/banner.py`.
- العمر المعتمد: 13+ على Google Play، و9+ تقريبًا على Apple (تحسبه من الإجابات).
- باقي: لقطة مقناص أقوى فيها الطريدة، وتجربة على جوال حقيقي.

## الأيقونة (اختارها غيث 2026-12-30)
- الخيار رقم 1: شاهين حقيقي الشكل مع الغروب (مولّد بـ Canva)، ومكتوب عليه «ناموس» بخط اللعبة.
- `Assets/Icon/icon-1024.png` للعبة وApp Store (بدون شفافية)، `store/icon/google-512.png` لـ Google Play، `store/site/icon.jpg` لصفحة الدعم.
- المصدر: `store/icon/falcon_top.jpg` و`falcon_bottom.jpg`. إعادة الإنشاء: `python3 tools/store/icon.py store/icon/falcon_top.jpg store/icon/falcon_bottom.jpg Assets/Resources/Fonts/NamoosUI.ttf Assets/Icon/icon-1024.png`
- الاسم داخل دائرة أندرويد فما بينقص.

- `review-reply.md` (2026-12-31): Apple طلبت معلومات (2.1 Information Needed) على 1.0.0 بناء 7. النص حُفظ في Review Notes. الباقي: فيديو من آيفون حقيقي يصوّره غيث، ثم الرد على Apple بنفس النص مع الفيديو، ثم إعادة الإرسال.

- 2026-12-31: أُرسل الرد على Apple (النص في `review-reply.md` مع فيديو من آيفون غيث فيه سباق كامل وشراء)، وحُفظ النص في Review Notes. بانتظار ردهم. ما انعمل Resubmit (الزر معطّل).

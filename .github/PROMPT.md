# بناء ناموس على GitHub
- كل الـ workflows يدوية. **لا تُشغَّل إلا بأمر غيث «بناء جيت هب».** الأسرار: ASC_KEY_ID, ASC_ISSUER_ID, ASC_KEY_P8 (يضيفها غيث، وقيمها لا تُكتب هنا).
- `ios.yml` (Namoos iOS): `key` ثم `build` للفحص ثم `upload` إلى TestFlight.
- مشروع Xcode: في Unity `Namoos > 6` مرتين (الأولى تحوّل إلى iOS) فيطلع `Builds/ios.zip`، والسجل `Builds/export.txt`.
- المستودع عام، فلا تُنشر ملفات محرك Unity: `tools/store/pack.sh` يشفّر الملف بالمفتاح العام الذي يطبعه وضع `key`، ويُرفع إلى فرع `xcode-export` (commit واحد). المفتاح الخاص في ذاكرة Actions فقط، ويُحذف إذا لم يُستعمل 7 أيام؛ عندها يُعاد `key` والتشفير.
- `page.yml` (Namoos store listing): `fill` نصوص وعمر، `shots` صور، `terms` مجاني وكل الدول عدا الصين، `build` ربط البناء، `iapshots` صورة صفحة الشراء (`store/screenshots/iap/shop.jpg` من الجوال). لا يرسل للمراجعة. النصوص في `tools/store/listing.json` من `store/listing.md`.
- `packs.yml` (Namoos purchases): `check` ثم `create`. الأسعار: 0.99 / 2.99 / 6.99 والنسخة الكاملة 9.99 دولار.

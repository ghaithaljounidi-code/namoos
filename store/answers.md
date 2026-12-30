# إجابات المتجرين (ناموس)

مبنية على الكود الفعلي: `Ads.cs` و`Pay.cs` و`Data.cs`. إذا أضفنا أونلاين أو تحليلات أو حسابات، تُعاد كلها.

## App Store Connect
- **Bundle ID:** com.ghaithaljonidi.namoos، آيفون فقط، بالعرض. الفئة: Games > Racing، ثم Simulation. السعر: مجاني. Copyright: 2026 Ghaith Aljonidi
- **Support URL:** https://namoos-support.digtialsolutionqa.cloud/ ، **Privacy URL:** https://namoos-support.digtialsolutionqa.cloud/privacy.html
- **Kids Category:** لا.
- **App Privacy (بسبب AdMob فقط، حسب إفصاح Google):** Coarse Location، Device ID، Product Interaction، Advertising Data، Crash Data، Performance Data، Other Diagnostic Data.
  الأغراض: Third-Party Advertising وAnalytics. Linked to user وTracking: **يُراجع من تقرير الخصوصية في Xcode (Generate Privacy Report) قبل الإجابة**، لأن بيان خصوصية مكتبة Google هو المرجع. لا نعرض طلب ATT ولا نستعمل IDFA.
- **Age Rating:** عنف كرتوني أو خيالي: Infrequent/Mild (الصقر يمسك طيورًا بلا دم ثم تُرقّم وتُطلق). قمار: لا. محتوى جنسي أو كحول أو رعب: لا. إعلانات: نعم. دردشة أو محتوى مستخدمين: لا. وصول ويب مفتوح: لا.
  **المطلوب 4+، لكن Apple تحسب العمر من الإجابات.** جواب العنف الكرتوني أعلاه قد يرفعه إلى 9+. لا تُغيَّر الإجابة لتناسب العمر؛ إذا أراد غيث 4+ مضمونة يتغيّر المقناص نفسه (مثل تصوير الطيور أو حلقات بدل مسكها).
- **Export Compliance:** تشفير HTTPS القياسي فقط (معفى).
- **المشتريات:** namoos_full غير استهلاكي، وثلاث باقات عملات استهلاكية. **تحتاج أسعار غيث**. أول شراء يُقدَّم مع النسخة نفسها.
- **Review Notes:**
```
No account is needed. The game is in Arabic. Tap the large gold button to enter the village, walk to the truck and tap the action button to drive. "أطلق الصقر" releases the falcon. "سباق" on the first page opens the races.
The shop is the gold "شراء" button next to the coins. A multiplication question for a parent appears before every purchase. "استرجاع المشتريات" restores the full version.
Ads: Google AdMob, rating G, child-directed treatment on every request, no tracking and no IDFA. No device permissions are requested.
```

## Google Play
- **التطبيق:** لعبة، مجانية، الفئة Racing. فيها إعلانات: نعم. مشتريات: لا في أول نسخة أندرويد.
- **Target audience:** من 4 سنوات، بقرار غيث (2026-12-30، بدل 13+): 5 وأقل، 6-8، 9-12، 13-15، 16-17، 18+. هذا يُدخل اللعبة في **سياسة العائلات**، فيلزم قبل التقديم:
  - إعلانات من مكتبة معتمدة للعائلات فقط: AdMob وحده بلا وسطاء (Mediation)، وتأكيد أن نسخة المكتبة المستعملة في قائمة Google المعتمدة.
  - لا يُرسل معرّف الإعلانات لأحد (`NamoosAdId.cs`)، ويُفحص ملف AAB.
  - سياسة Google تذكر شاشة عمر محايدة للجمهور المختلط. نحن نعامل كل اللاعبين معاملة الأطفال؛ يُراجع عند التعبئة إن كانت الشاشة مطلوبة مع ذلك.
  - الإعلان بين الطلعات يُغلق بسهولة ولا يظهر عند فتح اللعبة.
- **Advertising ID:** لا (`NamoosAdId.cs` يشيل الإذن من البناء؛ يُتأكد من ملف AAB).
- **App access:** كل شيء متاح بلا تسجيل.
- **Data safety:** يجمع ويشارك: نعم (Google AdMob). مشفّر أثناء النقل: نعم. طلب حذف: لا توجد حسابات ولا بيانات عندنا.

| النوع | يُجمع | يُشارك | الغرض |
|---|---|---|---|
| Approximate location (من IP) | نعم | نعم | إعلانات، تحليلات، منع احتيال |
| App interactions | نعم | نعم | إعلانات، تحليلات، منع احتيال |
| Crash logs وDiagnostics | نعم | نعم | إعلانات، تحليلات، منع احتيال |
| Device or other IDs (App set ID) | نعم | نعم | إعلانات، تحليلات، منع احتيال |

- **IARC:** عنف خفيف ضد حيوانات بلا دم، وبقية الأسئلة لا.
- **حساب شخصي:** غالبًا يُطلب اختبار مغلق (12 مختبرًا، 14 يومًا) قبل النشر.

## قبل التقديم
- [x] نشر صفحتي `store/site` على namoos-support.digtialsolutionqa.cloud، والرابطان يعملان بـ https
- [ ] تجربة على جوال حقيقي
- [ ] أسعار المشتريات
- [ ] شراء واسترجاع في Sandbox
- [ ] تقرير خصوصية Xcode
- [ ] بعد النشر: ربط التطبيقين في AdMob، وملف app-ads.txt

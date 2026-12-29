# فحص بدون Unity
من جذر المشروع:
```
mcs -r:System.Xml.dll -out:/tmp/check.exe tools/check/Stub.cs tools/check/Test.cs Assets/Scripts/*.cs Assets/Editor/*.cs
mono /tmp/check.exe                 # القوانين والأزرار والتوازن
mono /tmp/check.exe shots /tmp/sc   # يكتب المشاهد
CHROME=... node tools/check/view.js /tmp/sc /tmp/out   # يرسمها صورًا (three وplaywright-core)
```
`Stub.cs` بديل صغير لواجهات Unity، فنجاحه لا يغني عن التجربة داخل Unity.

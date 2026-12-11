# Subway Surfers Clone — Unity 3D

لعبة ركض لا نهائية 3D تشبه Subway Surfers، مبنية بـ Unity بلغة C#.

## محتوى المشروع
- `Assets/Scripts/PlayerController.cs` — تحكم اللاعب، القفز، الانزلاق، الانتقال بين المسارات (لوحة مفاتيح ولمس شاشة).
- `Assets/Scripts/GameManager.cs` — إدارة النقاط ونهاية اللعبة وإعادة التشغيل.
- `Assets/Scripts/ObstacleSpawner.cs` — توليد العوائق والعملات تلقائياً.
- `Assets/Scripts/CameraFollow.cs` — كاميرا تتبع اللاعب.
- `Assets/Scripts/UIManager.cs` — واجهة المستخدم (النقاط، شاشة النهاية، زر إعادة التشغيل).
- `Assets/Scripts/Coin.cs` — جمع العملات.
- `Assets/Scripts/Obstacle.cs` — العوائق.
- `.github/workflows/android-build.yml` — سير عمل GitHub Actions لبناء ملف APK للأندرويد.

## كيفية البناء محلياً (Unity Editor)
1. ثبت [Unity Hub](https://unity.com/download) ونسخة Unity 2021.3 LTS أو أحدث.
2. افتح Unity Hub وأضف هذا المجلد كمشروع موجود.
3. من `File > Build Settings` اختر `Android` ثم اضغط `Switch Platform`.
4. من `File > Build Settings` أضف المشهد الحالي إلى `Scenes In Build`.
5. وصل هاتف أندرويد بالUSB وفعل `USB Debugging`.
6. اضغط `Build and Run` واختر مجلد لحفظ ملف `.apk`.

## كيفية البناء عبر GitHub Actions
1. Fork هذا الريبو إلى حسابك.
2. اذهب إلى `Settings > Secrets and variables > Actions` وأضف:
   - `UNITY_LICENSE`: ملف الترخيص الخاص بك من Unity (أو Serial).
   - `UNITY_EMAIL`: بريد حساب Unity.
   - `UNITY_PASSWORD`: كلمة مرور حساب Unity.
3. اذهب إلى تبويب `Actions` وشغل سير العمل `Build Android APK`.
4. بعد الانتهاء، حمل ملف `.apk` من قسم Artifacts.

## ملاحظات
- الكود غير مختبر فعلياً داخل محرر Unity، وهو جاهز للنسخ واللصق.
- لإضافة نماذج ثلاثية الأبعاد (Player، Obstacle، Coin)، أنشئ كائنات في المشهد وأضف لها السكربتات المقابلة والـ Tags (`Player`، `Obstacle`).
- للتشغيل على اللمس، يعتمد الكود على مناطق الشاشة (يسار/يمين للانتقال بين المسارات، أعلى/أسفل للقفز والانزلاق).
# 3. نظام الأعلام والمتغيرات العالمية (Flags & Global Variables System)

> هذا هو **العمود الفقري** للعبة السردية. الحوار والمشاهد والكاميرات كلها قابلة للاستبدال — أما ذاكرة القرارات فهي اللعبة نفسها.

## المتطلبات الهندسية

نظام يحفظ **آلاف** القرارات يجب أن يحقق:

1. **مصدر حقيقة وحيد (Single Source of Truth):** لا يجوز أن يخزن أي نظام آخر (حوار، مشهد، شخصية) نسخته الخاصة من قرار. الجميع يسأل `StoryState`.
2. **مفاتيح نصية بأسلوب Namespacing:** `ep1.saved_friend_a` وليس `savedFriendA` — قابلة للتوليد من أدوات خارجية، وقابلة للفرز والتدقيق.
3. **أنواع قيم محدودة عمداً:** `bool / int / string` فقط. كل ما هو أعقد (علاقة كليمنتاين بك) يُبنى من هذه الأنواع (`clem.trust = 7`).
4. **قيم افتراضية آمنة:** طلب علم غير موجود يرجع `false / 0 / ""` — لا استثناءات ولا انهيار. هذا يعني أن إضافة قرار جديد في الحلقة 3 لا يكسر حفظات الحلقة 1.
5. **أحداث تغيّر (Change Events):** الأنظمة الأخرى تشترك في `OnFlagChanged` بدل أن تفحص كل إطار (Polling).
6. **تسلسل رخيص (Cheap Serialization):** القاموس كله يُكتب JSON في أقل من ملّي ثانية — الحفظ التلقائي بعد كل قرار ممكن بلا تلعثم.

## المعمارية

```
                    ┌──────────────────────┐
  DialogueManager ──► يكتب عبر StoryEffect  │
  Triggers/Scenes ──► يكتب SetFlag() مباشرة │
                    │      StoryState       │──► OnFlagChanged (Event)
  SceneBranchRouter ► يقرأ GetBool/GetInt   │        │
  DialogueChoice ───► يقرأ عبر StoryCondition│        ▼
                    └─────────┬────────────┘   أنظمة تستمع (UI، شخصيات...)
                              │
                        SaveSystem (JSON)
                     %AppData%/.../save_slot_0.json
```

### لماذا قاموس String→Value وليس أصنافاً مخصصة لكل قرار؟

في لعبة بآلاف القرارات، إنشاء `class Episode1Decisions { bool savedDoug; ... }` يعني:
- كل قرار جديد = تعديل كود + إعادة Compile + كسر التوافق مع الحفظات القديمة.
- الكُتّاب لا يستطيعون إضافة قرارات بدون مبرمج.

القاموس المرن + اصطلاح تسمية صارم يعطيك **نظام بيانات مفتوح** يتوسع بلا كود. الثمن هو فقدان فحص الأنواع وقت الترجمة، ونعوّضه بـ:
- صنف `FlagKeys` يجمع المفاتيح المهمة كثوابت (`public const string SavedFriendA = "ep1.saved_friend_a";`).
- أداة تدقيق (Validation) في المحرر تمسح كل `StoryEffect/StoryCondition` وتبلّغ عن مفتاح مكتوب خطأ (خطوة لاحقة).

## الكود

كامل في [`Assets/Scripts/Core/`](../Assets/Scripts/Core/):

- **`StoryState.cs`** — القاموس المركزي، أحداث التغيير، القيم الافتراضية الآمنة، وثوابت `FlagKeys`.
- **`SaveSystem.cs`** — كتابة/قراءة JSON من `Application.persistentDataPath` مع خانات حفظ متعددة.

### الاستخدام — إنشاء متغير عند اتخاذ قرار

```csharp
// عند اختيار اللاعب إنقاذ الصديق "أ" (من داخل حوار: يحدث تلقائياً عبر StoryEffect،
// ومن أي كود آخر — مشهد QTE مثلاً — هكذا):
StoryState.Instance.SetBool("ep1.saved_friend_a", true);
StoryState.Instance.Increment("clem.trust", +1);
SaveSystem.AutoSave(); // حفظ فوري بعد القرارات المصيرية
```

### الاستخدام — فحص المتغير في مشهد لاحق

```csharp
// في بداية الحلقة الثانية:
if (StoryState.Instance.GetBool("ep1.saved_friend_a"))
    friendA_Prefab.SetActive(true);      // الصديق حي ويظهر في المخيم
else
    memorialPhoto_Prefab.SetActive(true); // صورته على جدار التذكار

// أو تحميل نسخة مختلفة كاملة من المشهد (انظر SceneBranchRouter):
sceneRouter.LoadBranchedScene();
```

المثال المتكامل الجاهز للتشغيل في [`Assets/Scripts/Examples/Example_Ep1_Barn.cs`](../Assets/Scripts/Examples/Example_Ep1_Barn.cs).

## ملاحظات إنتاجية (لما بعد النموذج الأولي)

- **إصدارات الحفظ (Save Versioning):** أضف حقل `version` في ملف الحفظ من اليوم الأول؛ ستحتاجه عند أول Patch يغيّر معنى علم.
- **التدقيق التحليلي:** سجّل كل `SetFlag` مع طابع زمني في قائمة `decisionLog` — يمنحك مجاناً شاشة "إحصائيات اللاعبين اختاروا مثلك 43%" الشهيرة في نهاية حلقات Telltale.
- **لا تحفظ مواقع الأشياء هنا:** `StoryState` للقرارات السردية فقط. حالة العالم الفيزيائية (مكان اللاعب، الأبواب المفتوحة) نظام حفظ منفصل يُبنى فوق نفس `SaveSystem`.

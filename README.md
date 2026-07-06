# نموذج أولي للعبة 3D سردية تفاعلية (أسلوب Telltale)

> **الدور:** مهندس ألعاب رئيسي ورئيس مصممي الأنظمة (Lead Game Engineer & Systems Designer)
> **الهدف:** المخطط الهندسي + الكود الأساسي لأنظمة لعبة سردية بأسلوب The Walking Dead — بدون قصة، أنظمة فقط.

---

## 📋 خريطة المشروع

| القسم | المستند / الكود |
|---|---|
| 1. التقنيات والأدوات (Tech Stack) | [`Docs/01_TechStack.md`](Docs/01_TechStack.md) |
| 2. هندسة نظام الحوار | [`Docs/02_DialogueSystem.md`](Docs/02_DialogueSystem.md) + [`Assets/Scripts/Dialogue/`](Assets/Scripts/Dialogue/) |
| 3. نظام الأعلام والمتغيرات (Save State) | [`Docs/03_FlagsAndSaveState.md`](Docs/03_FlagsAndSaveState.md) + [`Assets/Scripts/Core/`](Assets/Scripts/Core/) |
| 4. ميكانيكيات اللعب 3D | [`Docs/04_GameplayMechanics.md`](Docs/04_GameplayMechanics.md) + [`Assets/Scripts/Player/`](Assets/Scripts/Player/) و [`Assets/Scripts/Interaction/`](Assets/Scripts/Interaction/) |
| 5. التفرعات والالتئام (Bottlenecks) | [`Docs/05_BranchingAndBottlenecks.md`](Docs/05_BranchingAndBottlenecks.md) + [`Assets/Scripts/Branching/`](Assets/Scripts/Branching/) |
| أمثلة استخدام متكاملة | [`Assets/Scripts/Examples/`](Assets/Scripts/Examples/) |

---

## 🏗️ القرار الهندسي المختصر (TL;DR)

- **المحرك:** Unity (URP) — الأسرع لبناء نموذج أولي سردي، وأدوات الحوار فيه أنضج (التفاصيل في مستند 01).
- **تمثيل الحوار:** `ScriptableObject` لكل عقدة حوارية في مرحلة النموذج الأولي، مع مسار ترقية لاحق إلى أداة Node-based أو Ink.
- **الذاكرة السردية:** مدير حالة مركزي واحد (`StoryState`) يخزن كل القرارات كـ Flags في قاموس قابل للحفظ كـ JSON — *كل* الأنظمة الأخرى تقرأ وتكتب من خلاله فقط.
- **وهم الاختيار:** التفرع في **التفاصيل** (جُمل، مواقف شخصيات، من حي ومن ميت) والالتئام في **الهيكل** (نفس المشاهد الرئيسية) — نمط Branch → Bottleneck → Branch.

---

## 🗂️ بنية السكربتات

```
Assets/Scripts/
├── Core/
│   ├── StoryState.cs           # مدير الأعلام والمتغيرات العالمية (القلب النابض)
│   └── SaveSystem.cs           # حفظ/تحميل الحالة كـ JSON على القرص
├── Dialogue/
│   ├── DialogueNode.cs         # العقدة الحوارية (ScriptableObject)
│   ├── DialogueChoice.cs       # خيار واحد داخل العقدة + شروطه + آثاره
│   ├── StoryEffect.cs          # "أثر" يعدل StoryState (مثل: كليمنتاين تذكرت ذلك)
│   ├── StoryCondition.cs       # شرط يُفحص ضد StoryState لإظهار/إخفاء خيار
│   └── DialogueManager.cs      # مشغّل الحوار + مؤقّت الاختيار (Timed Choices)
├── Player/
│   └── ThirdPersonController.cs # تحكم منظور ثالث بطيء مناسب للاستكشاف
├── Interaction/
│   ├── IInteractable.cs        # الواجهة البرمجية لأي شيء قابل للتفاعل
│   ├── PlayerInteractor.cs     # كشف ما ينظر إليه اللاعب (SphereCast)
│   ├── InteractableNPC.cs      # شخصية: تحدث / انظر
│   └── InteractableObject.cs   # باب أو غرض: افتح / انظر / خذ
├── Branching/
│   └── SceneBranchRouter.cs    # يقرر أي نسخة من المشهد تُحمَّل بناءً على الأعلام
└── Examples/
    └── Example_Ep1_Barn.cs     # مثال متكامل: قرار → علم → فحص في مشهد لاحق
```

## ⚡ كيف تشغّل النموذج الأولي

1. أنشئ مشروع Unity جديد (قالب **3D URP**)، إصدار 2022.3 LTS أو أحدث.
2. انسخ مجلد `Assets/Scripts/` إلى مشروعك.
3. ثبّت من Package Manager: **Cinemachine** و **Input System** (اختياري — الكود الحالي يستخدم Input Manager القديم للبساطة).
4. اتبع خطوات التركيب في نهاية كل مستند داخل `Docs/`.

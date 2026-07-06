# 4. ميكانيكيات اللعب 3D (Gameplay Loop)

حلقة اللعب في لعبة Telltale-style بسيطة عمداً — لأنها خادمة للسرد لا منافسة له:

```
استكشاف بطيء ──► اقتراب من شيء ──► ظهور خيارات تفاعل ──► تفاعل
     ▲               (نظرة/مسافة)     (تحدث/انظر/خذ)         │
     │                                                       ▼
     └────────────── نهاية الحوار/الحدث ◄──── حوار أو Cutscene أو قرار
```

## أ. التحكم بالشخصية من المنظور الثالث

الكود: [`Assets/Scripts/Player/ThirdPersonController.cs`](../Assets/Scripts/Player/ThirdPersonController.cs)

قرارات التصميم المقصودة لـ"استكشاف بطيء":

| القرار | لماذا |
|---|---|
| `CharacterController` وليس `Rigidbody` | لا نحتاج فيزياء حقيقية؛ نحتاج حركة متوقعة 100% تخدم المشاهد المرسومة يدوياً |
| سرعة مشي منخفضة (2 م/ث) وركض خفيف (3.5 م/ث) | إيقاع Telltale — الركض السريع يكسر التوتر ويجعل المستويات تبدو صغيرة |
| دوران الشخصية نحو اتجاه الحركة بتنعيم (Smooth Rotation) | مظهر سينمائي؛ الشخصية "تلتفت" لا "تنقلب" |
| الحركة نسبية للكاميرا (Camera-relative) | المتوقع مع كاميرا Cinemachine حرة |
| قفل الحركة عبر خاصية `MovementLocked` | `DialogueManager` يقفل الحركة أثناء الحوار — عبر خاصية واحدة لا بتعطيل المكوّن |

**الكاميرا:** لا تكتب كود كاميرا. ضع **Cinemachine FreeLook** (للاستكشاف) و **Virtual Cameras** ثابتة للحوارات، وبدّل بينها برفع/خفض الـ Priority — هذا حرفياً سير عمل Telltale.

## ب. نظام التفاعل مع الأشياء (Interaction System)

الكود: [`Assets/Scripts/Interaction/`](../Assets/Scripts/Interaction/)

### كيف يعرف المحرك أن اللاعب ينظر إلى "باب" أو "شخصية"؟

ثلاث تقنيات كشف، ولماذا اخترنا الثالثة:

1. **Trigger Colliders حول كل شيء:** يكشف *القرب* لا *النظر* — تقف بجانب بابين فيختلط الأمر. ❌
2. **Raycast رفيع من الكاميرا:** دقيق جداً لدرجة الإزعاج — تصويب بكسل-دقيق على مقبض الباب. مناسب لـ FPS لا لمنظور ثالث. ❌
3. **SphereCast من الكاميرا/الصدر + فلترة زاوية ومسافة:** ✅ شعاع "سميك" (نصف قطر ~0.4م) يغفر أخطاء التصويب الصغيرة، مع طبقة فيزيائية مخصصة `Interactable` كي لا نفحص إلا ما يهم.

### المعمارية: فصل الكشف عن السلوك

```
PlayerInteractor (على اللاعب)                IInteractable (واجهة)
├─ SphereCast كل إطار على طبقة Interactable   ├─ InteractableNPC   (تحدث / انظر)
├─ يمسك "الهدف الحالي" ويطلق أحداث            ├─ InteractableObject (افتح / انظر / خذ)
│   OnTargetChanged ──────────────────────►   └─ أي شيء مستقبلاً (زومبي، لغز...)
└─ عند الضغط: يستدعي target.GetActions()
                        └─ كل Action = تسمية + Delegate ينفَّذ عند الاختيار
```

**النقطة الهندسية المهمة:** `PlayerInteractor` لا يعرف ما هو "الباب" ولا "الشخصية". يعرف فقط واجهة `IInteractable` التي ترجع قائمة أفعال `(تسمية, دالة)`. إضافة نوع تفاعل جديد = صنف جديد يطبّق الواجهة، **صفر تعديل** على كود اللاعب — مبدأ Open/Closed.

الأفعال نفسها تستطيع فحص `StoryState`: شخصية ترفض الكلام معك إن كنت كذبت عليها (`if (StoryState.Instance.GetBool("ep1.lied_to_clem")) ...`) — وهكذا تلتحم ميكانيكيات الـ 3D مع الذاكرة السردية.

### خطوات التركيب في المشهد

1. أنشئ Layer باسم `Interactable` (رقم 6 افتراضاً في الكود).
2. اللاعب: `CharacterController` + `ThirdPersonController` + `PlayerInteractor` + كاميرا Cinemachine FreeLook تتبعه.
3. أي باب/غرض: Collider + `InteractableObject` على طبقة `Interactable`.
4. أي شخصية: Collider + `InteractableNPC` واربط حقل `dialogueEntryNode` بعقدة حوار.
5. واجهة: اربط أحداث `PlayerInteractor.OnTargetChanged` بإظهار Prompt ("E - تحدث")، وأحداث `DialogueManager` بلوحة الحوار.

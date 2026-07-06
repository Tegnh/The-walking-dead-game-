using System;
using System.Collections.Generic;

namespace Narrative.Interaction
{
    /// <summary>
    /// فعل تفاعل واحد: تسمية تُعرض على الشاشة ("تحدث"، "انظر"، "خذ")
    /// ودالة تُنفَّذ عند اختياره.
    /// </summary>
    public readonly struct InteractionAction
    {
        public readonly string Label;
        public readonly Action Execute;

        public InteractionAction(string label, Action execute)
        {
            Label = label;
            Execute = execute;
        }
    }

    /// <summary>
    /// العقد البرمجي بين اللاعب وأي شيء قابل للتفاعل في العالم.
    /// PlayerInteractor لا يعرف "باباً" ولا "شخصية" — يعرف هذه الواجهة فقط.
    /// نوع تفاعل جديد = صنف جديد يطبّقها، صفر تعديل على كود اللاعب (Open/Closed).
    /// </summary>
    public interface IInteractable
    {
        /// <summary>الاسم المعروض فوق الشيء عند النظر إليه ("كليمنتاين"، "باب الحظيرة").</summary>
        string DisplayName { get; }

        /// <summary>
        /// الأفعال المتاحة *الآن* — تُستدعى كل مرة يُستهدف فيها الشيء،
        /// فيمكنها فحص StoryState وإرجاع أفعال مختلفة حسب القرارات السابقة.
        /// </summary>
        List<InteractionAction> GetActions();

        /// <summary>تُستدعى عند بدء/انتهاء استهداف اللاعب — لتشغيل تأثير التوهج (Highlight).</summary>
        void OnFocusGained();
        void OnFocusLost();
    }
}

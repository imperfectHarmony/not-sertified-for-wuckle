using DG.Tweening;
using Febucci.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NefariousWuckleMod.Functions
{
    public static class NoticeFunction
    {
        private static GameObject? notice;
        private static CanvasGroup? noticeGroup;
        private static Sequence? noticeSequence;

        public static void ShowNotice(
            string message,
            float fontSize = 52f,
            string color = "#FF2F39",
            string fontName = "Ticketing SDF GreyGlow",
            float yPosition = 280f,
            float fadeInDuration = 0.3f,
            float visibleDuration = 3f,
            float fadeOutDuration = 0.5f
        )
        {
            Clear();

            notice = new GameObject("NefariousWuckle_Notice");
            UnityEngine.Object.DontDestroyOnLoad(notice);

            Canvas canvas = notice.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 101;

            noticeGroup = notice.AddComponent<CanvasGroup>();
            noticeGroup.alpha = 0f;

            CanvasScaler scaler = notice.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            TextMeshProUGUI text = new GameObject(
                "Text",
                typeof(RectTransform)
            ).AddComponent<TextMeshProUGUI>();
            TextAnimator_TMP animator = text.gameObject.AddComponent<TextAnimator_TMP>();

            text.transform.SetParent(notice.transform, false);

            text.rectTransform.sizeDelta = new Vector2(1600f, 250f);
            text.rectTransform.anchoredPosition = new Vector2(0f, yPosition);

            text.font = UtilFunctions.GetFont(fontName);
            text.fontSize = fontSize;
            text.color = UtilFunctions.Hex(color);
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;
            text.text = message;

            CanvasGroup group = noticeGroup;

            noticeSequence = DOTween.Sequence().SetUpdate(true);

            noticeSequence.Append(group.DOFade(1f, fadeInDuration));

            noticeSequence.AppendInterval(visibleDuration);

            noticeSequence.Append(group.DOFade(0f, fadeOutDuration));

            noticeSequence.OnComplete(Clear);
        }

        public static void Clear()
        {
            if (noticeSequence != null && noticeSequence.IsActive())
                noticeSequence.Kill();

            noticeSequence = null;

            if (notice != null)
                UnityEngine.Object.Destroy(notice);

            notice = null;
            noticeGroup = null;
        }
    }
}

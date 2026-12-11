using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UIAgent.Templates
{
    /// <summary>
    /// SDK-agnostic debug popup for simulating ad success and failure callbacks.
    /// The project ad facade owns when this popup opens and what each callback means.
    /// </summary>
    public sealed class AdDebugPopupTemplate : MonoBehaviour
    {
        [SerializeField] private TMP_Text labelText;
        [SerializeField] private TMP_Text infoText;
        [SerializeField] private Button successButton;
        [SerializeField] private Button failButton;
        [SerializeField] private RectTransform contentPanel;

        private Action onSuccess;
        private Action onFail;
        private Coroutine showRoutine;

        public void Configure(
            TMP_Text label,
            TMP_Text info,
            Button success,
            Button fail,
            RectTransform panel)
        {
            labelText = label;
            infoText = info;
            successButton = success;
            failButton = fail;
            contentPanel = panel;
        }

        public void Show(string adKind, string adType, string adModule, Action success, Action fail)
        {
            Show(
                string.Format("{0}\nadType: {1}\nadModule: {2}", adKind, adType, adModule),
                success,
                fail);
        }

        public void Show(string info, Action success, Action fail)
        {
            onSuccess = success;
            onFail = fail;
            if (labelText != null) labelText.text = "Ad Debug";
            if (infoText != null) infoText.text = info ?? string.Empty;
            gameObject.SetActive(true);
            PlayShowAnimation();
        }

        public void Hide()
        {
            onSuccess = null;
            onFail = null;
            gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            successButton?.onClick.AddListener(HandleSuccess);
            failButton?.onClick.AddListener(HandleFail);
        }

        private void OnDisable()
        {
            successButton?.onClick.RemoveListener(HandleSuccess);
            failButton?.onClick.RemoveListener(HandleFail);
            if (showRoutine != null)
            {
                StopCoroutine(showRoutine);
                showRoutine = null;
            }
        }

        private void HandleSuccess()
        {
            var callback = onSuccess;
            Hide();
            callback?.Invoke();
        }

        private void HandleFail()
        {
            var callback = onFail;
            Hide();
            callback?.Invoke();
        }

        private void PlayShowAnimation()
        {
            if (contentPanel == null || !isActiveAndEnabled)
            {
                return;
            }

            if (showRoutine != null)
            {
                StopCoroutine(showRoutine);
            }

            showRoutine = StartCoroutine(ScaleIn());
        }

        private IEnumerator ScaleIn()
        {
            const float duration = 0.22f;
            var elapsed = 0f;
            contentPanel.localScale = Vector3.zero;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                var t = Mathf.Clamp01(elapsed / duration);
                var eased = 1f - Mathf.Pow(1f - t, 3f);
                var overshoot = Mathf.Sin(t * Mathf.PI) * 0.08f;
                contentPanel.localScale = Vector3.one * (eased + overshoot);
                yield return null;
            }

            contentPanel.localScale = Vector3.one;
            showRoutine = null;
        }
    }
}

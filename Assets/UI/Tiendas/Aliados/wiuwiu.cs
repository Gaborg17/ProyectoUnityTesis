using UnityEngine;
using DG.Tweening;

public class BlinkCanvasGroup : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float duration = 1f;
    [SerializeField] private Ease ease = Ease.InOutSine;

    private Tween fadeTween;

    private void OnEnable()
    {
        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        canvasGroup.alpha = 1f; // Empieza en 100%

        fadeTween = canvasGroup
            .DOFade(0f, duration) // Baja a 0%
            .SetEase(ease)
            .SetLoops(-1, LoopType.Yoyo) // Infinito ida y vuelta
            .SetLink(gameObject); // Se destruye limpio si destruyen el objeto
    }

    private void OnDisable()
    {
        fadeTween?.Kill();
    }
}
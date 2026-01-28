using UnityEngine;
using DG.Tweening;

public class BasketAnimation : MonoBehaviour
{
    [SerializeField] private GameObject _mechanism; // ничего не делаем
    [SerializeField] private GameObject _gear;      // шестерёнка
    [SerializeField] private GameObject _hole;      // чёрная дыра

    private Tween _gearRotationTween;
    private Tween _holeScaleTween;
    private Tween _holeRotationTween;

    /// <summary>
    /// Запуск анимации шестерёнки и чёрной дыры
    /// </summary>
    public void PlayAnimation()
    {
        _gearRotationTween = _gear.transform
            .DORotate(new Vector3(0, 0, 30), 0.3f, RotateMode.LocalAxisAdd)
            .OnComplete(() =>
            {
                _hole.transform.localScale = Vector3.zero;
                _holeScaleTween = _hole.transform
                    .DOScale(Vector3.one, 0.8f)
                    .SetEase(Ease.OutBack)
                    .OnComplete(() =>
                    {
                        _holeRotationTween = _hole.transform
                            .DORotate(new Vector3(0, 0, 360), 4f, RotateMode.LocalAxisAdd)
                            .SetEase(Ease.Linear)
                            .SetLoops(-1); 
                    });
            });
    }

    /// <summary>
    /// Остановка всех анимаций
    /// </summary>
    public void StopAnimation()
    {
        _gearRotationTween?.Kill();
        _holeScaleTween?.Kill();
        _holeRotationTween?.Kill();

        _gear.transform.rotation = Quaternion.identity;
        _hole.transform.localScale = Vector3.zero;
        _hole.transform.rotation = Quaternion.identity;
    }
}
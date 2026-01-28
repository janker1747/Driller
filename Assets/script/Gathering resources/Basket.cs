using UnityEngine;
using DG.Tweening;

public class Basket : MonoBehaviour
{
    [SerializeField] private float _duration;

    private ResourceBuffer _resourceBuffer = new ResourceBuffer();
    private IResourse _rock;
    private Sequence _sequence;

    private void OnDestroy()
    {
        _sequence?.Kill(); 
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        _rock = other.GetComponent<IResourse>();

        if (_rock != null)
        {
            _resourceBuffer.AddBuffer(_rock);
            AnimationScale(other.gameObject); 
        }
    }

    private void AnimationScale(GameObject rock)
    {
        _sequence = DOTween.Sequence();

        _sequence.Append(rock.transform.DORotate(
            new Vector3(0f, 0f, 360f),
            _duration,
            RotateMode.FastBeyond360
        ));

        _sequence.Join(rock.transform.DOScale(0f, _duration));

        _sequence.SetEase(Ease.OutBounce)
            .OnComplete(() => Destroy(rock));
    }
}
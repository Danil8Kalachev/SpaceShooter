using UnityEngine;
using DG.Tweening;
using Zenject;

public class WeaponRecoil : MonoBehaviour
{
    [SerializeField] private float _recoilDuration;
    [SerializeField] private float _recoilAmount;
    [SerializeField] private Vector3 _recoilDirection;

    private Vector3 _initialPosition;
    private Tween _recoilTween;

    [Inject]
    public void Init()
    {
        _initialPosition = transform.localPosition;
    }

    private void OnDestroy()
    {
        _recoilTween?.Kill();
    }

    public void ApplyRecoil()
    {
        _recoilTween?.Kill();
        if (this != null && transform != null)
        {
            _recoilTween = transform.DOLocalMove(_initialPosition + _recoilDirection * _recoilAmount, _recoilDuration / 2)
                .SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    if (this != null && transform != null)
                    {
                        transform.DOLocalMove(_initialPosition, _recoilDuration / 2).SetEase(Ease.InQuad);
                    }
                });
        }
    }
}

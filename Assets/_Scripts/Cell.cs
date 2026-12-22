using DG.Tweening;
using UnityEngine;

public class Cell : MonoBehaviour
{
    [HideInInspector] public Color Color;
    [HideInInspector] public Vector2Int Position;
    public bool IsStartTweenPlaying => startAnimation.IsActive();
    public bool IsStartMovePlaying => startMoveAnimation.IsActive();
    public bool hasSelectedMoveFinished => !selectedMoveAnimationTime.IsActive();
    public bool hasMoveFinished => !moveAnimation.IsActive();

    [SerializeField] private SpriteRenderer _backGroundSprite;
    [SerializeField] private float _startScaleTotalDelay = 0.04f;
    [SerializeField] private float _startScaleTotalTime = 0.2f;
    [SerializeField] private float _startMoveAnimationTime = 0.32f;
    [SerializeField] private float _selectedMoveAnimationTime = 0.16f;
    [SerializeField] private float _moveAnimationTime = 0.32f;

    private Tween startAnimation;
    private Tween startMoveAnimation;
    private Tween selectedMoveAnimationTime;
    private Tween moveAnimation;

    private const int FRONT = 1;
    private const int BACK = 0;



    public void Init(Color color, int x, int y)
    {
        Color = color;
        _backGroundSprite.color = Color;
        Position = new Vector2Int(x, y);
        transform.localPosition = new Vector3(x, y, 0);
        transform.localScale = Vector3.zero;
        float delay = (x + y) * _startScaleTotalDelay;
        startAnimation = transform.DOScale(1f, _startScaleTotalTime);
        startAnimation.SetEase(Ease.OutExpo);
        startAnimation.SetDelay(0.5f + delay);
        startAnimation.Play();
    }

}

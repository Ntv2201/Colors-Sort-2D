using DG.Tweening;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public static int Rows;
    public static int Cols;

    [SerializeField] private Level _currentLevelData;
    [SerializeField] private TMP_Text _levelText;
    [SerializeField] private TMP_Text _movesText;
    [SerializeField] private TMP_Text _bestText;
    [SerializeField] private Transform _playButtonTransform;
    [SerializeField] private Transform _gridParent;
    [SerializeField] private Transform _nextButtonTransform;
    [SerializeField] private Cell _cellPrefabs;

    private int levelNum;
    private int moveNum;
    private int bestNum;

    private bool hasGameStarted;
    private bool hasGameFinished;
    private bool canMove;
    private bool canStartClicking;

    private Cell[,] cells;
    private Color[,] correctColors;
    private Cell selectedCell;
    private Cell movedCell;
    private Vector2 startPos;

    private Tween playStartTween;
    private Tween playNextTween;

    private void Awake()
    {
        Instance = this;
        hasGameFinished = false;
        canMove = false;
        canStartClicking = false;
        hasGameStarted = false;
    }

    private void Start()
    {
        Rows = _currentLevelData.Row;
        Cols = _currentLevelData.Col;

        levelNum = PlayerPrefs.GetInt("Level", 1);
        moveNum = 0;
        bestNum = PlayerPrefs.GetInt("Best" + levelNum.ToString(), 0);
        _levelText.text = levelNum.ToString();
        _movesText.text = moveNum.ToString();
        _bestText.text = bestNum.ToString();

        DOTween.defaultAutoPlay = AutoPlay.None;

        playStartTween = _playButtonTransform
                        .DOScale(_playButtonTransform.localScale * 1.1f, 1f)
                        .SetEase(Ease.Linear)
                        .SetLoops(-1, LoopType.Yoyo);

        playStartTween.Play();

        SpawnCells();

    }

    private void SpawnCells()
    {
        cells = new Cell[_currentLevelData.Row, _currentLevelData.Col];
        correctColors = new Color[_currentLevelData.Row, _currentLevelData.Col];

        Camera.main.backgroundColor = _currentLevelData.BackGroundColor;
        
        for(int x = 0; x < Rows; x++)
        {
            for(int y = 0; y < Cols; y++)
            {
                float xLerp = (float)y / (Cols - 1);
                float yLerp = (float)x / (Rows - 1);

                Color leftColor = Color.Lerp(_currentLevelData.BottomLeftColor, _currentLevelData.TopLeftColor, yLerp);
                Color rightColor = Color.Lerp(_currentLevelData.BottomRightColor, _currentLevelData.TopRightColor, yLerp);
                Color currentColor = Color.Lerp(leftColor, rightColor, xLerp);

                currentColor.a = 1f;
                correctColors[x, y] = currentColor;
                cells[x, y] = Instantiate(_cellPrefabs, _gridParent);
                cells[x, y].Init(currentColor, y, x);
            }
        }
    }


}

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// NEXT는 큐를 소비하지 않고 전체 지급 수량과 남은 투입 순서를 보여준다.
public class BallQueueUI : MonoBehaviour
{
    public static BallQueueUI Inst { get; private set; }
    [SerializeField] private Button nextButton;
    [SerializeField] private Image nextIcon;
    [SerializeField] private TextMeshProUGUI remainingText;
    [SerializeField] private TextMeshProUGUI totalText;
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private RectTransform orderRoot;
    [SerializeField] private GameObject iconTemplate;
    [SerializeField] private bool showOrderByDefault;
    private readonly List<GameObject> entries = new List<GameObject>();
    private Image nextLockBadge;
    private bool expanded;

    internal RectTransform NextButtonRect => (RectTransform)nextButton.transform;
    internal bool IsOrderVisible => expanded;

    private void Awake()
    {
        Inst = this;
        nextButton.onClick.AddListener(ToggleInventory);
        expanded = showOrderByDefault;
        inventoryPanel.SetActive(expanded);
        iconTemplate.SetActive(false);
    }

    private void OnEnable()
    {
        SpawnManager.OnNextBallChanged += Refresh;
        StageManager.OnStageStarted += HandleStageStarted;
    }

    private void Start()
    {
        Refresh(-1);
    }

    private void OnDisable()
    {
        SpawnManager.OnNextBallChanged -= Refresh;
        StageManager.OnStageStarted -= HandleStageStarted;
    }

    private void OnDestroy()
    {
        if (Inst == this) Inst = null;
    }

    private void HandleStageStarted(int stage)
    {
        if (!showOrderByDefault) CollapseInventory();
        Refresh(-1);
    }

    public void ToggleInventory()
    {
        if (SpawnManager.Inst == null) return;
        SpawnManager.Inst.CancelAim();
        expanded = !expanded;
        inventoryPanel.SetActive(expanded);
        Refresh(-1);
        TutorialManager.Inst?.OnNextPressed();
    }

    internal void CollapseInventory()
    {
        if (showOrderByDefault || !expanded) return;
        expanded = false;
        inventoryPanel.SetActive(false);
    }

    private void Refresh(int unused)
    {
        if (SpawnManager.Inst == null || GameManager.Inst == null) return;
        List<int> levels = SpawnManager.Inst.GetRemainingLevels();
        List<bool> locks = SpawnManager.Inst.GetRemainingLocks();
        int total = StageManager.Inst?.TotalProvidedBalls ?? TutorialManager.Inst?.TotalProvidedBalls ?? levels.Count;
        remainingText.text = $"LEFT <b><size=48>{levels.Count}</size></b>";
        totalText.text = $"TOTAL {total}";
        nextIcon.sprite = GetSprite(SpawnManager.Inst.getNextBall());
        nextIcon.enabled = nextIcon.sprite != null;
        SetLockBadge(nextIcon, ref nextLockBadge, GetLockSprite(0, levels, locks));
        if (!showOrderByDefault && TutorialManager.Inst != null && levels.Count == 0 && expanded)
        {
            expanded = false;
            inventoryPanel.SetActive(false);
        }
        foreach (GameObject entry in entries)
        {
            entry.SetActive(false);
            Destroy(entry);
        }
        entries.Clear();
        if (!expanded) return;

        for (int i = 0; i < levels.Count; i++)
            AddIcon(levels[i], $"{i + 1}", i < locks.Count && locks[i]);
    }

    private Sprite GetSprite(int level)
    {
        if (level < 0 || level >= GameManager.Inst.ballList.Count) return null;
        return GameManager.Inst.ballList[level].GetComponent<SpriteRenderer>().sprite;
    }

    private Sprite GetLockSprite(int index, List<int> levels, List<bool> locks)
    {
        if (index >= levels.Count || index >= locks.Count || !locks[index]) return null;
        int level = levels[index];
        if (level < 0 || level >= GameManager.Inst.ballList.Count) return null;
        return GameManager.Inst.ballList[level].GetComponent<BallMergeLock>()?.IconSprite;
    }

    private static void SetLockBadge(Image icon, ref Image badge, Sprite sprite)
    {
        if (badge == null && sprite != null)
        {
            badge = new GameObject("Merge Lock Badge", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            RectTransform rect = badge.rectTransform;
            rect.SetParent(icon.rectTransform, false);
            rect.anchorMin = new Vector2(0.52f, 0f);
            rect.anchorMax = new Vector2(1.04f, 0.52f);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            badge.preserveAspect = true;
            badge.raycastTarget = false;
        }

        if (badge == null) return;
        badge.sprite = sprite;
        badge.enabled = sprite != null;
    }

    private void AddIcon(int level, string caption, bool locked)
    {
        GameObject entry = Instantiate(iconTemplate, orderRoot);
        entry.SetActive(true);
        Image icon = entry.GetComponentInChildren<Image>();
        icon.sprite = GetSprite(level);
        icon.transform.Find("MergeLockIcon").gameObject.SetActive(locked);
        entry.GetComponentInChildren<TextMeshProUGUI>().text = caption;
        entries.Add(entry);
    }
}

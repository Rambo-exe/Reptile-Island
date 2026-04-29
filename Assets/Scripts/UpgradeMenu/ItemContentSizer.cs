using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class ItemContentSizer : MonoBehaviour
{
    [Header("Refs")]
    public RectTransform content;          // GridLayoutGroup'un olduðu Content
    public GridLayoutGroup grid;           // Content üzerindeki GridLayoutGroup

    [Header("Settings")]
    public int itemCount = 0;              // PlayerStats.Instance.ownedItems.Count buraya atanacak
    public int baseVisibleCount = 15;      // Ýlk 15 item sabit
    public int stepItems = 5;              // 5 itemde bir satýr artýr
    public int columns = 5;                // Grid: sabit kolon sayýsý (GridLayoutGroup.constraint = FixedColumnCount)

    [Header("Extra")]
    public float minHeightOverride = -1f;  // Ýstersen minimum sabit yükseklik ver (opsiyonel), -1 devre dýþý

    void Reset()
    {
        content = transform as RectTransform;
        grid = GetComponent<GridLayoutGroup>();
    }

    void OnEnable() { Recalc(); }
#if UNITY_EDITOR
    void Update() { if (!Application.isPlaying) Recalc(); }
#endif

    public void SetItemCount(int count)
    {
        itemCount = Mathf.Max(0, count);
        Recalc();
    }

    public void Recalc()
    {
        if (content == null || grid == null || columns <= 0) return;

        // Grid parametreleri
        float cellH = grid.cellSize.y;
        float spacingY = grid.spacing.y;
        float padTop = grid.padding.top;
        float padBottom = grid.padding.bottom;

        // 1) Ýlk 15 item için gereken satýr
        int firstBlock = Mathf.Min(itemCount, baseVisibleCount);
        int baseRows = Mathf.CeilToInt((float)firstBlock / columns);

        // 2) Kalan itemler için her stepItems baþýna 1 satýr
        int remaining = Mathf.Max(0, itemCount - baseVisibleCount);
        int extraRows = Mathf.CeilToInt((float)remaining / Mathf.Max(1, stepItems));

        int totalRows = Mathf.Max(1, baseRows + extraRows);

        // Yükseklik hesapla
        float rowsHeight = totalRows * cellH + (totalRows - 1) * spacingY;
        float totalH = padTop + rowsHeight + padBottom;

        // Minimum sabit yükseklik istiyorsan uygula
        if (minHeightOverride >= 0f)
            totalH = Mathf.Max(totalH, minHeightOverride);

        // Uygula
        var sd = content.sizeDelta;
        content.sizeDelta = new Vector2(sd.x, totalH);

        // Layout'ý zorla yenile
        LayoutRebuilder.ForceRebuildLayoutImmediate(content);
        var p = content.parent as RectTransform;
        if (p) LayoutRebuilder.ForceRebuildLayoutImmediate(p);
    }
}

using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScrollText: MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private TMP_Text textDisplay;

    [Header("Settings")]
    [Tooltip("Oldest lines are dropped once this limit is reached. 0 = unlimited.")]
    [SerializeField] private int maxLines = 200;
    [Tooltip("Only auto-scroll if the player is already near the bottom.")]
    [SerializeField] private bool smartAutoScroll = true;
    [SerializeField, Range(0f, 0.2f)] private float bottomThreshold = 0.05f;

    private readonly Queue<string> lines = new Queue<string>();
    private readonly StringBuilder builder = new StringBuilder();
    private bool scrollToBottomNextFrame;

    private void Reset()
    {
        scrollRect = GetComponent<ScrollRect>();
        textDisplay = GetComponentInChildren<TMP_Text>();
    }

    private void Awake()
    {
        if (scrollRect == null) scrollRect = GetComponent<ScrollRect>();
        if (textDisplay == null) textDisplay = GetComponentInChildren<TMP_Text>();
        textDisplay.text = string.Empty;
    }

    /// <summary>Add a line to the panel.</summary>
    public void AppendLine(string line)
    {
        bool wasAtBottom = !smartAutoScroll || scrollRect.verticalNormalizedPosition <= bottomThreshold;

        lines.Enqueue(line);
        if (maxLines > 0)
        {
            while (lines.Count > maxLines)
                lines.Dequeue();
        }

        RebuildText();

        if (wasAtBottom)
            scrollToBottomNextFrame = true;
    }

    /// <summary>Replace all text (e.g. for a log, dialogue history or credits).</summary>
    public void SetText(string fullText)
    {
        lines.Clear();
        foreach (var l in fullText.Split('\n'))
            lines.Enqueue(l);

        RebuildText();
        scrollRect.verticalNormalizedPosition = 1f; // jump to top
    }

    public void Clear()
    {
        lines.Clear();
        textDisplay.text = string.Empty;
    }

    private void RebuildText()
    {
        builder.Clear();
        foreach (var l in lines)
            builder.AppendLine(l);

        textDisplay.text = builder.ToString();
    }

    private void LateUpdate()
    {
        // Wait a frame so the layout has resized before scrolling.
        if (!scrollToBottomNextFrame) return;
        scrollToBottomNextFrame = false;

        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f; // 0 = bottom, 1 = top
    }
}
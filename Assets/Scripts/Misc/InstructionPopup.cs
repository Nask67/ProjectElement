using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InstructionPopup : MonoBehaviour
{
    public static InstructionPopup Instance { get; private set; }

    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text label;
    [SerializeField] private float charsPerSecond = 40f; // 0 or less = instant

    [SerializeField] private AudioClip typeSound;

    private int lastVisible;


    private readonly Queue<InstructionMessage> queue = new Queue<InstructionMessage>();
    private float remaining;
    private bool isShowing;

    private float visibleChars;
    private int totalChars;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        panel.SetActive(false);
    }

    public void Show(InstructionMessage[] messages)
    {
        if (messages == null || messages.Length == 0) return;

        queue.Clear();
        foreach (var m in messages) queue.Enqueue(m);
        ShowNext();
    }

    private void ShowNext()
    {
        if (queue.Count == 0)
        {
            panel.SetActive(false);
            isShowing = false;
            return;
        }

        var m = queue.Dequeue();
        panel.SetActive(true);

        label.text = m.text;
        label.ForceMeshUpdate();                    // builds the full layout now
        totalChars = label.textInfo.characterCount;

        visibleChars = charsPerSecond > 0f ? 0f : totalChars;
        label.maxVisibleCharacters = (int)visibleChars;
        lastVisible = (int)visibleChars;


        remaining = m.duration;
        isShowing = true;
    }

    private void Update()
    {
        if (!isShowing) return;

        // Phase 1: reveal letters
        if (visibleChars < totalChars)
        {
            visibleChars += charsPerSecond * Time.deltaTime;
            int current = Mathf.Min((int)visibleChars, totalChars);
            label.maxVisibleCharacters = current;

            if (current > lastVisible)
            {
                PlayTypeSound(current - 1); // index of the newest visible character
                lastVisible = current;
            }
            return;
        }

        // Phase 2: hold the finished text, then go to the next message
        remaining -= Time.deltaTime;
        if (remaining <= 0f) ShowNext();
    }

    private void PlayTypeSound(int charIndex)
    {
        if (typeSound == null || SoundFxManager.instance == null) return;

        // No blip for spaces or line breaks
        char c = label.textInfo.characterInfo[charIndex].character;
        if (char.IsWhiteSpace(c)) return;

        SoundFxManager.instance.PlaySoundEffect(typeSound, transform, 0.2f, Random.Range(0.8f, 1.3f));
    }
}
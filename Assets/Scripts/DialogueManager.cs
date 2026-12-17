using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private float lettersPerSecond = 40f;

    public bool IsOpen { get; private set; }

    private string[] lines;
    private int currentLine;
    private bool isTyping;
    private Action onEnd;
    private int openedFrame;
    private InputAction interactAction;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        interactAction = InputSystem.actions.FindAction("Interact");
        dialoguePanel.SetActive(false);
    }

    public void StartDialogue(string speaker, string[] newLines, Action onDialogueEnd)
    {
        lines = newLines;
        onEnd = onDialogueEnd;
        currentLine = 0;
        nameText.text = speaker;
        dialoguePanel.SetActive(true);
        IsOpen = true;
        openedFrame = Time.frameCount;
        StartCoroutine(TypeLine());
    }

    void Update()
    {
        if (!IsOpen) return;
        if (Time.frameCount == openedFrame) return;   // ignore le E qui vient d'ouvrir le dialogue
        if (!interactAction.WasPressedThisFrame()) return;

        if (isTyping)
        {
            // 1er appui : afficher toute la réplique d'un coup
            StopAllCoroutines();
            dialogueText.maxVisibleCharacters = lines[currentLine].Length;
            isTyping = false;
        }
        else
        {
            currentLine++;
            if (currentLine < lines.Length)
            {
                StartCoroutine(TypeLine());
            }
            else
            {
                EndDialogue();
            }
        }
    }

    IEnumerator TypeLine()
    {
        isTyping = true;
        dialogueText.text = lines[currentLine];
        dialogueText.maxVisibleCharacters = 0;

        for (int i = 1; i <= lines[currentLine].Length; i++)
        {
            dialogueText.maxVisibleCharacters = i;
            yield return new WaitForSeconds(1f / lettersPerSecond);
        }
        isTyping = false;
    }

    void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        IsOpen = false;
        onEnd?.Invoke();   // prévient le PNJ que c'est fini
    }
}
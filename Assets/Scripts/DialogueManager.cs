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
    [SerializeField] private GameObject nameTab;

    public bool IsOpen { get; private set; }
    public int ClosedFrame { get; private set; } = -1;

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
        nameTab.SetActive(speaker != "");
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
            dialogueText.maxVisibleCharacters = dialogueText.textInfo.characterCount;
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
        dialogueText.ForceMeshUpdate();                          // TMP analyse le texte
        int totalLetters = dialogueText.textInfo.characterCount; // vraies lettres visibles
        dialogueText.maxVisibleCharacters = 0;

        for (int i = 1; i <= totalLetters; i++)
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
        ClosedFrame = Time.frameCount;   // on retient l'image où le dialogue s'est fermé
        onEnd?.Invoke();                 // prévient le PNJ que c'est fini
    }
}
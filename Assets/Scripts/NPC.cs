using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class NPC : MonoBehaviour
{
    [SerializeField] private string npcName = "Joueur 1";
    [SerializeField] [TextArea] private string[] lines;
    [SerializeField] private GameObject talkPrompt;
    [SerializeField] private bool hasChallenge = false;
    [SerializeField] [TextArea] private string[] winLines;
    [SerializeField] [TextArea] private string[] loseLines;

    private bool playerInRange = false;
    private bool recruited = false;
    private InputAction interactAction;

    void Start()
    {
        interactAction = InputSystem.actions.FindAction("Interact");
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !recruited)
        {
            playerInRange = true;
            talkPrompt.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            talkPrompt.SetActive(false);
        }
    }

    void Update()
    {
        if (playerInRange && !recruited && !DialogueManager.Instance.IsOpen
            && Time.frameCount != DialogueManager.Instance.ClosedFrame
            && interactAction.WasPressedThisFrame())
        {
            talkPrompt.SetActive(false);
            if (hasChallenge)
            {
                DialogueManager.Instance.StartDialogue(npcName, lines, StartChallenge);
            }
            else
            {
                DialogueManager.Instance.StartDialogue(npcName, lines, Recruit);
            }
        }
    }

    void Recruit()
    {
        recruited = true;
        TeamManager.Instance.AddMember(npcName);
        DialogueManager.Instance.StartDialogue(
            "",
            new string[] { $"<color=#E8B730>{npcName}</color> has joined the team!" },
            null
        );
    }

    void StartChallenge()
    {
        playerInRange = false;
        talkPrompt.SetActive(false);
        AxelChallenge.Instance.StartChallenge(OnChallengeWon, OnChallengeLost);
    }

    void OnChallengeWon()
    {
        DialogueManager.Instance.StartDialogue(npcName, winLines, Recruit);
    }

    void OnChallengeLost()
    {
        DialogueManager.Instance.StartDialogue(npcName, loseLines, null);
    }
}
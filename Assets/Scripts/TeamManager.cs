using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;

public class TeamManager : MonoBehaviour
{
    public static TeamManager Instance;

    [SerializeField] private TMP_Text counterText;
    [SerializeField] private int teamSize = 4;
    [SerializeField] private GameObject teamMenu;      // le panneau du menu équipe
    [SerializeField] private TMP_Text[] cardNames;     // les 4 NameText des cartes
    [SerializeField] private TMP_Text playersCount;
    [SerializeField] private GameObject axel;
    [SerializeField] private float dropHeight = 10f;
    [SerializeField] private float dropDuration = 1f;

    public bool IsMenuOpen { get; private set; }

    private List<string> members = new List<string>();

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        teamMenu.SetActive(false);
        UpdateCounter();
    }

    void Update()
    {
        if (Keyboard.current.tabKey.wasPressedThisFrame && !DialogueManager.Instance.IsOpen)
        {
            IsMenuOpen = !IsMenuOpen;          // bascule ouvert <-> fermé
            teamMenu.SetActive(IsMenuOpen);
            if (IsMenuOpen)
            {
                RefreshList();
            }
        }
    }

    public void AddMember(string memberName)
    {
        members.Add(memberName);
        UpdateCounter();
        if (members.Count == teamSize - 1)
        {
            StartCoroutine(AxelEntrance());
        }
    }

    void UpdateCounter()
    {
        counterText.text = $"Team : {members.Count} / {teamSize}";
    }

    void RefreshList()
    {
        for (int i = 0; i < cardNames.Length; i++)
        {
            if (i < members.Count)
            {
                cardNames[i].text = members[i];   // une recrue -> son nom
            }
            else
            {
                cardNames[i].text = "";           // pas encore de recrue -> carte vide
            }
        }
        playersCount.text = members.Count.ToString();
    }

    IEnumerator AxelEntrance()
    {
        // attendre que le message « has joined the team! » soit fermé
        yield return new WaitUntil(() => !DialogueManager.Instance.IsOpen);

        Vector3 groundPos = axel.transform.position;
        Vector3 startPos = groundPos + Vector3.up * dropHeight;

        axel.transform.position = startPos;
        axel.SetActive(true);

        // chute du ciel
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / dropDuration;
            axel.transform.position = Vector3.Lerp(startPos, groundPos, t);
            yield return null;   // attendre l'image suivante
        }
        axel.transform.position = groundPos;

        DialogueManager.Instance.StartDialogue("",
            new string[] { "Someone has just appeared on the pitch..." }, null);
    }
}
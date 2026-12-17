using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class TeamManager : MonoBehaviour
{
    public static TeamManager Instance;

    [SerializeField] private TMP_Text counterText;
    [SerializeField] private int teamSize = 4;
    [SerializeField] private GameObject teamMenu;      // le panneau du menu équipe
    [SerializeField] private TMP_Text[] cardNames;     // les 4 NameText des cartes
    [SerializeField] private TMP_Text playersCount;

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
}
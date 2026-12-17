using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TeamManager : MonoBehaviour
{
    public static TeamManager Instance;

    [SerializeField] private TMP_Text counterText;
    [SerializeField] private int teamSize = 5;

    private List<string> members = new List<string>();

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateCounter();
    }

    public void AddMember(string memberName)
    {
        members.Add(memberName);
        UpdateCounter();
    }

    void UpdateCounter()
    {
        counterText.text = $"Équipe : {members.Count} / {teamSize}";
    }
}
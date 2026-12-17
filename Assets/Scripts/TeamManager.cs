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
    [SerializeField] private GameObject pitchCam;
    [SerializeField] private ParticleSystem landingFX;
    [SerializeField] private float cameraBlendTime = 2f;

    public bool IsMenuOpen { get; private set; }
    public bool IsCutscenePlaying { get; private set; }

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
        if (Keyboard.current.tabKey.wasPressedThisFrame && !DialogueManager.Instance.IsOpen && !IsCutscenePlaying)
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
        IsCutscenePlaying = true;

        // 1. la caméra part vers le terrain
        pitchCam.SetActive(true);
        yield return new WaitForSeconds(cameraBlendTime);

        // 2. Axel tombe du ciel
        Vector3 groundPos = axel.transform.position;
        Vector3 startPos = groundPos + Vector3.up * dropHeight;
        axel.transform.position = startPos;
        axel.SetActive(true);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / dropDuration;
            axel.transform.position = Vector3.Lerp(startPos, groundPos, t);
            yield return null;
        }
        axel.transform.position = groundPos;

        // 3. explosion à l'atterrissage
        landingFX.Play();
        yield return new WaitForSeconds(0.5f);

        // 4. message, et on attend qu'il soit fermé
        DialogueManager.Instance.StartDialogue("",
            new string[] { "Someone has just appeared on the pitch..." }, null);
        yield return new WaitUntil(() => !DialogueManager.Instance.IsOpen);

        // 5. retour à la caméra de Mark
        pitchCam.SetActive(false);
        yield return new WaitForSeconds(cameraBlendTime);
        IsCutscenePlaying = false;
    }
}
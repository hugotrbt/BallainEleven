using System;
using System.Collections;
using UnityEngine;
using TMPro;

public class AxelChallenge : MonoBehaviour
{
    public static AxelChallenge Instance;

    [Header("Scene references")]
    [SerializeField] private Rigidbody ball;
    [SerializeField] private Transform shotSpot;
    [SerializeField] private Transform keeperSpot;
    [SerializeField] private Transform targetGoal;
    [SerializeField] private Transform player;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private GameObject keeperCam;
    [SerializeField] private GameObject gloves;

    [Header("Rules and difficulty")]
    [SerializeField] private int pointsToWin = 3;
    [SerializeField] private float shotSpeed = 9f;
    [SerializeField] private float goalHalfWidth = 1.3f;
    [SerializeField] private float goalHeight = 1.7f;
    [SerializeField] private float timeBeforeShot = 1.5f;
    [SerializeField] private float shotDuration = 2.5f;
    [SerializeField] private float cameraBlendTime = 2f;

    public bool IsRunning { get; private set; }

    private int saves;
    private int goals;
    private bool goalScored;
    private bool saved;
    private Action onWin;
    private Action onLose;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        scoreText.gameObject.SetActive(false);
        ball.gameObject.SetActive(false);
        gloves.SetActive(false);
    }

    public void StartChallenge(Action win, Action lose)
    {
        onWin = win;
        onLose = lose;
        StartCoroutine(ChallengeRoutine());
    }

    public void OnGoal()
    {
        if (IsRunning && !saved) goalScored = true;
    }

    public void OnSave()
    {
        if (IsRunning && !goalScored) saved = true;
    }

    IEnumerator ChallengeRoutine()
    {
        IsRunning = true;
        saves = 0;
        goals = 0;

        // passage en vue gardien
        keeperCam.SetActive(true);
        player.gameObject.SetActive(false);
        yield return new WaitForSeconds(cameraBlendTime);
        gloves.SetActive(true);
        scoreText.gameObject.SetActive(true);
        UpdateScore();

        while (saves < pointsToWin && goals < pointsToWin)
        {
            // 1. poser la balle
            ball.gameObject.SetActive(true);
            ball.transform.position = shotSpot.position;
            ball.linearVelocity = Vector3.zero;
            ball.angularVelocity = Vector3.zero;
            yield return new WaitForSeconds(timeBeforeShot);

            // 2. tirer vers un point aléatoire de la cage
            goalScored = false;
            saved = false;
            Vector3 target = targetGoal.position
                + targetGoal.right * UnityEngine.Random.Range(-goalHalfWidth, goalHalfWidth)
                + Vector3.up * UnityEngine.Random.Range(0.3f, goalHeight);
            Vector3 direction = (target - ball.position).normalized;
            ball.linearVelocity = direction * shotSpeed;

            // 3. attendre : but, arrêt, ou fin du temps (= tir raté, compté comme arrêt)
            float timer = 0f;
            while (timer < shotDuration && !goalScored && !saved)
            {
                timer += Time.deltaTime;
                yield return null;
            }

            if (goalScored) goals++;
            else saves++;
            UpdateScore();

            ball.gameObject.SetActive(false);
            yield return new WaitForSeconds(0.5f);
        }

        // retour à la vue normale
        scoreText.gameObject.SetActive(false);
        gloves.SetActive(false);
        TeleportPlayer(keeperSpot);
        player.gameObject.SetActive(true);
        keeperCam.SetActive(false);
        yield return new WaitForSeconds(cameraBlendTime);

        IsRunning = false;

        if (saves >= pointsToWin) onWin?.Invoke();
        else onLose?.Invoke();
    }

    void UpdateScore()
    {
        scoreText.text = $"Saves {saves} - {goals} Goals";
    }

    void TeleportPlayer(Transform spot)
    {
        CharacterController controller = player.GetComponent<CharacterController>();
        controller.enabled = false;
        player.SetPositionAndRotation(spot.position, spot.rotation);
        controller.enabled = true;
    }
}
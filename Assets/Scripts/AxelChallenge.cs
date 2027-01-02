using System;
using System.Collections;
using UnityEngine;
using Unity.Cinemachine;
using TMPro;

public enum ShotType { Straight, Curve, Lob, Power, Special }

public class AxelChallenge : MonoBehaviour
{
    public static AxelChallenge Instance;

    [Header("Scene references")]
    [SerializeField] private Rigidbody ball;
    [SerializeField] private BallFlight ballFlight;
    [SerializeField] private Transform shotSpot;
    [SerializeField] private Transform keeperSpot;
    [SerializeField] private Transform targetGoal;
    [SerializeField] private Transform player;
    [SerializeField] private Transform axel;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private GameObject keeperCam;
    [SerializeField] private GameObject gloves;
    [SerializeField] private Renderer targetNetRenderer;   // l'affichage du filet de la cage

    [Header("Feedback")]
    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private ParticleSystem ballFireFX;
    [SerializeField] private CinemachineImpulseSource impulseSource;
    [SerializeField] private float slowMoScale = 0.3f;
    [SerializeField] private float slowMoDuration = 0.4f;

    [Header("Rules")]
    [SerializeField] private int pointsToWin = 3;
    [SerializeField] private float timeBeforeShot = 1f;
    [SerializeField] private float shotDuration = 2.5f;
    [SerializeField] private float cameraBlendTime = 2f;

    [Header("Axel's run-up")]
    [SerializeField] private float runDistance = 3f;
    [SerializeField] private float runTime = 0.8f;

    [Header("Shots")]
    [SerializeField] private float shotSpeed = 9f;
    [SerializeField] private float speedIncreasePerShot = 0.05f;
    [SerializeField] private float goalHalfWidth = 1.3f;
    [SerializeField] private float goalHeight = 1.7f;
    [SerializeField] private float powerMultiplier = 1.6f;
    [SerializeField] private float curveBend = 1.2f;
    [SerializeField] private float lobFlightTime = 1.3f;

    [Header("Special shot")]
    [SerializeField] private float specialMultiplier = 1.8f;
    [SerializeField] private float specialCurveBend = 0.6f;
    [SerializeField] private float specialChargeTime = 1f;

    public bool IsRunning { get; private set; }

    private int saves;
    private int goals;
    private bool goalScored;
    private bool saved;
    private Action onWin;
    private Action onLose;
    private float defaultFixedDeltaTime;
    private Coroutine feedbackRoutine;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        defaultFixedDeltaTime = Time.fixedDeltaTime;
        scoreText.gameObject.SetActive(false);
        feedbackText.gameObject.SetActive(false);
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

        Vector3 axelStartPos = axel.position;
        Quaternion axelStartRot = axel.rotation;

        // passage en vue gardien
        keeperCam.SetActive(true);
        targetNetRenderer.enabled = false;   // filet invisible, mais toujours détecteur de but
        player.gameObject.SetActive(false);
        yield return new WaitForSeconds(cameraBlendTime);
        gloves.SetActive(true);
        scoreText.gameObject.SetActive(true);
        UpdateScore();

        int shotNumber = 0;
        while (saves < pointsToWin && goals < pointsToWin)
        {
            shotNumber++;
            ShotType type = PickShotType(shotNumber);

            // 1. poser la balle (on la déplace pendant qu'elle est encore désactivée)
            ball.transform.position = shotSpot.position;
            ball.gameObject.SetActive(true);
            ball.position = shotSpot.position;
            ball.linearVelocity = Vector3.zero;
            ball.angularVelocity = Vector3.zero;
            ballFlight.Acceleration = Vector3.zero;
            if (ball.TryGetComponent(out TrailRenderer trail))
            {
                trail.Clear();
            }
            ballFireFX.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            // 2. Axel recule, puis prend son élan
            Vector3 away = shotSpot.position - targetGoal.position;
            away.y = 0f;
            away.Normalize();
            Vector3 runStart = shotSpot.position + away * runDistance;
            Vector3 runEnd = shotSpot.position + away * 0.8f;
            runStart.y = axelStartPos.y;
            runEnd.y = axelStartPos.y;

            axel.position = runStart;
            axel.rotation = Quaternion.LookRotation(-away);
            yield return new WaitForSeconds(timeBeforeShot);

            // tir spécial : annonce + la balle prend feu
            if (type == ShotType.Special)
            {
                ShowFeedback("SPECIAL SHOT!", new Color(1f, 0.55f, 0.1f));
                ballFireFX.Play();
                yield return new WaitForSeconds(specialChargeTime);
            }

            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / runTime;
                axel.position = Vector3.Lerp(runStart, runEnd, t);
                yield return null;
            }

            // 3. le tir
            goalScored = false;
            saved = false;
            Shoot(type, shotNumber);

            // 4. attendre : but, arrêt, ou fin du temps
            float timer = 0f;
            while (timer < shotDuration && !goalScored && !saved)
            {
                timer += Time.deltaTime;
                yield return null;
            }

            // 5. résultat + retour visuel
            if (goalScored)
            {
                goals++;
                ShowFeedback("GOAL!", new Color(0.9f, 0.2f, 0.2f));
                if (impulseSource != null) impulseSource.GenerateImpulse();
            }
            else if (saved)
            {
                saves++;
                ShowFeedback("SAVE!", new Color(0.3f, 0.9f, 0.4f));
                StartCoroutine(SlowMotion());
            }
            else
            {
                saves++;
                ShowFeedback("MISSED!", Color.white);
            }
            UpdateScore();

            yield return new WaitForSeconds(0.7f);
            ballFireFX.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ball.gameObject.SetActive(false);
        }

        // on laisse le dernier message s'afficher
        yield return new WaitForSecondsRealtime(1f);

        // retour à la vue normale
        Time.timeScale = 1f;
        Time.fixedDeltaTime = defaultFixedDeltaTime;
        scoreText.gameObject.SetActive(false);
        feedbackText.gameObject.SetActive(false);
        gloves.SetActive(false);
        axel.SetPositionAndRotation(axelStartPos, axelStartRot);
        TeleportPlayer(keeperSpot);
        player.gameObject.SetActive(true);
        targetNetRenderer.enabled = true;
        keeperCam.SetActive(false);
        yield return new WaitForSeconds(cameraBlendTime);

        IsRunning = false;

        if (saves >= pointsToWin) onWin?.Invoke();
        else onLose?.Invoke();
    }

    ShotType PickShotType(int shotNumber)
    {
        if (saves == pointsToWin - 1) return ShotType.Special;   // balle de match pour Mark
        if (shotNumber == 1) return ShotType.Straight;
        if (shotNumber == 2) return ShotType.Curve;
        return (ShotType)UnityEngine.Random.Range(0, 4);          // Straight, Curve, Lob ou Power
    }

    void Shoot(ShotType type, int shotNumber)
    {
        float speed = shotSpeed * (1f + speedIncreasePerShot * (shotNumber - 1));
        float x = UnityEngine.Random.Range(-goalHalfWidth, goalHalfWidth);
        float y = UnityEngine.Random.Range(0.3f, goalHeight);
        float sideSign = UnityEngine.Random.value < 0.5f ? -1f : 1f;

        if (type == ShotType.Power)
        {
            speed *= powerMultiplier;
            x = sideSign * UnityEngine.Random.Range(0.8f, goalHalfWidth);
            y = UnityEngine.Random.Range(0.3f, 0.8f);
        }
        else if (type == ShotType.Lob)
        {
            y = UnityEngine.Random.Range(1.3f, goalHeight);
        }
        else if (type == ShotType.Special)
        {
            speed *= specialMultiplier;
            x = sideSign * UnityEngine.Random.Range(0.8f, goalHalfWidth);   // dans un coin
            y = UnityEngine.Random.Range(0.4f, 1.6f);
        }

        Vector3 start = ball.position;
        Vector3 target = targetGoal.position + targetGoal.right * x + Vector3.up * y;

        float flightTime;
        Vector3 acceleration = Vector3.zero;

        if (type == ShotType.Lob)
        {
            flightTime = lobFlightTime;
            acceleration = Physics.gravity;
        }
        else
        {
            flightTime = Vector3.Distance(start, target) / speed;
            float bend = 0f;
            if (type == ShotType.Curve) bend = curveBend;
            if (type == ShotType.Special) bend = specialCurveBend;
            if (bend > 0f)
            {
                float curveSide = UnityEngine.Random.value < 0.5f ? -1f : 1f;
                acceleration = targetGoal.right * curveSide * (8f * bend / (flightTime * flightTime));
            }
        }

        ballFlight.Acceleration = acceleration;
        ball.linearVelocity = (target - start) / flightTime - 0.5f * acceleration * flightTime;
    }

    void ShowFeedback(string message, Color color)
    {
        if (feedbackRoutine != null) StopCoroutine(feedbackRoutine);
        feedbackRoutine = StartCoroutine(FeedbackRoutine(message, color));
    }

    IEnumerator FeedbackRoutine(string message, Color color)
    {
        feedbackText.text = message;
        feedbackText.color = color;
        feedbackText.gameObject.SetActive(true);

        // petit effet « pop » : le texte grossit vite, puis revient à sa taille
        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / 0.2f;
            feedbackText.transform.localScale = Vector3.one * Mathf.Lerp(0.3f, 1.2f, t);
            yield return null;
        }
        feedbackText.transform.localScale = Vector3.one;

        yield return new WaitForSecondsRealtime(0.8f);
        feedbackText.gameObject.SetActive(false);
    }

    IEnumerator SlowMotion()
    {
        Time.timeScale = slowMoScale;
        Time.fixedDeltaTime = defaultFixedDeltaTime * slowMoScale;   // physique fluide au ralenti
        yield return new WaitForSecondsRealtime(slowMoDuration);
        Time.timeScale = 1f;
        Time.fixedDeltaTime = defaultFixedDeltaTime;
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
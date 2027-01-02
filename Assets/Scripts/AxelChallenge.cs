using System;
using System.Collections;
using UnityEngine;
using TMPro;

public enum ShotType { Straight, Curve, Lob, Power }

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
    [SerializeField] private float speedIncreasePerShot = 0.05f;   // +5 % à chaque tir
    [SerializeField] private float goalHalfWidth = 1.3f;
    [SerializeField] private float goalHeight = 1.7f;
    [SerializeField] private float powerMultiplier = 1.6f;
    [SerializeField] private float curveBend = 1.2f;               // écart max de la courbe, en mètres
    [SerializeField] private float lobFlightTime = 1.3f;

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

        Vector3 axelStartPos = axel.position;
        Quaternion axelStartRot = axel.rotation;

        // passage en vue gardien
        keeperCam.SetActive(true);
        player.gameObject.SetActive(false);
        yield return new WaitForSeconds(cameraBlendTime);
        gloves.SetActive(true);
        scoreText.gameObject.SetActive(true);
        UpdateScore();

        int shotNumber = 0;
        while (saves < pointsToWin && goals < pointsToWin)
        {
            shotNumber++;

            // 1. poser la balle
            ball.gameObject.SetActive(true);
            ballFlight.Acceleration = Vector3.zero;
            ball.transform.position = shotSpot.position;
            ball.linearVelocity = Vector3.zero;
            ball.angularVelocity = Vector3.zero;

            // 2. Axel recule, puis prend son élan
            Vector3 away = shotSpot.position - targetGoal.position;   // direction « dos à la cage »
            away.y = 0f;
            away.Normalize();
            Vector3 runStart = shotSpot.position + away * runDistance;
            Vector3 runEnd = shotSpot.position + away * 0.8f;
            runStart.y = axelStartPos.y;
            runEnd.y = axelStartPos.y;

            axel.position = runStart;
            axel.rotation = Quaternion.LookRotation(-away);             // il regarde la cage
            yield return new WaitForSeconds(timeBeforeShot);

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
            Shoot(PickShotType(shotNumber), shotNumber);

            // 4. attendre : but, arrêt, ou fin du temps (= tir raté, compté comme arrêt)
            float timer = 0f;
            while (timer < shotDuration && !goalScored && !saved)
            {
                timer += Time.deltaTime;
                yield return null;
            }

            if (goalScored) goals++;
            else saves++;
            UpdateScore();

            yield return new WaitForSeconds(0.7f);   // on laisse voir la balle retomber
            ball.gameObject.SetActive(false);
        }

        // retour à la vue normale
        scoreText.gameObject.SetActive(false);
        gloves.SetActive(false);
        axel.SetPositionAndRotation(axelStartPos, axelStartRot);
        TeleportPlayer(keeperSpot);
        player.gameObject.SetActive(true);
        keeperCam.SetActive(false);
        yield return new WaitForSeconds(cameraBlendTime);

        IsRunning = false;

        if (saves >= pointsToWin) onWin?.Invoke();
        else onLose?.Invoke();
    }

    ShotType PickShotType(int shotNumber)
    {
        if (shotNumber == 1) return ShotType.Straight;
        if (shotNumber == 2) return ShotType.Curve;
        return (ShotType)UnityEngine.Random.Range(0, 4);   // au hasard parmi les 4
    }

    void Shoot(ShotType type, int shotNumber)
    {
        float speed = shotSpeed * (1f + speedIncreasePerShot * (shotNumber - 1));
        float x = UnityEngine.Random.Range(-goalHalfWidth, goalHalfWidth);
        float y = UnityEngine.Random.Range(0.3f, goalHeight);

        if (type == ShotType.Power)
        {
            speed *= powerMultiplier;
            float side = UnityEngine.Random.value < 0.5f ? -1f : 1f;
            x = side * UnityEngine.Random.Range(0.8f, goalHalfWidth);   // dans un coin
            y = UnityEngine.Random.Range(0.3f, 0.8f);                   // à ras de terre
        }
        else if (type == ShotType.Lob)
        {
            y = UnityEngine.Random.Range(1.3f, goalHeight);             // sous la barre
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
            if (type == ShotType.Curve)
            {
                float side = UnityEngine.Random.value < 0.5f ? -1f : 1f;
                acceleration = targetGoal.right * side * (8f * curveBend / (flightTime * flightTime));
            }
        }

        // v0 = (cible - départ) / T - ½ a T  →  la balle arrive pile sur la cible
        ballFlight.Acceleration = acceleration;
        ball.linearVelocity = (target - start) / flightTime - 0.5f * acceleration * flightTime;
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
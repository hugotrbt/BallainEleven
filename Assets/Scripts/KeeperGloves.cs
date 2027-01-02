using UnityEngine;
using UnityEngine.InputSystem;

public class KeeperGloves : MonoBehaviour
{
    [SerializeField] private Transform goal;
    [SerializeField] private float halfWidth = 1.4f;
    [SerializeField] private float minHeight = 0.2f;
    [SerializeField] private float maxHeight = 1.9f;
    [SerializeField] private float distanceInFront = 0.4f;
    [SerializeField] private float followSpeed = 12f;   // plus petit = gants plus « lourds »

    private Rigidbody body;
    private Vector3 targetPos;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    void OnEnable()
    {
        Cursor.visible = false;                         // on cache la flèche de la souris
        Cursor.lockState = CursorLockMode.Confined;     // elle reste dans la fenêtre
        transform.position = goal.TransformPoint(new Vector3(0f, 1f, distanceInFront));
        targetPos = transform.position;
    }

    void OnDisable()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    void Update()
    {
        Vector2 mouse = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mouse);
        Plane plane = new Plane(goal.forward, goal.TransformPoint(new Vector3(0f, 0f, distanceInFront)));

        if (plane.Raycast(ray, out float distance))
        {
            Vector3 local = goal.InverseTransformPoint(ray.GetPoint(distance));
            local.x = Mathf.Clamp(local.x, -halfWidth, halfWidth);   // pas plus loin que les poteaux
            local.y = Mathf.Clamp(local.y, minHeight, maxHeight);    // ni plus haut que la barre
            local.z = distanceInFront;
            targetPos = goal.TransformPoint(local);
        }
    }

    void FixedUpdate()
    {
        Vector3 next = Vector3.Lerp(body.position, targetPos, followSpeed * Time.fixedDeltaTime);
        body.MovePosition(next);
    }
}
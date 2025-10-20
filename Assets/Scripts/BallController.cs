using UnityEngine;
using UnityEngine.InputSystem;

public class BallController : MonoBehaviour
{
    [Header("Shot Settings")]
    [SerializeField] private float maxShotPower = 20f;
    [SerializeField] private float maxDragDistance = 3f;
    [SerializeField] private float stopVelocityThreshold = 0.1f;

    [SerializeField] private LayerMask ballLayer;

    [SerializeField] private LineRenderer trajectoryLine;
    [SerializeField] private int trajectoryPointCount = 30;
    [SerializeField] private float trajectoryTimeStep = 0.05f;

    private Rigidbody rb;
    private Camera mainCamera;
    private Vector3 startPosition;
    private Vector3 dragStartPos;
    private bool isDragging;
    private bool isMoving;

    private TouchAction inputActions;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        mainCamera = Camera.main;
        startPosition = transform.position;

        inputActions = new TouchAction();
        inputActions.Touch.Enable();

        if (trajectoryLine == null)
        {
            GameObject lineObj = new GameObject("TrajectoryLine");
            lineObj.transform.SetParent(transform);
            trajectoryLine = lineObj.AddComponent<LineRenderer>();
            ConfigureTrajectoryLine();
        }
    }

    private void OnEnable()
    {
        inputActions.Touch.TouchPress.performed += ctx => StartTouch(ctx);
        inputActions.Touch.TouchPress.canceled += ctx => EndTouch(ctx);
    }

    private void OnDisable()
    {
        inputActions.Touch.TouchPress.performed -= ctx => StartTouch(ctx);
        inputActions.Touch.TouchPress.canceled -= ctx => EndTouch(ctx);
        inputActions.Touch.Disable();
    }

    private void Start()
    {
        trajectoryLine.enabled = false;
    }

    private void Update()
    {
        if (isDragging)
        {
            Vector2 touchPos = inputActions.Touch.TouchPosition.ReadValue<Vector2>();
            UpdateDrag(touchPos);
        }

        if (transform.position.y < -0.5f)
        {
            ResetBall();
        }

        CheckIfBallStopped();
    }

    private void StartTouch(InputAction.CallbackContext context)
    {
        if (isMoving) return;

        Vector2 touchPos = inputActions.Touch.TouchPosition.ReadValue<Vector2>();
        Ray ray = mainCamera.ScreenPointToRay(touchPos);

        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, ballLayer) && hit.collider.gameObject == gameObject)
        {
            isDragging = true;
            dragStartPos = hit.point;
            trajectoryLine.enabled = true;
        }
    }

    private void EndTouch(InputAction.CallbackContext context)
    {
        if (isDragging)
        {
            Vector2 touchPos = inputActions.Touch.TouchPosition.ReadValue<Vector2>();
            ReleaseBall(touchPos);
        }
    }

    private void UpdateDrag(Vector2 screenPos)
    {
        Plane groundPlane = new Plane(Vector3.up, transform.position);
        Ray ray = mainCamera.ScreenPointToRay(screenPos);

        if (groundPlane.Raycast(ray, out float distance))
        {
            Vector3 currentPos = ray.GetPoint(distance);
            Vector3 direction = dragStartPos - currentPos;
            direction.y = 0;

            if (direction.magnitude > maxDragDistance)
            {
                direction = direction.normalized * maxDragDistance;
            }

            DrawTrajectory(direction);
        }
    }

    private void ReleaseBall(Vector2 screenPos)
    {
        Plane groundPlane = new Plane(Vector3.up, transform.position);
        Ray ray = mainCamera.ScreenPointToRay(screenPos);

        if (groundPlane.Raycast(ray, out float distance))
        {
            Vector3 currentPos = ray.GetPoint(distance);
            Vector3 direction = dragStartPos - currentPos;
            direction.y = 0;

            if (direction.magnitude > maxDragDistance)
            {
                direction = direction.normalized * maxDragDistance;
            }

            float power = direction.magnitude / maxDragDistance;
            Vector3 force = direction.normalized * (power * maxShotPower) + Vector3.up * (power * maxShotPower * 0.5f);

            rb.AddForce(force, ForceMode.Impulse);
            isMoving = true;
            isDragging = false;
            trajectoryLine.enabled = false;
        }
    }

    private void DrawTrajectory(Vector3 dragVector)
    {
        float power = dragVector.magnitude / maxDragDistance;
        Vector3 velocity = dragVector.normalized * (power * maxShotPower) + Vector3.up * (power * maxShotPower * 0.5f);

        trajectoryLine.positionCount = trajectoryPointCount;
        Vector3 startPos = transform.position;
        int validPoints = 0;

        for (int i = 0; i < trajectoryPointCount; i++)
        {
            float t = i * trajectoryTimeStep;
            Vector3 point = startPos + velocity * t + 0.5f * Physics.gravity * t * t;

            if (point.y <= 0.1f)
            {
                point.y = 0.1f;
                trajectoryLine.SetPosition(validPoints, point);
                validPoints++;
                break;
            }

            trajectoryLine.SetPosition(validPoints, point);
            validPoints++;
        }

        trajectoryLine.positionCount = validPoints;
    }

    private void CheckIfBallStopped()
    {
        if (isMoving && rb.velocity.magnitude < stopVelocityThreshold)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            isMoving = false;
        }
    }

    public void ResetBall()
    {
        transform.position = startPosition;
        isMoving = false;
        isDragging = false;
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        trajectoryLine.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hole"))
        {
            Holes hole = other.GetComponent<Holes>();
            if (hole != null)
            {
                hole.OnBallEntered();
                ResetBall();
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("PlayingArea"))
        {
                ResetBall();
        }
    }

    private void ConfigureTrajectoryLine()
    {
        trajectoryLine.startWidth = 0.1f;
        trajectoryLine.endWidth = 0.05f;
        trajectoryLine.material = new Material(Shader.Find("Sprites/Default")); 
        trajectoryLine.material.color = new Color32(185, 141, 249, 255);
        trajectoryLine.useWorldSpace = true;
    }
}
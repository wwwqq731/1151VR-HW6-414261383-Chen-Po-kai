using UnityEngine;

public class BasketController : MonoBehaviour
{
    [Header("舞台邊界限制")]
    public float minX = -1.2f;
    public float maxX = 1.2f;
    public float minZ = -1.2f;
    public float maxZ = 1.2f;
    public float fixedY = 0.5f;

    [Header("移動平滑度")]
    public float moveSpeed = 15f;

    public GameDirector director;

    private Camera mainCam;
    private Plane stagePlane;

    private void Awake()
    {
        mainCam = Camera.main;

        stagePlane = new Plane(Vector3.up, new Vector3(0f, fixedY, 0f));
    }

    private void Update()
    {
        if (director != null && director.IsGameOver) return;

        Vector2 pointerPos;
        bool hasPointer = false;

        if (Input.touchCount > 0)
        {
            pointerPos = Input.GetTouch(0).position;
            hasPointer = true;
        }
        else if (Input.GetMouseButton(0))
        {
            pointerPos = Input.mousePosition;
            hasPointer = true;
        }
        else
        {
            return;
        }

        Ray ray = mainCam.ScreenPointToRay(pointerPos);
        if (stagePlane.Raycast(ray, out float enter))
        {
            Vector3 hitPoint = ray.GetPoint(enter);
            float clampedX = Mathf.Clamp(hitPoint.x, minX, maxX);
            float clampedZ = Mathf.Clamp(hitPoint.z, minZ, maxZ);
            Vector3 targetPos = new Vector3(clampedX, fixedY, clampedZ);

            transform.position = Vector3.Lerp(transform.position, targetPos, moveSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (director != null && director.IsGameOver) return;

        if (other.CompareTag("Apple"))
        {
            director?.OnCatchApple();
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Bomb"))
        {
            director?.OnCatchBomb();
            Destroy(other.gameObject);
        }
    }
}
using UnityEngine;

public class RotatingGem : MonoBehaviour
{
    [SerializeField] private float spinSpeed = 130f;
    [SerializeField] private float bobHeight = 0.2f;
    [SerializeField] private float bobSpeed = 2.5f;
    private Vector3 startPosition;
    private bool collected;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
        transform.position = startPosition + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);

        if (!collected)
        {
            PlatformerPlayer player = FindFirstObjectByType<PlatformerPlayer>();
            if (player != null && Vector3.Distance(transform.position, player.transform.position) < 1.15f)
            {
                Collect(player);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        PlatformerPlayer player = other.GetComponent<PlatformerPlayer>();
        if (player == null)
        {
            return;
        }

        Collect(player);
    }

    private void Collect(PlatformerPlayer player)
    {
        if (collected)
        {
            return;
        }

        collected = true;
        player.CollectGem();
        Destroy(gameObject);
    }
}

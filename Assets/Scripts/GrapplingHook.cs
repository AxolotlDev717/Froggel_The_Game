using System;
using UnityEngine;

public class GrapplingHook : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private LayerMask grappleLayer;
    [SerializeField] private LineRenderer rope;
    [SerializeField] private Rigidbody2D rb2d;



    [Header("Atributos")]
    [SerializeField] private float grappleLength;
    [SerializeField] private float grappleRange;
    [SerializeField] private float reelSpeed;
    [SerializeField] private float swingForce;

    public static event Action<bool> OnIsGrappled;
    public static event Action<bool> OnGrappleReleased;
    private float horizontalInput;
    private Collider2D[] detected;
    private Vector3 grapplePoint;
    private DistanceJoint2D joint;
    public bool IsGrappled {  get; private set; }
    private bool isGrappleReleased;

    private void Awake()
    {
        if (rb2d == null)
        {
            rb2d = GetComponent<Rigidbody2D>();
        }

        if (joint == null)
        {
            joint = gameObject.GetComponent<DistanceJoint2D>();
        }
    }
    void Start()
    {
        joint.enabled = false;
        rope.enabled = false;
    }

    void Update()
    {
        if (IsGrappled)
        {
            horizontalInput = Input.GetAxisRaw("Horizontal");
        }
        else
        {
            horizontalInput = 0;
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (!IsGrappled && Physics2D.OverlapCircle(transform.position, grappleRange, grappleLayer))
            {
                NearestDetector();

                if (detected != null && detected.Length > 0)
                {
                    HookLogic();
                    OnIsGrappled?.Invoke(IsGrappled);

                    isGrappleReleased = false;
                    OnGrappleReleased?.Invoke(isGrappleReleased);
                }
            }

        }

        if (Input.GetMouseButtonUp(0) && IsGrappled)
        {
            joint.enabled = false;
            rope.enabled = false;
            detected = null;

            IsGrappled = false;
            OnIsGrappled?.Invoke(IsGrappled);

            isGrappleReleased = true;
            OnGrappleReleased?.Invoke(isGrappleReleased);

        }

        if (rope.enabled)
        {
            rope.SetPosition(1, transform.position);
        }
    }

    private void FixedUpdate()
    {
        if (IsGrappled)
        {
            if (joint.distance > grappleLength) joint.distance = Mathf.MoveTowards(joint.distance, grappleLength, reelSpeed * Time.fixedDeltaTime);
            Vector2 radial = (transform.position - grapplePoint).normalized;
            Vector2 tangent = new Vector2(-radial.y, radial.x);
            rb2d.AddForce(tangent * swingForce * horizontalInput);
        }
    }
    private void HookLogic()
    {
        joint.connectedAnchor = grapplePoint;
        joint.maxDistanceOnly = true;
        joint.distance = Vector2.Distance(transform.position, grapplePoint);
        joint.enabled = true;
        

        rope.enabled = true;
        rope.SetPosition(0, grapplePoint);
        rope.SetPosition(1, transform.position);


        IsGrappled = true;
    }

    private void NearestDetector()
    {
        detected = Physics2D.OverlapCircleAll(transform.position, grappleRange, grappleLayer);
        float minDistance = Mathf.Infinity;

        foreach (Collider2D obj in detected)
        {
            float distance = Vector2.Distance(transform.position, obj.transform.position);

            if (distance < minDistance)
            {
                minDistance = distance;
                grapplePoint = obj.transform.position;
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, grappleRange);
    }
}

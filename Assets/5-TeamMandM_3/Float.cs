using UnityEngine;

namespace MandM
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Float : MonoBehaviour
    {
        [Tooltip("If this portion of the object is submerged, gravity is balanced out.")]
        [Range(0f, 1f)]
        [SerializeField] private float breakEven = 0.9f;

        private Rigidbody2D rb;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            Debug.Log(rb.mass * rb.gravityScale * Physics2D.gravity.y);
        }

        private void OnTriggerStay2D(Collider2D collision)
        {
            float forceGravity = rb.mass * rb.gravityScale * Physics2D.gravity.y;
            float otherTop = 1097f;

            float distFromCenterToOtherTop = transform.position.y - 
                otherTop;
            float radius = GetComponent<CircleCollider2D>().radius;
            float distSubmerged = radius - distFromCenterToOtherTop;
            float ratioSubmerged = distSubmerged / (radius * 2);
            if (ratioSubmerged > 1f) ratioSubmerged = 1f;

            float archimedesScale = ratioSubmerged / breakEven;
            float archimedesForce = -forceGravity * archimedesScale;
            rb.AddForceY(archimedesForce);

            Debug.Log(otherTop + "\n" + distFromCenterToOtherTop + "\n" + radius + "\n"
                + distSubmerged + "\n" + ratioSubmerged + "\n" + archimedesScale + "\n" + archimedesForce);
        }
    }
}
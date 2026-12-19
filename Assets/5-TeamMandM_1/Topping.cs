using UnityEngine;

namespace MandM
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Topping : MonoBehaviour
    {
        public static bool movementAllowed = true;

        public AudioClip hitOtherTopping;

        private Rigidbody2D rb;

        private void Start()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        private void FixedUpdate()
        {
            bool free = rb.bodyType != RigidbodyType2D.Static;
            if (free ^ movementAllowed) 
            {
                if (movementAllowed) rb.bodyType = RigidbodyType2D.Dynamic;
                else rb.bodyType = RigidbodyType2D.Static;
            }
        }

        public void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.gameObject.CompareTag("Ground"))
            {
                if (!SliderAudio.Instance.toppingCollision.isPlaying)
                    SliderAudio.Instance.toppingCollision.Play();
                return;
            }
            else
            {
                // Freeze toppings in place, so you understand the gravity of your error
                movementAllowed = false;
                Managers.MinigamesManager.DeclareCurrentMinigameLost();
                SliderAudio.Instance.alarm.Play();
            }
        }


    }

}
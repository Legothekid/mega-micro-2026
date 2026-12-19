using UnityEngine;

namespace MandM
{
    public class PickUpPutDown : MonoBehaviour
    {
        [Tooltip("The topping prefabs to place, in the order to place them.")]
        [SerializeField] private BurgerRecipe burger;
        [SerializeField] private float xAmplitude = 5f;
        [SerializeField] private float period = 1f;
        [SerializeField] private float delayBetweenToppings = 0.5f;
        [SerializeField] private float gameEndDelay = 2.0f;

        private float gameEndTimer = 0.0f;
        private float angularFrequency;
        private GameObject currentTopping;
        private int toppingIndex;

        public static bool gameWon = false;

        private void Awake()
        {
            angularFrequency = 2 * Mathf.PI / period;
            toppingIndex = -1;
            IncrementTopping();
        }

        private void Start()
        {
            // Reset static variables
            Topping.movementAllowed = true;
            gameWon = false;
        }

        private void FixedUpdate()
        {
            // Modify position
            float currentx = xAmplitude * Mathf.Cos(angularFrequency * (Time.time % period));
            if (Topping.movementAllowed)
                transform.position = new Vector3(currentx, transform.position.y);
        }

        private void Update()
        {
            // Release topping on space
            if (Topping.movementAllowed && Input.GetKeyDown(KeyCode.Space))
            {
                if (currentTopping.transform.IsChildOf(transform))
                {
                    currentTopping.transform.parent = null;
                    currentTopping.GetComponent<Rigidbody2D>().gravityScale = 1.0f;
                    currentTopping.GetComponentAtIndex<Collider2D>(4).enabled = true;
                    currentTopping.GetComponentAtIndex<Collider2D>(5).enabled = true;


                    if (toppingIndex < burger.recipe.Length - 1)
                    {
                        Invoke("IncrementTopping", delayBetweenToppings);
                    }
                    else
                    {
                        // Barring exceptional circumstances, you win!
                        Managers.MinigamesManager.DeclareCurrentMinigameWon();
                        gameWon = true;
                    }
                }
            }

            // Edge case: Game is lost after the gameEndTimer has begun
            if (!Topping.movementAllowed && gameWon)
            {
                // Reset the timer
                gameEndTimer = 0f;
                Managers.MinigamesManager.DeclareCurrentMinigameLost();
                gameWon = false;
            }

            // Advance the end of game timer
            if (gameWon || !Topping.movementAllowed)
            {
                gameEndTimer += Time.deltaTime;
                if (gameEndTimer >= gameEndDelay)
                {
                    Managers.MinigamesManager.EndCurrentMinigame();
                    SliderAudio.Instance.bg.Stop();
                }
            }

        }

        private void IncrementTopping()
        {
            currentTopping = Instantiate(burger.recipe[++toppingIndex], transform);
            currentTopping.GetComponent<Rigidbody2D>().gravityScale = 0.0f;
            currentTopping.GetComponentAtIndex<Collider2D>(4).enabled = false;
            currentTopping.GetComponentAtIndex<Collider2D>(5).enabled = false;
        }

    }
}

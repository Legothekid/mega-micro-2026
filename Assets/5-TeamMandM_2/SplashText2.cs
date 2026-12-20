using System.Collections;
using UnityEngine;

namespace MandM
{
    public class SplashText2 : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer text;

        [Header("Durations")]
        [SerializeField] private float fadeIn;
        [SerializeField] private float stay;
        [SerializeField] private float fadeOut;

        private float timer = 0.0f;
        private Vector3 baseScale;
        private static Color transparent = new Color(1f, 1f, 1f, 0f);

        private void Start()
        {
            text.color = transparent;
            baseScale = transform.localScale;
            StartCoroutine(Lifecycle());
        }

        private IEnumerator Lifecycle()
        {
            while (timer < fadeIn)
            {
                timer += Time.deltaTime;
                float progress = timer / fadeIn;
                text.color = Color.Lerp(transparent, Color.white, progress);
                text.transform.localScale = Sine(progress) * baseScale;
                yield return null;
            }

            timer = 0.0f;
            text.color = Color.white;
            text.transform.localScale = baseScale;
            yield return new WaitForSeconds(stay);

            while (timer < fadeOut)
            {
                timer += Time.deltaTime;
                float progress = timer / fadeOut;
                text.color = Color.Lerp(Color.white, transparent, progress);
                text.transform.localScale = (1 - Sine(progress)) * baseScale;
                yield return null;
            }

            text.color = transparent;
            gameObject.SetActive(false);
        }

        // Designed to return the first quarter of a sine function within 0 < x < 1
        private float Sine(float x)
        {
            float val = Mathf.Sin((Mathf.PI / 2) * x);
            return val;
        }
    }
}
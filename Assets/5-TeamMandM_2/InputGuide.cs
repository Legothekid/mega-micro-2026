using UnityEngine;

namespace MandM
{
    public class InputGuide : MonoBehaviour
    {
        public Whisk whisk;
        public SpriteRenderer spriteRenderer;
        public Sprite pressed;
        public Sprite unpressed;
        [Range(0, 3)]
        public byte code;

        private void OnEnable()
        {
            whisk.correctInput.AddListener(UpdateSprite);
        }

        private void OnDisable()
        {
            whisk.correctInput.AddListener(UpdateSprite);
        }

        private void Start()
        {
            UpdateSprite();
        }

        private void UpdateSprite()
        {
            if (code == whisk.nextCode)
            {
                spriteRenderer.sprite = pressed;
            } else
            {
                spriteRenderer.sprite = unpressed;
            }
        }
    }
}
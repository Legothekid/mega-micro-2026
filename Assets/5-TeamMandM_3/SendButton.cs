using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MandM
{
    public class SendButton : Vertex
    {
        public float gameEndDelay = 1f;
        public OrderGenerator order;

        [Header("Maus Emotions")]
        public Image maus;
        public Sprite happyMaus;
        public Sprite sadMaus;

        public override void OnSelect()
        {
            if (order.OrderFilled(BobaManager.Instance.productItems))
            {
                Managers.MinigamesManager.DeclareCurrentMinigameWon();
                maus.sprite = happyMaus;
            } else
            {
                Managers.MinigamesManager.DeclareCurrentMinigameLost();
                maus.sprite = sadMaus;
            }
            StartCoroutine(EndMinigame(1f));
        }

        public IEnumerator EndMinigame(float delay)
        {
            yield return new WaitForSeconds(delay);
            Managers.MinigamesManager.EndCurrentMinigame();
        }
    }
}

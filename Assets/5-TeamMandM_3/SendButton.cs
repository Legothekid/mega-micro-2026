using System.Collections;
using UnityEngine;

namespace MandM
{
    public class SendButton : Vertex
    {
        public float gameEndDelay = 1f;
        public OrderGenerator order;

        public override void OnSelect()
        {
            if (order.OrderFilled(BobaManager.Instance.productItems))
            {
                Managers.MinigamesManager.DeclareCurrentMinigameWon();
            } else
            {
                Managers.MinigamesManager.DeclareCurrentMinigameLost();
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

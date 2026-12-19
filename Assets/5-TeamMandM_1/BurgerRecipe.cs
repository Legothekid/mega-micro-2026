using UnityEngine;

namespace MandM
{
    [CreateAssetMenu(fileName = "BurgerRecipe", menuName = "MandM/BurgerRecipe")]
    public class BurgerRecipe : ScriptableObject
    {
        [Tooltip("The toppings prefabs to place, in the order to place them")]
        public GameObject[] recipe;
    }
}

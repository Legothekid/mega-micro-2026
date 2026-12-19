using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MandM
{
    public class Whisk : MonoBehaviour
    {
        private static KeyCode Up = KeyCode.W; // 0
        private static KeyCode Left = KeyCode.A; // 1
        private static KeyCode Down = KeyCode.S; // 2
        private static KeyCode Right = KeyCode.D; // 3

        public static KeyCode NumToCode(byte num)
        {
            switch (num)
            {
                case 0: return Up;
                case 1: return Left;
                case 2: return Down;
                case 3: return Right;
                default: throw new System.ArgumentException("Value " + num +
                            " is not valid; must be 0, 1, 2, or 3");
            }
        }

        // END OF STATIC VARIABLES

        [Tooltip("If a rotation is completed in less than this amount of time, " +
            "the player is stunned momentarily")]
        [SerializeField] private float oneRotationTime = 0.5f;
        [SerializeField] private int totalRotations = 7;
        [SerializeField] private float wrongInputStun = 0.25f;

        [HideInInspector] public byte nextCode;

        private int remainingPresses;
        private bool stunned = false;
        private float timer = 0.0f;
        private List<float> timestamps = new List<float>();

        private void Start()
        {
            //nextCode = (byte) Random.Range(0, 4);
            nextCode = 0;
            Debug.Log("Press " + NumToCode(nextCode));
            remainingPresses = totalRotations * 4;
        }

        private void Update()
        {
            timer += Time.deltaTime;
            if (stunned) { return; }

            bool flag = false;
            for (byte i = 0; i < 4; i++)
            {
                if (Input.GetKeyDown(NumToCode(i)))
                {
                    if (i != nextCode)
                    {
                        // Incorrect character pressed
                        StartCoroutine(Stun(wrongInputStun));
                    } else
                    {
                        // Correct character pressed
                        remainingPresses--;
                        timestamps.Add(timer);
                        flag = true;

                        // Check if going too fast
                        if (timestamps.Count > 4)
                        {
                            float rotStarted = timestamps[^4];
                            if (timer - rotStarted < oneRotationTime)
                            {
                                // Stun player for the difference
                                StartCoroutine(Stun(2 * (timer - rotStarted)));
                            }
                        }
                    }
                }
            }

            if (flag)
            {
                nextCode = (byte) ((nextCode + 1) % 4);
                Debug.Log("Press " + NumToCode(nextCode));
            }
            if (remainingPresses <= 0)
            {
                Managers.MinigamesManager.DeclareCurrentMinigameWon();
                Managers.MinigamesManager.EndCurrentMinigame();
            }
        }

        private IEnumerator Stun(float duration)
        {
            Debug.Log("Stunned!");
            stunned = true;
            yield return new WaitForSeconds(duration);
            Debug.Log("Unstunned");
            stunned = false;
        }
    }
}
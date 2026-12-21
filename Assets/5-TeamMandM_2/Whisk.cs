using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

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

        private static IEnumerator EndGameAfter(float delay)
        {
            yield return new WaitForSeconds(delay);
            if (WhiskAudio.Instance.bg.isPlaying) WhiskAudio.Instance.bg.Stop();
            Managers.MinigamesManager.EndCurrentMinigame();
        }

        // END OF STATIC VARIABLES

        [Tooltip("If a rotation is completed in less than this amount of time, " +
            "the player loses batter")]
        [SerializeField] private float oneRotationTime = 0.5f;
        [SerializeField] private int totalRotations = 7;
        [SerializeField] private int maxMistakes = 5;

        [HideInInspector] public byte nextCode;
        [HideInInspector] public UnityEvent correctInput;
        [HideInInspector] public UnityEvent<float> stunnedFor;

        private int remainingPresses;
        private float remainingMistakes;
        private float timer = 0.0f;
        private List<float> timestamps = new List<float>();

        public float Timer { get => timer; }
        public float GetProgress() { return (1f - remainingPresses / (totalRotations * 4f)); }
        public float MistakeRatio { get => 1f * remainingMistakes / maxMistakes; }

        public float GetTimestamp(int indexFromEnd)
        {
            if (indexFromEnd <= 0) 
                throw new System.ArgumentException("indexFromEnd must be greater than 0");
            if (indexFromEnd > timestamps.Count)
                return 0f;
            return timestamps[^indexFromEnd];
        }

        private void Start()
        {
            //nextCode = (byte) Random.Range(0, 4);
            nextCode = 0;
            remainingPresses = totalRotations * 4;
            remainingMistakes = maxMistakes;
        }

        private void Update()
        {
            timer += Time.deltaTime;

            bool flag = false;
            for (byte i = 0; i < 4; i++)
            {
                if (Input.GetKeyDown(NumToCode(i)))
                {
                    if (i != nextCode)
                    {
                        // Incorrect character pressed
                        stunnedFor.Invoke(0.2f);
                        remainingMistakes -= 0.33f;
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
                                stunnedFor.Invoke(timer - rotStarted);
                                remainingMistakes--;
                            }
                        }
                    }
                }
            }

            if (!WhiskAudio.Instance.whiskSound.isPlaying) WhiskAudio.Instance.whiskSound.Play();

            if (flag)
            {
                nextCode = (byte) ((nextCode + 1) % 4);
                correctInput?.Invoke();
            }

            if (remainingMistakes <= 0)
            {
                Managers.MinigamesManager.DeclareCurrentMinigameLost();
                stunnedFor?.Invoke(3f);
                StartCoroutine(EndGameAfter(1.5f));
                this.enabled = false;
            } else if (remainingPresses <= 0)
            {
                Managers.MinigamesManager.DeclareCurrentMinigameWon();
                StartCoroutine(EndGameAfter(0f));
            }
        }
    }
}
using UnityEngine;

namespace MandM
{
    public class RotateWithWhisk : MonoBehaviour
    {
        public Whisk whisk;
        public Transform toRotate;
        [Range(0f, 1f)]
        [Tooltip("How closely to follow the movement of the whisk")]
        public float followRatio = 1f;

        private float totalAngle = 0f;
        private float targetAngle = 0f;

        private void OnEnable()
        {
            whisk.correctInput.AddListener(IncrementTargetAngle);
        }

        private void OnDisable()
        {
            whisk.correctInput.RemoveListener(IncrementTargetAngle);
        }

        private void IncrementTargetAngle()
        {
            targetAngle += followRatio * 90;
        }

        private void Update()
        {
            if (totalAngle != targetAngle)
            {
                float dtheta = targetAngle - totalAngle;
                float dtime = whisk.Timer - whisk.GetTimestamp(4);
                float angVel = dtheta / dtime;

                totalAngle += angVel * Time.deltaTime;
                if (totalAngle > targetAngle) totalAngle = targetAngle;

                transform.rotation = Quaternion.Euler(0f, 0f, totalAngle);
            }
        }
    }
}

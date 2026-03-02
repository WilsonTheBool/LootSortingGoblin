using System.Collections;
using UnityEngine;

namespace Assets.Scripts.SoundController
{
    public class BattleWheelTickSoundController : MonoBehaviour
    {
        public int tickPoints = 90;

        public float tickCooldown = 0.1f;

        float cooldown;

        public AudioSource clickSource;

        public Transform wheelTransform;


        public float lastValue = 0;

        private void Start()
        {
            lastValue = wheelTransform.rotation.eulerAngles.z;
        }

        private void Update()
        {
            if(cooldown > 0)
            {
                cooldown -= Time.deltaTime;
            }
            else
            {
                float value = wheelTransform.rotation.eulerAngles.z;
                if (value % tickPoints < 5 && Mathf.Abs(value - lastValue) > 10f)
                {
                    lastValue = value;
                    clickSource.PlayOneShot(clickSource.clip);

                    cooldown = tickCooldown;
                }
            }
        }
    }
}
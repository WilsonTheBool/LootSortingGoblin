using System.Collections;
using UnityEngine;

namespace Assets.Scripts.Battle.BattleWheel.AnimationsController
{
    public class BattleWheelAnimController : MonoBehaviour
    {
        public Transform wheel;
        public AudioSource spinAudio;
        public bool isSpinLoop;

        
        public float spinSpeed = 360f;


        public bool spinOnStart = false;


        public Animator wheelAnimator;

        private void Start()
        {
            if(spinOnStart)
                StartSpin();
        }

        public void StartSpin()
        {
            isSpinLoop = true;
            spinAudio.Play();
        }

        public void EndSpin()
        {
            isSpinLoop = false;
            spinAudio.Stop();
        }

        void Update()
        {
            if (isSpinLoop)
            {
                wheel.Rotate(new Vector3(0,0, spinSpeed * Time.deltaTime));

            }
        }

        private void FixedUpdate()
        {
            float animSpeed = (spinSpeed - 200) / 600f;

            wheelAnimator.speed =  Mathf.Clamp(animSpeed, 0f, 2f);

           

            if(spinSpeed < 500)
            {
                float pitch = (spinSpeed - 200) / 300f;
                spinAudio.volume = Mathf.Clamp(animSpeed, 0f, 1f);
            }
            else
            {
                float pitch = (spinSpeed) / 1000f;

                spinAudio.pitch = Mathf.Clamp(animSpeed, 0.95f, 2f);
            }
        }
    }
}
using System;
using UnityEngine;
using UnityEngine.Playables;

namespace FactoryDigitalTwin.Controllers
{
    /// <summary>
    /// Plays/reverses the Roof-Lift Timeline and toggles interior lighting (lightSwitch).
    /// </summary>
    public sealed class RoofTimelineController : MonoBehaviour
    {
        [SerializeField] private PlayableDirector roofDirector;
        [SerializeField] private GameObject lightSwitch;
        [SerializeField] private float reverseSpeed = 1.25f;

        public event Action<bool> OnRoofStateChanged;

        public bool IsRoofLifted { get; private set; }

        private bool _isReversing;
        private bool _forceLights;

        private void Awake()
        {
            if (roofDirector != null)
            {
                if (roofDirector.GetComponent<Animator>() == null)
                    roofDirector.gameObject.AddComponent<Animator>();
                roofDirector.playOnAwake = false;
                roofDirector.extrapolationMode = DirectorWrapMode.Hold;
                roofDirector.time = 0d;
                roofDirector.Evaluate();
            }
            UpdateInteriorLights();
        }

        private void Update()
        {
            if (!_isReversing || roofDirector == null) return;

            double nextTime = roofDirector.time - Time.deltaTime * reverseSpeed;
            if (nextTime <= 0d)
            {
                roofDirector.time = 0d;
                roofDirector.Evaluate();
                roofDirector.Stop();
                _isReversing = false;
                UpdateInteriorLights();
                return;
            }

            roofDirector.time = nextTime;
            roofDirector.Evaluate();
        }

        public void SetRoofLifted(bool lifted)
        {
            if (IsRoofLifted == lifted) return;
            IsRoofLifted = lifted;

            if (roofDirector != null)
            {
                if (lifted)
                {
                    _isReversing = false;
                    roofDirector.time = Mathf.Clamp((float)roofDirector.time, 0f, (float)roofDirector.duration);
                    roofDirector.Play();
                }
                else
                {
                    roofDirector.Pause();
                    _isReversing = true;
                }
            }

            UpdateInteriorLights();
            OnRoofStateChanged?.Invoke(IsRoofLifted);
        }

        public void SetForceLights(bool forceOn)
        {
            _forceLights = forceOn;
            UpdateInteriorLights();
        }

        public void ToggleRoof() => SetRoofLifted(!IsRoofLifted);

        private void UpdateInteriorLights()
        {
            if (lightSwitch != null)
            {
                lightSwitch.SetActive(IsRoofLifted || _isReversing || _forceLights);
            }
        }
    }
}

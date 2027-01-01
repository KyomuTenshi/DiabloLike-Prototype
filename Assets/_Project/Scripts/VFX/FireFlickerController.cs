using UnityEngine;

namespace DiabloLike.VFX
{
    public class FireFlickerController : MonoBehaviour
    {
        [Header("References (пусто = найдутся в дочерних)")]
        [SerializeField] private Light fireLight;
        [SerializeField] private ParticleSystem[] layers;

        [Header("Light")]
        [SerializeField, Min(0f)] private float baseIntensity = 5f;
        [SerializeField, Min(0f)] private float baseRange = 7f;
        [SerializeField, Range(0f, 1f)] private float intensityFlicker = 0.25f;
        [SerializeField, Range(0f, 0.3f)] private float rangeFlicker = 0.06f;
        [SerializeField, Min(0f)] private float flickerSpeed = 3.5f;
        [SerializeField] private Vector3 positionJitter = new Vector3(0.04f, 0.025f, 0.04f);

        [Header("Power")]
        [SerializeField, Range(0f, 1.5f)] private float startPower = 1f;
        [SerializeField, Min(0.01f)] private float powerChangeSpeed = 1.5f;
        [SerializeField, Range(0.1f, 1f)] private float minSizeScale = 0.4f;

        [Header("Attachment")]
        [Tooltip("Пламя и свет смотрят вверх, даже если родительская кость наклонена")]
        [SerializeField] private bool keepUpright = true;

        private float power;
        private float targetPower;
        private float seed;
        private Vector3 lightRestPosition;
        private float[] baseRateOverTime;
        private float[] baseRateOverDistance;
        private ParticleSystem.MinMaxCurve[] baseStartSize;

        public float Power => power;

        private void Awake()
        {
            if (layers == null || layers.Length == 0)
                layers = GetComponentsInChildren<ParticleSystem>(true);
            if (fireLight == null)
                fireLight = GetComponentInChildren<Light>(true);
            if (fireLight != null)
                lightRestPosition = fireLight.transform.localPosition;

            baseRateOverTime = new float[layers.Length];
            baseRateOverDistance = new float[layers.Length];
            baseStartSize = new ParticleSystem.MinMaxCurve[layers.Length];

            for (int i = 0; i < layers.Length; i++)
            {
                baseRateOverTime[i] = layers[i].emission.rateOverTimeMultiplier;
                baseRateOverDistance[i] = layers[i].emission.rateOverDistanceMultiplier;
                baseStartSize[i] = layers[i].main.startSize;
            }

            seed = Random.value * 100f;
            SetFirePowerImmediate(startPower);
        }

        /// <summary>0 = потушен, 1 = норма, до 1.5 = вспышка. Меняется плавно.</summary>
        public void SetFirePower(float value)
        {
            targetPower = Mathf.Clamp(value, 0f, 1.5f);
        }

        public void SetFirePowerImmediate(float value)
        {
            SetFirePower(value);
            power = targetPower;
            ApplyToParticles();

            // Prewarm мог уже наполнить систему до того, как мы выключили эмиссию
            if (power <= 0f)
                foreach (ParticleSystem layer in layers) layer.Clear();
        }

        [ContextMenu("Ignite")]
        public void Ignite() => SetFirePower(1f);

        [ContextMenu("Extinguish")]
        public void Extinguish() => SetFirePower(0f);

        private void Update()
        {
            if (power != targetPower)
            {
                power = Mathf.MoveTowards(power, targetPower, powerChangeSpeed * Time.deltaTime);
                ApplyToParticles();
            }
        }

        private void LateUpdate()
        {
            // LateUpdate: после того как Animator уже подвинул кости
            if (keepUpright)
                transform.rotation = Quaternion.identity;

            UpdateLight();
        }

        private void ApplyToParticles()
        {
            float sizeScale = Mathf.LerpUnclamped(minSizeScale, 1f, power);

            for (int i = 0; i < layers.Length; i++)
            {
                ParticleSystem.EmissionModule emission = layers[i].emission;
                emission.enabled = power > 0.01f; // живые частицы догорают сами
                emission.rateOverTimeMultiplier = baseRateOverTime[i] * power;
                emission.rateOverDistanceMultiplier = baseRateOverDistance[i] * power;

                // Копия структуры: исходные значения не накапливают ошибку
                ParticleSystem.MinMaxCurve size = baseStartSize[i];
                if (size.mode == ParticleSystemCurveMode.Constant ||
                    size.mode == ParticleSystemCurveMode.TwoConstants)
                {
                    size.constantMin *= sizeScale;
                    size.constantMax *= sizeScale;
                }
                else
                {
                    size.curveMultiplier *= sizeScale;
                }

                ParticleSystem.MainModule main = layers[i].main;
                main.startSize = size;
            }
        }

        private void UpdateLight()
        {
            if (fireLight == null) return;

            fireLight.enabled = power > 0.001f;
            if (!fireLight.enabled) return;

            float flicker = Noise(0f);
            fireLight.intensity = baseIntensity * power * (1f + flicker * intensityFlicker);
            fireLight.range = baseRange * Mathf.Lerp(0.6f, 1f, power) * (1f + flicker * rangeFlicker);

            Vector3 offset = new Vector3(Noise(1f), Noise(2f), Noise(3f));
            fireLight.transform.localPosition = lightRestPosition + Vector3.Scale(offset, positionJitter);
        }

        /// <summary>Две октавы Перлина, примерно -1..1.</summary>
        private float Noise(float channel)
        {
            float x = seed + channel * 17.31f;
            float t = Time.time * flickerSpeed;
            float slow = Mathf.PerlinNoise(x, t) * 2f - 1f;
            float fast = Mathf.PerlinNoise(x + 53.7f, t * 2.7f) * 2f - 1f;
            return slow * 0.75f + fast * 0.35f;
        }
    }
}

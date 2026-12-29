using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class CampfireController : MonoBehaviour
{
    [Header("Lights")]
    [SerializeField] private Light2D light2DObject;
    [SerializeField] private Light2D light2DGround;
    
    [Header("일렁임 속도")]
    public float flickerSpeed = 0.6f;

    [Header("전체 일렁임 강도")]
    [Range(0f, 5f)]
    public float flickerStrength = 1f;

    [Header("라이트별 일렁임 강도")]
    [Range(0f, 1f)]
    public float objFlickerStrength = 0.3f;

    [Range(0f, 1f)]
    public float groundFlickerStrength = 0.15f;

    [Header("라이트 미세 흔들림(그림자 일렁임용)")]
    public float positionJitter = 0.06f;

    [Min(0.01f)]
    public float jitterDuration = 0.2f;

    public float Flicker { get; private set; }

    private Vector3 objectOrigin;
    private Vector3 groundOrigin;
    private float objectBaseIntensity;
    private float groundBaseIntensity;
    private float noiseTime;
    private TweenerCore<Vector3, Vector3, VectorOptions> jitterTween;
    private Vector3 currentOffset;

    private static readonly int FlickerID = Shader.PropertyToID("_Flicker");

    private SpriteRenderer spriteRenderer;
    private MaterialPropertyBlock propertyBlock;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        propertyBlock = new MaterialPropertyBlock();
    }

    private void OnEnable()
    {
        if (light2DObject == null || light2DGround == null)
        {
            Debug.LogWarning("모닥불의 두 Light2D 참조를 지정해 주세요.", this);
            enabled = false;
            return;
        }

        objectOrigin = light2DObject.transform.localPosition;
        groundOrigin = light2DGround.transform.localPosition;
        objectBaseIntensity = light2DObject.intensity;
        groundBaseIntensity = light2DGround.intensity;
        currentOffset = Vector3.zero;
        spriteRenderer.GetPropertyBlock(propertyBlock);
        
        UpdateFlicker();
        PlayJitter();
    }

    private void OnDisable()
    {
        if (jitterTween == null)
        {
            return;
        }

        jitterTween.Kill();
        jitterTween = null;

        if (light2DObject != null)
        {
            light2DObject.transform.localPosition = objectOrigin;
            light2DObject.intensity = objectBaseIntensity;
        }

        if (light2DGround != null)
        {
            light2DGround.transform.localPosition = groundOrigin;
            light2DGround.intensity = groundBaseIntensity;
        }
    }

    private void PlayJitter()
    {
        Vector3 targetOffset = Random.insideUnitCircle * positionJitter;
        jitterTween = DOTween.To(() => currentOffset, ApplyOffset, targetOffset, jitterDuration)
            .SetEase(Ease.InOutSine)
            .SetAutoKill(false)
            .OnComplete(RestartJitter);
    }

    private void RestartJitter()
    {
        Vector3 targetOffset = Random.insideUnitCircle * positionJitter;
        jitterTween.ChangeEndValue(targetOffset, jitterDuration, true);
        jitterTween.Restart();
    }

    private void ApplyOffset(Vector3 offset)
    {
        currentOffset = offset;
        light2DObject.transform.localPosition = objectOrigin + offset;
        light2DGround.transform.localPosition = groundOrigin + offset;
    }

    private void Update()
    {
        noiseTime += Time.deltaTime * flickerSpeed;
        UpdateFlicker();
    }

    private void UpdateFlicker()
    {
        float slowNoise = Mathf.PerlinNoise(noiseTime * 0.4f, 0f);
        float fastNoise = Mathf.PerlinNoise(noiseTime * 1.5f, 10f);
        float noise = slowNoise * 0.7f + fastNoise * 0.3f;
        Flicker = Mathf.Clamp01((noise - 0.5f) * flickerStrength + 0.5f);

        float variation = Flicker * 2f - 1f;
        light2DObject.intensity = objectBaseIntensity * (1f + variation * objFlickerStrength);
        light2DGround.intensity = groundBaseIntensity * (1f + variation * groundFlickerStrength);

        UpdateShader();
    }

    private void UpdateShader()
    {
        propertyBlock.SetFloat(FlickerID, Flicker);
        spriteRenderer.SetPropertyBlock(propertyBlock);
    }
}

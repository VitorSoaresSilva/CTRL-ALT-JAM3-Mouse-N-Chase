using System.Collections;
using _Developers.Vitor;
using PathCreation;
using UnityEngine;

/// <summary>
/// Throws barrels and pianos onto a warned lane ahead of the player.
/// </summary>
public class BossDropController : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject barrelPrefab;
    [SerializeField] private GameObject pianoPrefab;
    [SerializeField] private GameObject dropEffectPrefab;

    [Header("Timing")]
    [SerializeField] private float barrelMinInterval = 4f;
    [SerializeField] private float barrelMaxInterval = 7f;
    [SerializeField] private float pianoMinInterval = 12f;
    [SerializeField] private float pianoMaxInterval = 20f;
    [SerializeField] private float warningSeconds = 2f;

    [Header("Spawn")]
    [SerializeField] private float laneOffset = 3.5f;
    [SerializeField] private float pianoHeight = 12f;
    [SerializeField] private float pianoLifetime = 12f;
    [SerializeField] private float barrelAheadPadding = 10f;
    [SerializeField] private float pianoAheadPadding = 14f;

    [Header("Optional warning UI")]
    [SerializeField] private GameObject help;

    private Transform playerTransform;
    private EnemyDamage bossDamage;
    private bool active;
    private Transform dropHolder;
    private bool throwBusy;
    private int lastBarrelLane = int.MinValue;
    private int lastPianoLane = int.MinValue;

    public GameObject DropEffectPrefab => dropEffectPrefab;

    public void Configure(
        GameObject barrel,
        GameObject piano,
        GameObject effect,
        Transform player,
        EnemyDamage damage,
        Transform holder = null)
    {
        barrelPrefab = barrel;
        pianoPrefab = piano;
        dropEffectPrefab = effect;
        playerTransform = player;
        bossDamage = damage;
        dropHolder = holder;
    }

    public void BeginDrops()
    {
        if (active)
            return;

        active = true;
        StopAllCoroutines();
        StartCoroutine(BarrelLoop());
        StartCoroutine(PianoLoop());
    }

    public void StopDrops()
    {
        active = false;
        StopAllCoroutines();
        throwBusy = false;
        if (help != null)
            help.SetActive(false);
    }

    void OnDisable()
    {
        StopDrops();
    }

    private IEnumerator BarrelLoop()
    {
        yield return new WaitForSeconds(Random.Range(2f, 4f));

        while (active)
        {
            yield return StartCoroutine(DropBarrel());
            yield return new WaitForSeconds(Random.Range(barrelMinInterval, barrelMaxInterval));
        }
    }

    private IEnumerator PianoLoop()
    {
        yield return new WaitForSeconds(Random.Range(6f, 10f));

        while (active)
        {
            if (help != null)
                help.SetActive(true);

            yield return StartCoroutine(DropPiano());

            if (help != null)
                help.SetActive(false);

            yield return new WaitForSeconds(Random.Range(pianoMinInterval, pianoMaxInterval));
        }
    }

    private IEnumerator DropBarrel()
    {
        if (barrelPrefab == null)
            yield break;

        int lane = NextLane(ref lastBarrelLane);
        yield return PlayThrow(lane);

        if (!TryImpactPoint(lane, barrelAheadPadding, out Vector3 impact))
            yield break;

        GameObject shadow = CreateShadow(impact, 2.4f);
        yield return new WaitForSeconds(warningSeconds);

        Transform parent = dropHolder != null ? dropHolder : null;
        GameObject barrel = Instantiate(barrelPrefab, transform.position + Vector3.up * 2.5f, Quaternion.identity, parent);
        yield return FlyTo(barrel.transform, impact + Vector3.up * 6f, 0.55f);
        yield return FlyTo(barrel.transform, impact + Vector3.up * 0.4f, 0.35f);

        if (shadow != null)
            Destroy(shadow);

        SpawnBurst(impact, new Color(0.75f, 0.55f, 0.25f), 0.7f);
        if (dropEffectPrefab != null)
        {
            GameObject fx = Instantiate(dropEffectPrefab, impact, Quaternion.identity, parent);
            Destroy(fx, 3f);
        }

        BossThrowable throwable = barrel.GetComponent<BossThrowable>();
        if (throwable != null)
            throwable.Init(transform, bossDamage, impact.y + 0.4f, dropEffectPrefab);
    }

    private IEnumerator DropPiano()
    {
        if (pianoPrefab == null)
            yield break;

        int lane = NextLane(ref lastPianoLane);
        yield return PlayThrow(lane);

        if (!TryImpactPoint(lane, pianoAheadPadding, out Vector3 impact))
            yield break;

        GameObject shadow = CreateShadow(impact, 3.4f);
        yield return new WaitForSeconds(warningSeconds);

        Transform parent = dropHolder != null ? dropHolder : null;
        Vector3 start = transform.position + Vector3.up * 3f + transform.right * (lane * 1.2f);
        GameObject piano = Instantiate(pianoPrefab, start, Quaternion.identity, parent);

        Rigidbody rb = piano.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.linearVelocity = Vector3.zero;
        }

        BossPianoHazard hazard = piano.GetComponent<BossPianoHazard>();
        if (hazard == null)
            hazard = piano.AddComponent<BossPianoHazard>();
        hazard.Arm();

        yield return FlyTo(piano.transform, impact + Vector3.up * pianoHeight, 0.65f);
        yield return FlyTo(piano.transform, impact, 0.4f);

        if (shadow != null)
            Destroy(shadow);

        hazard.NotifyLanded(impact);

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
            rb.linearVelocity = Vector3.zero;
        }

        Destroy(piano, pianoLifetime);
    }

    private IEnumerator PlayThrow(int lane)
    {
        while (throwBusy && active)
            yield return null;

        throwBusy = true;
        EnemyCarFollowPath follow = GetComponent<EnemyCarFollowPath>();
        Transform visual = follow != null && follow.car != null ? follow.car : transform;
        Quaternion start = visual.localRotation;
        Quaternion lean = start * Quaternion.Euler(-16f, lane * 22f, lane * -12f);

        float t = 0f;
        while (t < 1f && active)
        {
            t += Time.deltaTime / 0.22f;
            visual.localRotation = Quaternion.Slerp(start, lean, Mathf.Clamp01(t));
            yield return null;
        }

        t = 0f;
        while (t < 1f && active)
        {
            t += Time.deltaTime / 0.2f;
            visual.localRotation = Quaternion.Slerp(lean, start, Mathf.Clamp01(t));
            yield return null;
        }

        visual.localRotation = start;
        throwBusy = false;
    }

    private IEnumerator FlyTo(Transform target, Vector3 destination, float duration)
    {
        if (target == null)
            yield break;

        Vector3 start = target.position;
        float t = 0f;
        while (t < 1f && target != null && active)
        {
            t += Time.deltaTime / Mathf.Max(0.05f, duration);
            float u = Mathf.Clamp01(t);
            Vector3 pos = Vector3.Lerp(start, destination, u);
            pos.y += Mathf.Sin(u * Mathf.PI) * 2.5f;
            target.position = pos;
            target.Rotate(Vector3.up, 180f * Time.deltaTime, Space.World);
            yield return null;
        }

        if (target != null)
            target.position = destination;
    }

    private bool TryImpactPoint(int lane, float padding, out Vector3 point)
    {
        point = transform.position;
        CarFollowPath player = null;
        if (playerTransform != null)
        {
            PlayerCar car = playerTransform.GetComponentInParent<PlayerCar>();
            if (car != null)
                player = car.Follow;
            if (player == null)
                player = playerTransform.GetComponentInParent<CarFollowPath>();
        }

        PathCreator creator = player != null ? player.pathCreator : null;
        if (creator == null || creator.path == null)
        {
            point = (playerTransform != null ? playerTransform.position : transform.position)
                + transform.forward * (padding + 18f)
                + transform.right * (lane * laneOffset);
            return true;
        }

        float speed = player != null ? Mathf.Max(8f, player.MoveSpeed) : 30f;
        float ahead = speed * warningSeconds + padding;
        float distance = player.distanceTravelled + ahead;
        VertexPath path = creator.path;
        point = path.GetPointAtDistance(distance, EndOfPathInstruction.Loop);
        Vector3 normal = path.GetNormalAtDistance(distance, EndOfPathInstruction.Loop);
        point += normal * (Mathf.Clamp(lane, -1, 1) * laneOffset);
        return true;
    }

    private static int NextLane(ref int lastLane)
    {
        int lane = Random.Range(-1, 2);
        if (lane == lastLane)
        {
            lane = lastLane + Random.Range(1, 3);
            if (lane > 1)
                lane -= 3;
        }

        lastLane = lane;
        return lane;
    }

    private GameObject CreateShadow(Vector3 impact, float size)
    {
        GameObject shadow = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        shadow.name = "BossDropShadow";
        Collider col = shadow.GetComponent<Collider>();
        if (col != null)
            Destroy(col);

        shadow.transform.position = impact + Vector3.up * 0.06f;
        shadow.transform.localScale = new Vector3(size, 0.02f, size);
        if (dropHolder != null)
            shadow.transform.SetParent(dropHolder, true);

        Renderer renderer = shadow.GetComponent<Renderer>();
        if (renderer != null)
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null)
                shader = Shader.Find("Unlit/Color");
            if (shader == null)
                shader = Shader.Find("Universal Render Pipeline/Unlit");

            Material mat = new Material(shader);
            Color color = new Color(0.02f, 0.02f, 0.02f, 0.72f);
            if (mat.HasProperty("_Color"))
                mat.SetColor("_Color", color);
            if (mat.HasProperty("_BaseColor"))
                mat.SetColor("_BaseColor", color);
            renderer.sharedMaterial = mat;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        return shadow;
    }

    public static void SpawnBurst(Vector3 point, Color color, float size)
    {
        GameObject go = new GameObject("BossImpactBurst");
        go.transform.position = point;
        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.startColor = color;
        main.startSize = size;
        main.startLifetime = 0.45f;
        main.startSpeed = 4.5f;
        main.duration = 0.3f;
        main.loop = false;
        main.maxParticles = 28;
        var emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 18) });
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.35f;
        ps.Play();
        Destroy(go, 1.2f);
    }
}

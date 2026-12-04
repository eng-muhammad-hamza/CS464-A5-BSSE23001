using System.Collections.Generic;
using UnityEngine;

public class PooledItem : MonoBehaviour
{
    public Stack<PooledItem> home;
    public bool stored;
    float expireAt;

    public void armExpiry(float seconds) => expireAt = seconds > 0f ? Time.time + seconds : 0f;

    void Update()
    {
        if (expireAt > 0f && Time.time >= expireAt) LevelReusePool.release(gameObject);
    }

    public void giveBack()
    {
        expireAt = 0f;
        if (home == null || LevelReusePool.instance == null) { Destroy(gameObject); return; }
        LevelReusePool.instance.store(this);
    }
}

public class LevelReusePool : MonoBehaviour
{
    public static LevelReusePool instance { get; private set; }

    [SerializeField] bool reuseEnabled = true;
    [SerializeField] GameObject[] prewarmPrefabs;
    [SerializeField] int[] prewarmCounts;
    [SerializeField] int effectBursts = 12;
    [SerializeField] int effectRings = 6;
    [SerializeField] int effectTexts = 6;

    readonly Dictionary<GameObject, Stack<PooledItem>> stacks = new Dictionary<GameObject, Stack<PooledItem>>();
    Transform storeRoot;

    public bool isReuseEnabled => reuseEnabled;

    void Awake()
    {
        instance = this;
        storeRoot = new GameObject("PooledPickupsAndBullets").transform;
        storeRoot.SetParent(transform, false);
        JuiceFx.useReuse = reuseEnabled;
        JuiceFx.clearPools();
    }

    void Start()
    {
        if (!reuseEnabled) return;
        if (prewarmPrefabs != null)
        {
            for (int i = 0; i < prewarmPrefabs.Length; i++)
            {
                if (prewarmPrefabs[i] == null) continue;
                int count = prewarmCounts != null && i < prewarmCounts.Length ? prewarmCounts[i] : 0;
                Stack<PooledItem> stack = stackFor(prewarmPrefabs[i]);
                for (int n = 0; n < count; n++) store(make(prewarmPrefabs[i], stack));
            }
        }
        JuiceFx.prewarm(effectBursts, effectRings, effectTexts);
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    Stack<PooledItem> stackFor(GameObject prefab)
    {
        if (!stacks.TryGetValue(prefab, out Stack<PooledItem> stack))
        {
            stack = new Stack<PooledItem>();
            stacks.Add(prefab, stack);
        }
        return stack;
    }

    PooledItem make(GameObject prefab, Stack<PooledItem> stack)
    {
        GameObject made = Instantiate(prefab, storeRoot);
        if (!made.TryGetComponent(out PooledItem item)) item = made.AddComponent<PooledItem>();
        item.home = stack;
        return item;
    }

    internal void store(PooledItem item)
    {
        if (item.stored) return;
        item.stored = true;
        item.gameObject.SetActive(false);
        item.transform.SetParent(storeRoot, false);
        item.home.Push(item);
    }

    public static GameObject take(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null, float lifetimeSeconds = 0f)
    {
        if (instance == null || !instance.reuseEnabled)
        {
            GameObject plain = Instantiate(prefab, position, rotation, parent);
            if (lifetimeSeconds > 0f) Destroy(plain, lifetimeSeconds);
            return plain;
        }

        Stack<PooledItem> stack = instance.stackFor(prefab);
        PooledItem item = null;
        while (stack.Count > 0 && item == null) item = stack.Pop();
        if (item == null) item = instance.make(prefab, stack);

        item.stored = false;
        Transform itemTransform = item.transform;
        itemTransform.SetParent(parent, false);
        itemTransform.SetPositionAndRotation(position, rotation);
        item.armExpiry(lifetimeSeconds);
        item.gameObject.SetActive(true);
        return item.gameObject;
    }

    public static void release(GameObject target)
    {
        if (instance != null && instance.reuseEnabled && target.TryGetComponent(out PooledItem item) && item.home != null) item.giveBack();
        else Destroy(target);
    }
}

public class PooledParticleReturn : MonoBehaviour
{
    void OnParticleSystemStopped() => LevelReusePool.release(gameObject);
}

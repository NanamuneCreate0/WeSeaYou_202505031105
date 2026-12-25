using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(BoxCollider2D))]
public sealed class StageCheckpoint : MonoBehaviour
{
    private static StageCheckpoint current;
    private static string pendingRetry;
    private static bool leaving;

    // Checkpoints are children of their area. The transform is the spawn point,
    // while the trigger's offset and size define the detection region.
    private string Key => $"{gameObject.scene.path}/{transform.parent.name}/{name}";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        current = null;
        pendingRetry = null;
        leaving = false;
    }

    private void Reset() => GetComponent<BoxCollider2D>().isTrigger = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!leaving && isActiveAndEnabled && !other.isTrigger && other.CompareTag("Player"))
            current = this;
    }

    private void OnDisable()
    {
        if (current == this) current = null;
    }

    public static void Retry()
    {
        if (leaving) return;
        leaving = true;
        var scene = SceneManager.GetActiveScene();
        pendingRetry = current && current.gameObject.scene == scene ? current.Key : null;
        SceneManager.LoadScene(scene.buildIndex);
    }

    public static Vector3 ResolveSpawn(GameObject area, Vector3 start)
    {
        // Only an explicit retry can transfer a checkpoint to the next scene.
        string key = pendingRetry;
        ResetState();
        if (key != null)
        {
            foreach (var point in area.GetComponentsInChildren<StageCheckpoint>())
            {
                if (!point.isActiveAndEnabled || point.Key != key) continue;
                current = point;
                return point.transform.position;
            }
        }
        return start;
    }

    public static void EndAttempt()
    {
        current = null;
        pendingRetry = null;
        leaving = true;
    }
}


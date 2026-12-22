using UnityEngine;

public class DestroyActivator : MonoBehaviour
{
    [SerializeField] private MonoBehaviour activatableMonoBehaviour;

    private IActivatable _target;
    private bool notified;

    private void Awake()
    {
        _target = activatableMonoBehaviour as IActivatable;

        if (_target == null)
        {
            Debug.LogError($"{name}: Activatable Object must implement IActivatable.", this);
        }
    }

    // Only gameplay destruction should trigger linked objects. Scene unload must stay silent.
    public static void DestroyInGame(GameObject source)
    {
        foreach (var activator in source.GetComponents<DestroyActivator>())
            activator.NotifyDestroyed();

        Destroy(source);
    }

    private void NotifyDestroyed()
    {
        if (notified) return;
        notified = true;
        _target?.Activate();
    }
}

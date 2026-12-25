using System.Collections;
using UnityEngine;

public class BombAbility : MonoBehaviour
{
    const float explodeAfterSeconds = 6f;

    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        StartCoroutine(ExplodeCoroutine());
    }

    private IEnumerator ExplodeCoroutine()
    {
        const float warningSeconds = 4f;
        yield return new WaitForSeconds(explodeAfterSeconds - warningSeconds);

        Color original = spriteRenderer.color;
        float phase = 0f;
        for (float elapsed = 0f; elapsed < warningSeconds; elapsed += Time.deltaTime)
        {
            float frequency = Mathf.Lerp(1f, 5f, elapsed / warningSeconds);
            spriteRenderer.color = Color.Lerp(original, Color.red, Mathf.PingPong(phase, 1f));
            yield return null;
            phase += 2f * frequency * Time.deltaTime;
        }

        OnExplod();
        Destroy(gameObject);
    }

    private void OnExplod()
    {
        SEManager_Nana.Instance.PlaySE(GameAssetManager.Instance.GameAssets.bombSE);
        Instantiate(
            GameAssetManager.Instance.GameAssets.bombHitboxPrefab,
            transform.position,
            Quaternion.identity);
    }
}
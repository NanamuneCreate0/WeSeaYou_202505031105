using System.Collections.Generic;
using UnityEngine;

public class BackgroundParallax : MonoBehaviour // AI作成、未検証
{
    [System.Serializable]
    public class BackgroundLayer
    {
        public GameObject background;
        public float scrollRate;

        [HideInInspector]
        public float backgroundWidth;

        [HideInInspector]
        public List<GameObject> copies = new List<GameObject>();
    }

    [SerializeField] List<BackgroundLayer> backgrounds;

    private Camera mainCamera;
    private float lastCameraX;

    private Sprite skyStrip;
    private BackgroundLayer skyLayer;

    private void Start()
    {
        mainCamera = Camera.main;
        lastCameraX = mainCamera.transform.position.x;

        foreach (BackgroundLayer layer in backgrounds)
        {
            if (layer.background == null)
                continue;

            SpriteRenderer spriteRenderer =
                layer.background.GetComponent<SpriteRenderer>();

            if (spriteRenderer == null)
                continue;

            layer.backgroundWidth = spriteRenderer.bounds.size.x;
            if (skyLayer == null && spriteRenderer.sprite != null)
            {
                skyLayer = layer;
                AddSky(spriteRenderer);
            }
        }
    }

    private void AddSky(SpriteRenderer source)
    {
        // The first layer is the sky. Reuse its top-center pixel (#1D95FF)
        // with the same material so the extension matches the imported texture.
        Sprite sprite = source.sprite;
        Rect rect = sprite.rect;
        var pixel = new Rect(Mathf.Floor(rect.center.x), rect.yMax - 1, 1, 1);
        skyStrip = Sprite.Create(sprite.texture, pixel, new Vector2(0.5f, 0f),
            1f, 0, SpriteMeshType.FullRect);

        var panel = new GameObject("SkyExtension", typeof(SpriteRenderer));
        panel.layer = source.gameObject.layer;
        panel.transform.SetParent(source.transform, false);
        var sky = panel.GetComponent<SpriteRenderer>();
        sky.sprite = skyStrip;
        sky.sharedMaterial = source.sharedMaterial;
        sky.color = source.color;
        sky.sortingLayerID = source.sortingLayerID;
        sky.sortingOrder = source.sortingOrder - 1;
    }

    private void OnDestroy()
    {
        if (skyStrip != null)
            Destroy(skyStrip);
    }

    private void LateUpdate()
    {
        float cameraMoveX =
            mainCamera.transform.position.x - lastCameraX;

        foreach (BackgroundLayer layer in backgrounds)
        {
            if (layer.background == null || layer.backgroundWidth <= 0f)
                continue;

            MoveBackground(
                layer.background,
                cameraMoveX,
                layer
            );

            foreach (GameObject copy in layer.copies)
            {
                if (copy == null)
                    continue;

                MoveBackground(
                    copy,
                    cameraMoveX,
                    layer
                );
            }

            CheckBackgroundLoop(layer);
        }

        lastCameraX = mainCamera.transform.position.x;
    }

    private void MoveBackground(
        GameObject background,
        float cameraMoveX,
        BackgroundLayer layer)
    {
        var renderer = background.GetComponent<SpriteRenderer>();
        Bounds bounds = renderer.bounds;
        float height = 2f * mainCamera.orthographicSize;
        float bottom = mainCamera.transform.position.y - mainCamera.orthographicSize;
        Vector3 pos = background.transform.position;

        pos.x += cameraMoveX * layer.scrollRate;
        pos.y += bottom - bounds.min.y;

        if (layer == skyLayer)
        {
            Transform sky = background.transform.Find("SkyExtension");
            float overlap = height / Mathf.Max(1, mainCamera.pixelHeight);
            Vector3 scale = background.transform.lossyScale;
            Bounds local = renderer.localBounds;
            sky.localPosition = new Vector3(local.center.x, local.max.y - overlap / scale.y, 0f);
            sky.localScale = new Vector3((bounds.size.x + overlap) / scale.x,
                (Mathf.Max(0f, height - bounds.size.y) + 2f * overlap) / scale.y, 1f);
        }

        background.transform.position = pos;
    }

    private void CheckBackgroundLoop(BackgroundLayer layer)
    {
        float cameraLeft = mainCamera.transform.position.x
            - mainCamera.orthographicSize * mainCamera.aspect;

        float cameraRight = mainCamera.transform.position.x
            + mainCamera.orthographicSize * mainCamera.aspect;

        // 画面上の約1ピクセル分をワールド座標に変換
        float overlap =
            (2f * mainCamera.orthographicSize) / Screen.height;

        GameObject rightmost = layer.background;
        GameObject leftmost = layer.background;

        foreach (GameObject copy in layer.copies)
        {
            if (copy == null)
                continue;

            if (copy.transform.position.x > rightmost.transform.position.x)
                rightmost = copy;

            if (copy.transform.position.x < leftmost.transform.position.x)
                leftmost = copy;
        }

        SpriteRenderer rightSprite =
            rightmost.GetComponent<SpriteRenderer>();

        SpriteRenderer leftSprite =
            leftmost.GetComponent<SpriteRenderer>();

        float step = Mathf.Max(layer.backgroundWidth - overlap, layer.backgroundWidth * 0.5f);
        int addRight = Mathf.CeilToInt((cameraRight - rightSprite.bounds.max.x) / step);
        int addLeft = Mathf.CeilToInt((leftSprite.bounds.min.x - cameraLeft) / step);
        for (int i = 0; i < addRight; i++)
            rightmost = CreateCopy(layer, rightmost, step);
        for (int i = 0; i < addLeft; i++)
            leftmost = CreateCopy(layer, leftmost, -step);
    }

    private GameObject CreateCopy(
        BackgroundLayer layer,
        GameObject source,
        float offsetX)
    {
        GameObject copy = Instantiate(
            source,
            source.transform.position,
            source.transform.rotation,
            transform
        );

        Vector3 pos = copy.transform.position;

        pos.x += offsetX;

        copy.transform.position = pos;

        layer.copies.Add(copy);
        return copy;
    }
}
/*using System.Collections.Generic;//1px重ねる前のスクリプト。細い隙間が見えてしまうため改変した
using UnityEngine;

public class BackgroundParallax : MonoBehaviour//AI作成、未検証
{
    [System.Serializable]
    public class BackgroundLayer
    {
        public GameObject background;
        public float scrollRate;

        [HideInInspector]
        public float backgroundWidth;

        [HideInInspector]
        public List<GameObject> copies = new List<GameObject>();
    }

    [SerializeField] List<BackgroundLayer> backgrounds;

    private Camera mainCamera;
    private float lastCameraX;

    private void Start()
    {
        mainCamera = Camera.main;
        lastCameraX = mainCamera.transform.position.x;

        foreach (BackgroundLayer layer in backgrounds)
        {
            if (layer.background == null)
                continue;

            SpriteRenderer spriteRenderer = layer.background.GetComponent<SpriteRenderer>();

            if (spriteRenderer == null)
                continue;

            layer.backgroundWidth = spriteRenderer.bounds.size.x;
        }
    }

    private void LateUpdate()
    {
        float cameraMoveX = mainCamera.transform.position.x - lastCameraX;

        foreach (BackgroundLayer layer in backgrounds)
        {
            if (layer.background == null || layer.backgroundWidth <= 0f)
                continue;

            MoveBackground(layer.background, cameraMoveX, layer.scrollRate);

            foreach (GameObject copy in layer.copies)
            {
                if (copy == null)
                    continue;

                MoveBackground(copy, cameraMoveX, layer.scrollRate);
            }

            CheckBackgroundLoop(layer);
        }

        lastCameraX = mainCamera.transform.position.x;
    }

    private void MoveBackground(GameObject background, float cameraMoveX, float scrollRate)
    {
        Vector3 pos = background.transform.position;
        pos.x += cameraMoveX * scrollRate;
        pos.y = mainCamera.transform.position.y;
        background.transform.position = pos;
    }

    private void CheckBackgroundLoop(BackgroundLayer layer)
    {
        float cameraLeft = mainCamera.transform.position.x
            - mainCamera.orthographicSize * mainCamera.aspect;

        float cameraRight = mainCamera.transform.position.x
            + mainCamera.orthographicSize * mainCamera.aspect;

        GameObject rightmost = layer.background;
        GameObject leftmost = layer.background;

        foreach (GameObject copy in layer.copies)
        {
            if (copy == null)
                continue;

            if (copy.transform.position.x > rightmost.transform.position.x)
                rightmost = copy;

            if (copy.transform.position.x < leftmost.transform.position.x)
                leftmost = copy;
        }

        SpriteRenderer rightSprite = rightmost.GetComponent<SpriteRenderer>();
        SpriteRenderer leftSprite = leftmost.GetComponent<SpriteRenderer>();

        if (rightSprite != null && rightSprite.bounds.max.x < cameraRight)
        {
            CreateCopy(layer, rightmost, layer.backgroundWidth);
        }

        if (leftSprite != null && leftSprite.bounds.min.x > cameraLeft)
        {
            CreateCopy(layer, leftmost, -layer.backgroundWidth);
        }
    }

    private void CreateCopy(BackgroundLayer layer, GameObject source, float offsetX)
    {
        GameObject copy = Instantiate(
            source,
            source.transform.position,
            source.transform.rotation,
            transform
        );

        Vector3 pos = copy.transform.position;
        pos.x += offsetX;
        pos.y = mainCamera.transform.position.y;
        copy.transform.position = pos;

        layer.copies.Add(copy);
    }
}*/
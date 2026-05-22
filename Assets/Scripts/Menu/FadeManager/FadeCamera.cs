using UnityEngine;

public class FadeCamera : MonoBehaviour
{
    public float FadeDuration = 3f;

    private float _alpha = 1f;
    private Texture2D _texture;
    private bool _done = true;
    private float _time;
    private bool _playerSpawned = false;

    [SerializeField] private PrefabPlacer prefabPlacer;

    void Awake()
    {
        if (prefabPlacer == null) prefabPlacer = FindObjectOfType<PrefabPlacer>();
    }

    void OnEnable()
    {
        if (prefabPlacer != null) prefabPlacer.OnPlayerSpawned += Reset;
    }

    void OnDisable()
    {
        if (prefabPlacer != null) prefabPlacer.OnPlayerSpawned -= Reset;
    }

    private void Reset()
    {
        _playerSpawned = true;
        StartFade();
    }

    private void StartFade()
    {
        _done = false;
        _time = 0f;
        _alpha = 1f;
    }

    public void OnGUI()
    {
        if (_done && _playerSpawned) return;
        if (_texture == null) _texture = new Texture2D(1, 1);

        if (!_playerSpawned)
        {
            _alpha = 1f; // black screen parce que sinn on voit le vide tnat que le player a pas spawn
        }
        else
        {
            _time += Time.deltaTime;
            _alpha = Mathf.Clamp01(1f - (_time / FadeDuration));
            if (_time >= FadeDuration) _done = true;
        }

        _texture.SetPixel(0, 0, new Color(0f, 0f, 0f, _alpha));
        _texture.Apply();

        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), _texture);
    }
}
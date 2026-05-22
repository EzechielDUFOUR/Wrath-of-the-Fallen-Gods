using UnityEngine;

public class FadeCamera : MonoBehaviour
{
    public float FadeDuration = 3f;

    private float _alpha = 1;
    private Texture2D _texture;
    private bool _done;
    private float _time;

    [SerializeField] private PrefabPlacer prefabPlacer;

    void OnEnable() {if(prefabPlacer != null) prefabPlacer.OnPlayerSpawned += Reset; }
    void OnDisable() {if(prefabPlacer != null) prefabPlacer.OnPlayerSpawned -= Reset; }

    public void Reset()
    {
        _done = false;
        _alpha = 1;
        _time = 0;
    }

    // [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    public void RedoFade()
    {
        Reset();
    }

    public void OnGUI()
    {
        if (_done) return;
        if (_texture == null) _texture = new Texture2D(1, 1);

        _time += Time.deltaTime;
        _alpha = Mathf.Clamp01(1f - (_time / FadeDuration));

        _texture.SetPixel(0, 0, new Color(0, 0, 0, _alpha));
        _texture.Apply();

        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), _texture);

        if (_time >= FadeDuration) _done = true;
    }
}
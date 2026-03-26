using UnityEngine;
using UnityEngine.UI;

public class UnscaledTimeShader : MonoBehaviour
{
    private UnityEngine.UI.MaskableGraphic _graphic;
    private Material _matInstance;
    private int _propId;
    private float _customTime;

    void Start()
    {
        _graphic = GetComponent<UnityEngine.UI.MaskableGraphic>();
        if (_graphic == null) { Debug.LogError("No Image or RawImage on " + name); return; }

        if (_graphic.material == null) { Debug.LogError("Graphic has no material"); return; }

        // Instancier le material pour ne pas modifier le shared material
        _matInstance = Instantiate(_graphic.material);
        _graphic.material = _matInstance;

        // Utiliser l'ID de la propriété (remplacez par la Reference copiée depuis ShaderGraph)
        _propId = Shader.PropertyToID("_UnscaledTime");
    }

    void Update()
    {
        if (_matInstance == null) return;
        _customTime += Time.unscaledDeltaTime;
        _matInstance.SetFloat(_propId, _customTime);
    }
}
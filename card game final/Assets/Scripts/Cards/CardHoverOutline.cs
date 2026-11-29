using UnityEngine;

public class CardHoverOutline : MonoBehaviour
{
    private Renderer _renderer;
    private Material _outlineMaterial;
    private Material[] _original;
    private bool _on;

    public void Init(Material outlineMaterial)
    {
        _outlineMaterial = outlineMaterial;
        _renderer = GetComponentInChildren<Renderer>();
        _original = _renderer.sharedMaterials;
    }

    void OnMouseEnter()
    { 
        bool canSelect = HumanTurnInput.Instance != null && HumanTurnInput.Instance.SelectionEnabled;
        SetOutline(canSelect);
    } 
    void OnMouseExit()  => SetOutline(false);
    void OnDisable()    => SetOutline(false);

    private void SetOutline(bool on)
    {
        if (_renderer == null || _outlineMaterial == null || on == _on) return;
        _on = on;

        if (!on)
        {
            _renderer.sharedMaterials = _original;
            return;
        }

        var mats = new Material[_original.Length + 1];
        _original.CopyTo(mats, 0);
        mats[mats.Length - 1] = _outlineMaterial;
        _renderer.sharedMaterials = mats;
    }
}
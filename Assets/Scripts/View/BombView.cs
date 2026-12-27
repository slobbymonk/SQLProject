using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.EventSystems;

public class BombView : MonoBehaviour, IPointerClickHandler
{
    public Bomb BombModel { get; private set; }

    [SerializeField] private MeshRenderer _renderer;
    [SerializeField] private Material _activeMaterial;
    private Material _defaultMaterial;

    public void Awake()
    {
        BombModel = new Bomb();

        Assert.IsNotNull(_renderer);
        Assert.IsNotNull(_activeMaterial);

        _defaultMaterial = _renderer.sharedMaterial;

        BombModel.ChangedActiveState += UpdateColour;
    }

    private void UpdateColour(object sender, EventArgs e)
    {
        if (BombModel._isActive)
            _renderer.material = _activeMaterial;
        else
            _renderer.material = _defaultMaterial;
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if(gameObject.name == this.gameObject.name)
        {
            BombModel.ToggleBombState();
        }
        //Debug.Log(BombModel.isActive);
    }
}

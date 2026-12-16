using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ExorcismCircle : MonoBehaviour, Interaction
{
    [Header("Requirements for Exorcism")]
    [SerializeField] Inventory PlayerInventory;
    [SerializeField] GameObject PossessedObject; // dps trocar para um prop random spawned no mapa
    [SerializeField] GhostHandler GhostHandler;
    [SerializeField] GhostSelectionBehaviour SelectionBehaviour;

    [Header("Interaction Data")]
    [SerializeField] private string Object_Text;
    [SerializeField] private float Hold_Duration;

    private string GhostType;
    private string SelectedGhostType;
    private string[] ExorcismItems;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GhostType = GhostHandler.GetGhost();


    }

    public void Interact()
    {
        SelectedGhostType = SelectionBehaviour.GetSelectedGhost();



    }

    public string GetText()
    {
        return Object_Text;
    }

    public float GetDuration()
    {
        return Hold_Duration;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

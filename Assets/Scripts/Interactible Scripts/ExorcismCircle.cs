using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.XR;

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
    private string[] NecessaryExorcismItems;

    private string SelectedGhostType;
    private string[] SelectedExorcismItems;

    private string ObjectName;

    private InteractUI InteractUI;
    private bool HasPossessedItem = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GhostType = GhostHandler.GetGhost();
        NecessaryExorcismItems = GhostHandler.GetExorcismItems();
        InteractUI = InteractUI.InteractionManager;
        ObjectName = PossessedObject.name;
    }
    
    public void Interact()
    {
        SelectedGhostType = SelectionBehaviour.GetSelectedGhost();

        if (PlayerInventory.GetInventory().Contains<string>(ObjectName))
        {

            Debug.Log("Needs " + NecessaryExorcismItems[0] + " and " + NecessaryExorcismItems[1]);

        } else
        {
            InteractUI.Warn("Find a possessed item first...");
        }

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

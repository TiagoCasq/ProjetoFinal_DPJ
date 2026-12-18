using UnityEngine;

public class GeneratorInteract : MonoBehaviour, Interaction
{
    [SerializeField] private float Hold_Duration = 0f;
    [SerializeField] private string Object_Text;
    [SerializeField] private Canvas FuelBarUI;
    [SerializeField] private float PlayerDistance;
    
    private InteractUI InteractionManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    
    public void Interact()
    {
        FuelBarUI.enabled = true;
        ;
    }
    public string GetText()
    {
        return Object_Text;
    }

    public float GetDuration()
    {
        return Hold_Duration;
    }
    public void Start()
    {
        InteractionManager = InteractUI.InteractionManager;
    }

    public void Update()
    {
        PlayerDistance = Vector3.Distance(GameObject.FindGameObjectWithTag("Player").transform.position, transform.position);

        if (PlayerDistance > 2f)
        {
            FuelBarUI.enabled = false;
        }
    }

}

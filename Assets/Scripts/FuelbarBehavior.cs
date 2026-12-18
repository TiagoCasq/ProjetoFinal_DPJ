using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEditor.PlayerSettings;

public class FuelbarBehavior : MonoBehaviour
{
    [SerializeField] private RectTransform FuelBar;
    [SerializeField] private Canvas FuelBarUI;

    public float BarFillSpeed = .5f;
    public float BarDrainSpeed = .5f;

    private float CurrentProgress = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (FuelBarUI.enabled == true )
        {

            if (Input.GetKey(KeyCode.Space))
            {
                CurrentProgress += BarFillSpeed * Time.deltaTime;
                CurrentProgress = Mathf.Clamp01(CurrentProgress);
                UpdateFillBar(CurrentProgress);
            }

        } else if (FuelBarUI.enabled == true || FuelBarUI.enabled == false)
        {
            CurrentProgress -= BarDrainSpeed * Time.deltaTime;
            CurrentProgress = Mathf.Clamp01(CurrentProgress);
            UpdateFillBar(CurrentProgress);

        }



    }


    private void OnMaxAmmount()
    {
        if (CurrentProgress == 1f)
        {
            FuelBarUI.enabled = false;
        }
    }

    private void UpdateFillBar(float progress)
    {

        if (FuelBar != null)
        {
            FuelBar.localScale = new Vector3(1f, progress, 1f);
        }

        OnMaxAmmount();
    }


}

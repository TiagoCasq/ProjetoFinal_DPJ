using UnityEngine;

[CreateAssetMenu(fileName = "NewGhost", menuName ="Ghost Attributes")]

public class GhostSO : ScriptableObject
{
    [SerializeField] private string[] Attributes = new string[4];
    [SerializeField] private string[] ExorcismItems = new string[2];
    public string[] GetAttributes()
    {
        return Attributes;
    }

    public string[] GetExorcismItems()
    {
        return ExorcismItems;
    }
}

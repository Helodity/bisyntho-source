using UnityEngine;

public abstract class PurchasableSO : ScriptableObject
{

    public string InternalName;

    [Header("Store Info")]
    public int UnlockCost;
    public string Name;
    public string Description;

    public abstract string GetInternalPackName();
}

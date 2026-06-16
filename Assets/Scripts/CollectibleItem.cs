using UnityEngine;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
public class CollectibleItem : MonoBehaviour
{
    public string itemName = "Wood";
    public int amount = 1;

    private void Start()
    {
        Collider itemCollider = GetComponent<Collider>();
        Rigidbody itemRigidbody = GetComponent<Rigidbody>();

        itemCollider.isTrigger = true;
        itemRigidbody.isKinematic = true;
        itemRigidbody.useGravity = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerInventory inventory = other.GetComponent<PlayerInventory>();

        if (inventory == null)
        {
            return;
        }

        inventory.AddItem(itemName, amount);
        Debug.Log("Collected item: " + itemName + " x" + amount);
        Destroy(gameObject);
    }
}

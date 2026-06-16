using UnityEngine;

[RequireComponent(typeof(Collider))]
public class QuestGiver : MonoBehaviour
{
    public string requiredItemName = "Wood";
    public int requiredAmount = 1;
    public string rewardMessage = "Quest completed! You helped the forest camp.";

    private bool questCompleted;

    private void Start()
    {
        Collider questCollider = GetComponent<Collider>();
        questCollider.isTrigger = true;

        Debug.Log("Quest started: Collect " + requiredAmount + " " + requiredItemName + " and bring it back.");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (questCompleted)
        {
            return;
        }

        PlayerInventory inventory = other.GetComponent<PlayerInventory>();

        if (inventory == null)
        {
            return;
        }

        if (inventory.HasItem(requiredItemName, requiredAmount))
        {
            inventory.RemoveItem(requiredItemName, requiredAmount);
            questCompleted = true;
            Debug.Log(rewardMessage);
        }
        else
        {
            Debug.Log("Quest: You still need " + requiredAmount + " " + requiredItemName + ".");
        }
    }
}

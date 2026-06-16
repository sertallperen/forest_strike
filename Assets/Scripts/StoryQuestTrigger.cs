using UnityEngine;

[RequireComponent(typeof(Collider))]
public class StoryQuestTrigger : MonoBehaviour
{
    public StoryQuestManager questManager;
    public string triggerId;

    private void Start()
    {
        Collider triggerCollider = GetComponent<Collider>();
        triggerCollider.isTrigger = true;

        if (questManager == null)
        {
            questManager = FindFirstObjectByType<StoryQuestManager>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (questManager == null || other.GetComponent<PlayerInventory>() == null)
        {
            return;
        }

        questManager.HandleTrigger(triggerId, other.GetComponent<PlayerInventory>());
    }
}

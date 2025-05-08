using UnityEngine;
using UnityEngine.EventSystems;

[DefaultExecutionOrder(-1000)] // Ensure this runs before anything else
public class EventSystemFixer : MonoBehaviour
{
    void Awake()
    {
        FixEventSystems();
    }

    void Start()
    {
        // Run again in Start in case any new EventSystems are created during Awake
        FixEventSystems();
    }

    private void FixEventSystems()
    {
        var eventSystems = FindObjectsOfType<EventSystem>();

        if (eventSystems.Length > 1)
        {
            Debug.LogWarning($"Found {eventSystems.Length} EventSystems - disabling duplicates");

            // Keep only the first one found (usually the one at the root level)
            var primarySystem = eventSystems[0];
            Debug.Log($"Keeping EventSystem on {primarySystem.gameObject.name} as primary");

            for (int i = 1; i < eventSystems.Length; i++)
            {
                Debug.LogWarning($"Disabling duplicate EventSystem on {eventSystems[i].gameObject.name}");
                eventSystems[i].enabled = false;
            }
        }
        else if (eventSystems.Length == 1)
        {
            Debug.Log($"Found single EventSystem on {eventSystems[0].gameObject.name}");
        }
        else
        {
            Debug.LogError("No EventSystem found in scene!");
        }
    }
}
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] InputActionAsset _inputActionsAsset;
    [SerializeField] float _interactRadius = 2.5f;

    InputAction _interactAction;
    static Chest[] _cachedChests;
    static Lever[] _cachedLevers;

    void Awake()
    {
        if (_inputActionsAsset != null)
        {
            InputActionMap playerMap = _inputActionsAsset.FindActionMap("Player", false);
            if (playerMap != null)
            {
                _interactAction = playerMap.FindAction("Interact", false);
            }
        }
    }

    void OnEnable()
    {
        _interactAction?.Enable();
        RefreshCaches();
    }

    void OnDisable() { _interactAction?.Disable(); }

    static void RefreshCaches()
    {
        _cachedChests = FindObjectsByType<Chest>();
        _cachedLevers = FindObjectsByType<Lever>();
    }

    void Update()
    {
        if (_interactAction == null || !_interactAction.WasPressedThisFrame()) return;
        if (_cachedChests == null || _cachedLevers == null) RefreshCaches();

        Vector2 playerPosition = transform.position;

        Lever closestLever = null;
        float closestLeverDist = _interactRadius;
        for (int i = 0; i < _cachedLevers.Length; i++)
        {
            Lever lever = _cachedLevers[i];
            if (lever == null || lever.IsActivated) continue;
            float d = Vector2.Distance(playerPosition, lever.transform.position);
            if (d < closestLeverDist) { closestLeverDist = d; closestLever = lever; }
        }

        Chest closestChest = null;
        float closestChestDist = _interactRadius;
        for (int i = 0; i < _cachedChests.Length; i++)
        {
            Chest chest = _cachedChests[i];
            if (chest == null || chest.IsOpened()) continue;
            float d = Vector2.Distance(playerPosition, chest.transform.position);
            if (d < closestChestDist) { closestChestDist = d; closestChest = chest; }
        }

        if (closestLever != null && (closestChest == null || closestLeverDist <= closestChestDist))
        {
            closestLever.Use();
            return;
        }

        if (closestChest != null) closestChest.Open();
    }
}

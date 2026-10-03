using TMPro;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Updates the placement hint and exposes a scene-wiring-friendly reset event.
/// It does not know about AR Foundation, raycasts, or spawned objects.
/// </summary>
public sealed class ARUIController : MonoBehaviour
{
    [SerializeField] private TMP_Text hintText;
    [SerializeField] private UnityEvent onResetRequested = new UnityEvent();

    public PlacementState CurrentState { get; private set; } = PlacementState.Scanning;

    private void Start()
    {
        SetState(CurrentState);
    }

    public void SetState(PlacementState state)
    {
        CurrentState = state;

        if (hintText == null)
        {
            Debug.LogWarning($"{nameof(ARUIController)} requires a hint text reference.", this);
            return;
        }

        hintText.text = PlacementLogic.HintFor(state);
    }

    /// <summary>
    /// Called by the Reset button. Placement code should subscribe to the
    /// UnityEvent and destroy its current object in the listener.
    /// </summary>
    public void RequestReset()
    {
        onResetRequested.Invoke();
        SetState(PlacementState.ReadyToPlace);
    }
}

using System;
using UnityEngine;

[RequireComponent(typeof(FloorplanDetails))]
public class RoomSelectionGroup : MonoBehaviour
{
    #region Static
    private static RoomSelectionGroup selected;
    private static Action<RoomSelectionGroup> onSelect;
    #endregion

    [SerializeField] private GameObject selection;
    
    private FloorplanDetails floorplanDetails;

    private void Awake()
    {
        floorplanDetails = GetComponent<FloorplanDetails>();
        floorplanDetails.onPickedFloorplan += Select;
        onSelect += Deselect;
        Deselect(null);
    }

    private void Select(Room room)
    {
        selected = this;
        selection.SetActive(true);
        onSelect?.Invoke(this);
    }

    private void Deselect(RoomSelectionGroup group)
    {
        if (selected == this) return;
        selection.SetActive(false);
    }
}

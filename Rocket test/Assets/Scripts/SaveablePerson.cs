using UnityEngine;

public class SaveablePerson : MonoBehaviour
{
    private void OnDestroy()
    {
        SavedProgress savedProgress = GetComponentInChildren<SavedProgress>();
        if (savedProgress.IsSaved)
        {
            GameManager.Instance.CurrentSavedCount++;
        }
    }
}


using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : Interactable
{
    [Header("Level Settings")]
    [SerializeField] private string nextSceneName;

    [SerializeField, Range(1, 2)]
    private int requiredPartId = 1;

    private bool isLoading = false;

    public override void Interact()
    {
        if (isLoading) return;

        // Check collected generator parts
        for (int i = 1; i <= requiredPartId; i++)
        {
            if (!GameProgress.HasPart(i))
            {
                Debug.Log(
                    $"Missing generator part: {i}"
                );
                return;
            }
        }

        // Check next scene
        if (string.IsNullOrWhiteSpace(nextSceneName) ||
            !Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            Debug.LogError(
                $"Scene not found: {nextSceneName}"
            );
            return;
        }

        isLoading = true;

        SceneManager.LoadScene(nextSceneName);
    }
}

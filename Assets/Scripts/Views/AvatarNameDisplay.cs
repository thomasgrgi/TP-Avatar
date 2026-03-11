using UnityEngine;
using TMPro; // Requis pour TextMeshPro

public class AvatarNameDisplay : MonoBehaviour
{
    [Header("References")]
    public AvatarSelectionManager selectionManager;
    
    [Tooltip("Le composant TextMeshPro (UI ou 3D) qui affichera le nom")]
    public TMP_Text avatarNameText;

    void OnEnable()
    {
        // S'abonner à l'événement quand cet objet est activé
        if (selectionManager != null)
        {
            selectionManager.OnAvatarChanged += UpdateAvatarNameText;
        }
    }

    void OnDisable()
    {
        // Se désabonner quand cet objet est désactivé
        if (selectionManager != null)
        {
            selectionManager.OnAvatarChanged -= UpdateAvatarNameText;
        }
    }

    private void UpdateAvatarNameText(string newName)
    {
        if (avatarNameText != null)
        {
            avatarNameText.text = "Avatar : " + newName;
        }
    }
}
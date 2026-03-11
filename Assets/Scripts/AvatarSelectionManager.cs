using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class AvatarSelectionManager : MonoBehaviour
{
    [Header("Input Configuration")]
    [Tooltip("L'action du contrôleur VR pour passer à l'avatar suivant (ex: Bouton Primaire)")]
    public InputActionProperty switchAvatarAction;

    [Header("Avatars List")]
    [Tooltip("Glissez ici tous les GameObjects des avatars depuis la scène")]
    public List<GameObject> avatars = new List<GameObject>();

    private int currentAvatarIndex = 0;

    // Événement déclenché à chaque changement d'avatar, transmettant le nom du nouvel avatar
    public event Action<string> OnAvatarChanged;

    void Start()
    {
        // S'abonner à l'événement du bouton VR
        switchAvatarAction.action.performed += ctx => PerformSwitchAvatar();

        // Initialisation : on désactive tout sauf le premier
        InitializeAvatars();
    }

    private void OnDestroy()
    {
        // Toujours se désabonner pour éviter les fuites de mémoire lors du changement de scène
        switchAvatarAction.action.performed -= ctx => PerformSwitchAvatar();
    }

    private void InitializeAvatars()
    {
        if (avatars == null || avatars.Count == 0)
        {
            Debug.LogWarning("AvatarSelectionManager: Aucun avatar dans la liste !");
            return;
        }

        for (int i = 0; i < avatars.Count; i++)
        {
            if (avatars[i] != null)
            {
                avatars[i].SetActive(i == currentAvatarIndex);
            }
        }
        
        NotifyAvatarChanged();
    }

    private void PerformSwitchAvatar()
    {
        if (avatars == null || avatars.Count == 0) return;

        // Désactiver l'avatar actuel
        if (avatars[currentAvatarIndex] != null)
        {
            avatars[currentAvatarIndex].SetActive(false);
        }

        // Passer au suivant (avec un modulo pour revenir à zéro à la fin de la liste)
        currentAvatarIndex = (currentAvatarIndex + 1) % avatars.Count;

        // Activer le nouvel avatar
        if (avatars[currentAvatarIndex] != null)
        {
            avatars[currentAvatarIndex].SetActive(true);
        }

        NotifyAvatarChanged();
    }

    private void NotifyAvatarChanged()
    {
        if (avatars != null && avatars.Count > 0 && avatars[currentAvatarIndex] != null)
        {
            OnAvatarChanged?.Invoke(avatars[currentAvatarIndex].name);
        }
    }
}
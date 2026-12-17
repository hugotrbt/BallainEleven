using UnityEngine;

public class QuitGame : MonoBehaviour
{
    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   // dans l'éditeur : arrête le Play
#else
        Application.Quit();                                 // dans le jeu compilé : ferme l'application
#endif
    }
}
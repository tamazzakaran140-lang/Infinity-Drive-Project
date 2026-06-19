using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public GameObject exitPanel;
    public ExitPopupAnimator exitPopupAnimator;

    public void OpenExitConfirm()
    {
        exitPanel.SetActive(true);
    }

    public void ConfirmExit()
    {
        Debug.Log("Нажали выход");

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

    public void CancelExit()
    {
        if (exitPopupAnimator != null)
            exitPopupAnimator.HidePopup();
        else
            exitPanel.SetActive(false);
    }
}
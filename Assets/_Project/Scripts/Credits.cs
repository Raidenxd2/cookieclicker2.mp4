using UnityEngine;
using TMPro;

public class Credits : MonoBehaviour
{
    [SerializeField] private TMP_Text DownloadedText;

    [SerializeField] private TextAsset CreditsText;

    public void ShowCredits()
    {
        DownloadedText.text = CreditsText.text;
    }

    public void ShowLicenses()
    {
        OpenURLManager.instance.OpenURL("https://raidenxd2.github.io/CC2-Licenses");
    }
}
using TMPro;
using UnityEngine;

public class AmmoUI : MonoBehaviour
{
    [SerializeField] ReloadManager reloadManager;
    [SerializeField] GameObject ammoUIPanel;
    [SerializeField] TextMeshProUGUI ammoUI;
    [SerializeField] TextMeshProUGUI magazineUI;

    private void OnEnable()
    {
        reloadManager.OnAmmoCountChanged += SetAmmoUI;
        reloadManager.OnMagazineCountChanged += SetMagazineUI;
        GameManager.OnChallengeCompletedSuccesfully += SetAmmoUIEnding;
    }
    private void OnDisable()
    {
        reloadManager.OnAmmoCountChanged -= SetAmmoUI;
        reloadManager.OnMagazineCountChanged -= SetMagazineUI;
        GameManager.OnChallengeCompletedSuccesfully -= SetAmmoUIEnding;
    }
    private void Start()
    {
        ammoUIPanel.SetActive(true);
    }

    void SetAmmoUI(int value)
    {
        ammoUI.text = value.ToString("00");
    }
    void SetAmmoUIEnding(bool value)
    {
        ammoUIPanel.SetActive(false);
    }

    void SetMagazineUI(int value)
    {
        magazineUI.text = value.ToString();
    }

}

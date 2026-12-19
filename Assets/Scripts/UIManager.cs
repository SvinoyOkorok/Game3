using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private PlayerShooting playerShooting;
    [SerializeField] private TMP_Text ammoText;
    [SerializeField] private Image reloadImage;
    private bool isFillingImage;

    private void Update()
    {
        if(isFillingImage)
        {
            reloadImage.fillAmount = playerShooting.ReloadProgress;
        }
    }

    private void OnEnable()
    {
        playerShooting.OnAmmoChanged += ChangeAmountAmmo;
        playerShooting.OnReloadStateChanged += ShowReloadUI;
    }

    private void OnDisable()
    {
        playerShooting.OnAmmoChanged -= ChangeAmountAmmo;
        playerShooting.OnReloadStateChanged -= ShowReloadUI;
    }

    private void ChangeAmountAmmo(int current, int max)
    {
        ammoText.text = $"{current}/{max}";
    }

    private void ShowReloadUI(bool isReload)
    {
        reloadImage.gameObject.SetActive(isReload);
        isFillingImage = isReload;
    }
}

using TMPro;
using UnityEngine;

public class MagazineUI : MonoBehaviour
{
    [SerializeField] private PlayerReferences _pRef;
    
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI _AmmoText;
    

    void Update()
    {
        float ammo = _pRef.Magazine.CurrentAmmo;

        _AmmoText.text = $"{FormatNumber(ammo)} / {FormatNumber(_pRef.Magazine.MaxAmmo)}";
    }
    
    private string FormatNumber(float f)
    {
        return $"{(int)f:00}";
    }
    
}

using UnityEngine;

public class Magazine : MonoBehaviour
{
    [SerializeField] private PlayerReferences _pRef;
    
    [Header("Magazine Settings")]
    [SerializeField] private float _maxAmmo;
    [SerializeField] private float _currentAmmo;
    
    bool _canFire = true;
    
    public bool CanFire => _canFire;
    public float CurrentAmmo => _currentAmmo;
    public float MaxAmmo => _maxAmmo;
    
    void  Start()
    {
        _currentAmmo = _maxAmmo;

        _pRef.PlayerInput.OnAttack += HandleAttack;
        _pRef.PlayerInput.OnReload += HandleReload;
    }

    void OnDestroy()
    {
        _pRef.PlayerInput.OnAttack -= HandleAttack;
        _pRef.PlayerInput.OnReload -= HandleReload;
    }

    void HandleAttack()
    {
        _currentAmmo -= 1;

        if (_currentAmmo < 1)
        {
            _currentAmmo = 0;
            _canFire = false;
        }
        
    }

    async void HandleReload()
    {
        _pRef.PlayerInput.DisableFire();
        
        await Awaitable.WaitForSecondsAsync(3.335f);
        _currentAmmo = _maxAmmo;
        _canFire = true;
        
        _pRef.PlayerInput.EnableFire();
    }
    
    

    
}

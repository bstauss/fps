using System;
using TMPro;
using UnityEngine;

public class WeaponSystem : MonoBehaviour
{
    [SerializeField] private PlayerReferences _pRef;
    [SerializeField] LayerMask mask;
    
    [Header("Audio")]
    [SerializeField] private AudioClip _fire;
    [SerializeField] private AudioClip _fireNoAmmo;
    [SerializeField] private AudioClip _reload;
    
    [Header("Particles")]
    [SerializeField] private GameObject _fireParticle;
    
    [Header("Prefabs")]
    [SerializeField] private GameObject _bulletPrefab;
    
    [Header("References")]
    [SerializeField] private GameObject _firePoint;

    

    

    private void Start()
    {
        _fireParticle.SetActive(false);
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
        if (_pRef.Magazine.CanFire) Fire();
        else FireNoAmmo();
    }

    private void FireNoAmmo()
    {
        AudioSource.PlayClipAtPoint(_fireNoAmmo, transform.position);
    }

    async private void Fire()
    {
        AudioSource.PlayClipAtPoint(_fire, transform.position);
        
        _fireParticle.SetActive(true);
        GenerateBullet();
        
        await Awaitable.WaitForSecondsAsync(0.01f);
        
        _fireParticle.SetActive(false);
    }

    void GenerateBullet()
    {
        // GameObject bullet = Instantiate(_bulletPrefab, _firePoint.transform.position, _firePoint.transform.rotation);
        
        // Debug.Log($"fire point : {_firePoint.transform.position}{_firePoint.transform.rotation}");
        // Debug.Log($"bullet : {bullet.transform.position}{bullet.transform.rotation}");
        
        //Determine the rotation that we want to shoot our projectile in.
        
        Quaternion rotation = Quaternion.LookRotation(_pRef.Camera.transform.forward * 1000.0f - _firePoint.transform.position);
            
        //If there's something blocking, then we can aim directly at that thing, which will result in more accurate shooting.
        if (Physics.Raycast(new Ray(_pRef.Camera.transform.position, _pRef.Camera.transform.forward),
                out RaycastHit hit, 500f, mask))
            rotation = Quaternion.LookRotation(hit.point - _firePoint.transform.position);
                
        //Spawn projectile from the projectile spawn point.
        Vector3 pos = _firePoint.transform.position; //_firePoint.transform.position + new Vector3(0, 0.915f, 0);
        
        GameObject projectile = Instantiate(_bulletPrefab, pos, rotation);
        //Add velocity to the projectile.
        projectile.GetComponent<Rigidbody>().linearVelocity = projectile.transform.forward * 400f;
    }

    void HandleReload()
    {
        Debug.Log("Reload");
        AudioSource.PlayClipAtPoint(_reload, transform.position);
    }
}

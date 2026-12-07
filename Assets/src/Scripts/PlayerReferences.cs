using UnityEngine;

public class PlayerReferences : MonoBehaviour
{
    [SerializeField] private PlayerInput _palyerInput;

    [SerializeField] private GameObject _playerRoot;
    
    [SerializeField] private Camera _camera;

    [SerializeField] private Rigidbody _rigidbody;

    [SerializeField] private PlayerCameraManager _playerCameraManager;

    [SerializeField] private Magazine _magazine;
    
    
    
    
    
    
    
    public PlayerInput PlayerInput => _palyerInput;
    public GameObject PlayerRoot => _playerRoot;
    
    public Camera Camera => _camera;
    
    public Rigidbody Rigidbody => _rigidbody;
    
    public PlayerCameraManager PlayerCameraManager => _playerCameraManager;
    
    public Magazine Magazine => _magazine;
}

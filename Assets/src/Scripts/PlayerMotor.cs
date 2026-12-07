using Unity.VisualScripting;
using UnityEngine;

public class PlayerMotor : MonoBehaviour
{
    [SerializeField] private PlayerReferences _pRef;
    
    [Header("Settings")]
    [SerializeField] private float _moveSpeed;

    [SerializeField] private float _sprintMultiplier;
    [SerializeField] private float _lookSpeed;
    [Space]
    [SerializeField] private float _FOV;

    [SerializeField] private float _FOVAdder;
    [SerializeField] private float _jumpForce;
    
    
    
    
    float _cameraPitch;
    float _cameraYawOffset;
    bool _isSprinting;

    private bool _isGrounded;
    

    
    
    [Header("Debug")]
    [SerializeField] Vector3 _moveDirection;
    [SerializeField] Vector2 _lookDirection;


    void Awake()
    {
        _moveDirection = Vector3.zero;
        _sprintMultiplier = 1f;
        _isSprinting = false;
    }

    private void Start()
    {
        _pRef.PlayerInput.OnMove += HandleMove;
        _pRef.PlayerInput.OnLook += HandleLook;
        _pRef.PlayerInput.OnJump += HandleJump;
        _pRef.PlayerInput.OnSprint += handleSprint;
        
        _cameraPitch = Mathf.DeltaAngle(0f, _pRef.Camera.transform.eulerAngles.x);
        _cameraYawOffset = Mathf.DeltaAngle(
            _pRef.PlayerRoot.transform.eulerAngles.y,
            _pRef.Camera.transform.eulerAngles.y
        );
    }

    void OnDestroy()
    {
        _pRef.PlayerInput.OnMove -= HandleMove;
        _pRef.PlayerInput.OnLook -= HandleLook;
        _pRef.PlayerInput.OnJump -= HandleJump;
        _pRef.PlayerInput.OnSprint -= handleSprint;
    }

    void Update()
    {
        // movement
        _pRef.PlayerRoot.transform.Translate(_moveDirection * (_moveSpeed * _sprintMultiplier * Time.deltaTime));
        
        Vector2 lookDelta = _lookDirection;
        _lookDirection = Vector2.zero;

         _pRef.PlayerRoot.transform.Rotate(
             Vector3.up,
             lookDelta.x * 0.1f * _lookSpeed,
             Space.World
         );

        _cameraPitch = Mathf.Clamp(
            _cameraPitch - lookDelta.y * 0.1f * _lookSpeed,
            -59f,
            59f
        );
        
        _pRef.Camera.transform.rotation = Quaternion.Euler(
            _cameraPitch,
            _pRef.PlayerRoot.transform.eulerAngles.y + _cameraYawOffset,
            0f
        );
        
        
        // change FOV if sprinting
        FOVChanger();
        
        _isGrounded = Physics.Raycast(_pRef.PlayerRoot.transform.position, Vector3.down, 1.01f);
    }


    async void FOVChanger()
    {
        if (_isSprinting)
        {
            while (_pRef.Camera.fieldOfView < _FOV + _FOVAdder)
            {
                _pRef.Camera.fieldOfView += 5f * Time.deltaTime;
                await Awaitable.NextFrameAsync();
            }
        }
        else 
        {
            while (_pRef.Camera.fieldOfView > _FOV)
            {
                _pRef.Camera.fieldOfView -= 5f * Time.deltaTime;
                await Awaitable.NextFrameAsync();
            }
        }
    }


    void handleSprint(bool sprint)
    {
        _isSprinting = sprint;

        if (sprint)
            _sprintMultiplier = 1.5f;
        else
            _sprintMultiplier = 1f;
    }
    

    void HandleMove(Vector2 ctx)
    {
        if (ctx == Vector2.zero)
            _moveDirection = Vector3.zero;
        else
            _moveDirection = new Vector3(ctx.x, 0, ctx.y);
    }

    void HandleLook(Vector2 ctx)
    {
        _lookDirection = ctx;
    }

    void HandleJump()
    {
        if (!_isGrounded) return;
        Jump();
    }

    async void Jump()
    {
        _pRef.PlayerCameraManager.UnlockCamera();
        
        float offset = 0.01f;
        _pRef.Camera.transform.Translate(Vector3.down * offset);
        await Awaitable.WaitForSecondsAsync(0.1f);  
        _pRef.Camera.transform.Translate(Vector3.up * offset);
        
        _pRef.PlayerCameraManager.LockCamera();
        
        _pRef.Rigidbody.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
        
        while ( !_isGrounded ) await Awaitable.NextFrameAsync();
        
        _pRef.PlayerCameraManager.UnlockCamera();
        
        _pRef.Camera.transform.Translate(Vector3.down * offset);
        await Awaitable.WaitForSecondsAsync(0.1f);  
        _pRef.Camera.transform.Translate(Vector3.up * offset);
        
        _pRef.PlayerCameraManager.LockCamera();
    }
}

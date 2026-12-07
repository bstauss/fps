using UnityEngine;
using UnityEngine.Animations;

public class PlayerCameraManager : MonoBehaviour
{
    [SerializeField] private PlayerReferences _pRef;


    public void LockCamera()
    {
        ParentConstraint p = _pRef.Camera.gameObject.GetComponent<ParentConstraint>();
        
        p.translationAxis = Axis.Z | Axis.X | Axis.Y;
        
    }
    
    public void UnlockCamera()
    {
        ParentConstraint p = _pRef.Camera.gameObject.GetComponent<ParentConstraint>();
        
        p.translationAxis = Axis.Z | Axis.X;
        
    }
}

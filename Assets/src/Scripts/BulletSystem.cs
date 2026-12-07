using UnityEngine;

public class BulletSystem : MonoBehaviour
{

    void OnCollisionEnter(Collision collision)
    {
        GameObject obj = collision.gameObject;
        
        Debug.Log(obj.name);
        
        Debug.Log(obj.tag);


        if (obj.CompareTag("Target"))
        {
            Target target = obj.GetComponent<Target>();
            if (target == null) return;
            
            target.Hit();
            
            

            Destroy(gameObject);
        }
    }
}

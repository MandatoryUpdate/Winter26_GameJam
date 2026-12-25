using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputs : MonoBehaviour
{
    private Camera _mainCamera;
    [SerializeField] int playerDamage;


    private void Awake()
    {
        _mainCamera = Camera.main;
        if (playerDamage <= 0)
        {
            playerDamage = 10;
        }
    }

    public void OnClick(InputAction.CallbackContext context)
    {
        //Checks to see if the proper Input Action was called. If not, the method closes
        if (!context.started) return;
        
        //Create a Ray based off the mouse position and check to see if it overlaps/interacts with a Physics2D Collider
        var rayHit = Physics2D.GetRayIntersection(_mainCamera.ScreenPointToRay(pos: (Vector3)Mouse.current.position.ReadValue()));
        
        //Check to see if there was an output, if not, the method closes
        if (!rayHit.collider) return;

        //Check to see if the referenced object has the Base_Object_Health component
        var referencedObjectHealth = rayHit.collider.gameObject.GetComponent<Base_Object_System>();
        
        if (referencedObjectHealth != null)
        {
            referencedObjectHealth.takeDamage(playerDamage);
        }
    }
}

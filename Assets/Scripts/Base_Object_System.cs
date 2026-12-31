using UnityEngine;

public class Base_Object_System: MonoBehaviour
{
    private int health;
    private int fallBackHealth = 100;
    private bool canInteract;
    private int pointsGiven;
    private float lifetime;
    public Sprite icon;
    public AudioSource deathSound;

    private void Awake()
    {
        //Fallback in the chance that health isn't assigned
        if (health <= 0)
        {
            health = fallBackHealth;
        }

        //fallback in the chance that the interactable object doesn't have a TTK
        lifetime = 1;
        canInteract = false;
        pointsGiven = (int)Mathf.Ceil((Random.Range(100, 1000)/10));
        
        if(icon)
        {
            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            spriteRenderer.sprite = icon;
        }

    }

    //Just a method that takes in the amount of damage the Object has taken, assigning it.
    public void takeDamage(int damageTaken)
    {
        setHealth(Mathf.Clamp(health - damageTaken, 0, health));

    }

    //Bunch of set and get methods that assign extraneous values into the Object's variables.
    public int returnPoints()
    {
        return pointsGiven;
    }

    public void setTimeAmount(float value)
    {
        lifetime = value;
    }
    public float checkTimeLeft()
    {
        return lifetime;
    }

    public void setHealth(int value)
    {
        health = value;
    }

    public int getHealth()
    {
        return health;
    }

    public bool InteractionStatus()
    {
        return canInteract;
    }
    public void SetInteract(bool value)
    {
        canInteract = value;
    }

    public AudioSource returnAudio()
    {
        return deathSound;
    }

}

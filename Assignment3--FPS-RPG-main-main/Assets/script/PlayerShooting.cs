using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    public Gun gun;
    private bool isHoldingShoot = false;

    void onShoot()
    {
        isHoldingShoot = true;
    }

    void onShootRelease()
    {
        isHoldingShoot = false;
    }

    void onReload()
    {
        if(gun != null) 
        {
            gun.TryReload();
        }
    }

    void Update()
    {
        if (isHoldingShoot && gun != null)
        {
            gun.Shoot();
        }
    }
}

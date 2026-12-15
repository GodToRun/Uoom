using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunItem : Item
{
    public Gun gun;
    public override void OnActive()
    {
        controller.currentGun = gun;
        controller.gunImg.texture = controller.getGunTexture();
    }
}

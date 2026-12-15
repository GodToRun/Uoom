using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArmorItem : Item
{
    public override void OnActive()
    {
        controller.hp += 20;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoR2
{
    public class HitBoxGroup : MonoBehaviour
    {
        // Token: 0x04006CCD RID: 27853
        [Tooltip("The name of this hitbox group.")]
        public string groupName;

        // Token: 0x04006CCE RID: 27854
        [Tooltip("The hitbox objects in this group.")]
        public HitBox[] hitBoxes;
    }
}
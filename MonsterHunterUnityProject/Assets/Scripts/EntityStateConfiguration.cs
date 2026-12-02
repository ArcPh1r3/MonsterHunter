using HG;
using HG.GeneralSerializer;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using UnityEngine;

namespace RoR2
{
    // Token: 0x02000BBD RID: 3005
    [CreateAssetMenu(menuName = "RoR2/EntityStateConfiguration")]
    public class EntityStateConfiguration : ScriptableObject
    {
        // Token: 0x04004FD8 RID: 20440
        public SerializableSystemType targetType;
        // Token: 0x04004FD9 RID: 20441
        public SerializedFieldCollection serializedFieldsCollection;
    }
}

namespace HG.GeneralSerializer
{
    // Token: 0x0200001D RID: 29
    [Serializable]
    public struct SerializedField
    {
        // Token: 0x0400002A RID: 42
        public string fieldName;

        // Token: 0x0400002B RID: 43
        public SerializedValue fieldValue;
    }
    // Token: 0x0200001E RID: 30
    [Serializable]
    public struct SerializedFieldCollection
    {
        // Token: 0x0400002C RID: 44
        public SerializedField[] serializedFields;
    }
    // Token: 0x0200001F RID: 31
    [Serializable]
    public struct SerializedValue
    {
        // Token: 0x0400002D RID: 45
        public string stringValue;

        // Token: 0x0400002E RID: 46
        public UnityEngine.Object objectValue;
    }
}

namespace HG
{
    // Token: 0x02000011 RID: 17
    [Serializable]
    public struct SerializableSystemType
    {
        // Token: 0x0400001E RID: 30
        [SerializeField]
        private string assemblyQualifiedName;
    }
}

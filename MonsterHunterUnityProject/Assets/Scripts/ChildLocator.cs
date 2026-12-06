using UnityEngine;
using System;

public class ChildLocator : MonoBehaviour
{
	[Serializable]
	public struct NameTransformPair
	{
		public string name;
		public Transform transform;
	}

	[SerializeField]
	private NameTransformPair[] transformPairs;

	public NameTransformPair[] TransformPairs { 
		get => transformPairs;
		set => transformPairs = value;
	}

	void OnValidate()
	{
		for (int i = 0; i < transformPairs.Length; i++)
		{
			if (transformPairs[i].transform != null && string.IsNullOrEmpty(transformPairs[i].name))
			{

#if UNITY_EDITOR
        UnityEditor.Undo.RecordObject(this, "tran");
#endif
                transformPairs[i].name = transformPairs[i].transform.name;
			}
		}
	}
}

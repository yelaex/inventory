using System.Collections.Generic;
using UnityEngine;

namespace Core
{
	static public class TransformEx
	{
		public static Transform Clear(this Transform transform, Transform[] except = null)
		{
			foreach (Transform child in transform)
			{
				if (except != null && System.Array.IndexOf(except, child) > -1)
					continue;
				GameObject.Destroy(child.gameObject);
			}
			return transform;
		}

		public static Transform Clear(this Transform transform, Transform except)
		{
			return TransformEx.Clear(transform, new Transform[] { except });
		}

		public static Transform[] FindAll(this Transform transform, string name)
		{
			List<Transform> res = new List<Transform>();
			if(transform.childCount > 0)
			{
				for(int i = 0; i < transform.childCount; i++)
				{
					if(transform.GetChild(i).name.Equals(name))
					{
						res.Add(transform.GetChild(i));
					}
					if(transform.GetChild(i).childCount > 0)
					{
						Transform[] fromChild = transform.GetChild(i).FindAll(name);
						if(fromChild.Length > 0)
						{
							res.AddRange(fromChild);
						}
					}
				}
			}
			
			return res.ToArray();
		}

		
	}
}


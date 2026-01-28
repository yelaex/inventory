using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Scripting;

namespace Core
{
	[Preserve]
	public class AUtils
	{
		public static readonly Vector2Int NegativeInfinity = new Vector2Int(int.MinValue, int.MinValue);
		public static readonly Vector2Int PositiveInfinity = new Vector2Int(int.MaxValue, int.MaxValue);

		public static bool IsNegativeInfinity(Vector2Int checkVec)
		{
			return checkVec == NegativeInfinity;
		}

		public static readonly Color EmptyColor = new Color(0, 0, 0, 0);

		public static Vector3 RotatePointAroundPivot(Vector3 point, Vector3 pivot, float angles)
		{
			Vector3 dir = point - pivot; // get point direction relative to pivot
			dir = Quaternion.Euler(0, 0, angles) * dir; // rotate it
			point = dir + pivot; // calculate rotated point
			return point; // return it
		}

		public static ParticleSystem.MinMaxGradient SetColorAlpha(ParticleSystem.MinMaxGradient origin, float alpha)
		{
			switch(origin.mode)
			{
				case ParticleSystemGradientMode.Color:
					origin.color = SetColorAlpha(origin.color, alpha);
					break;
				case ParticleSystemGradientMode.Gradient:
					for(int i = 0; i < origin.gradient.alphaKeys.Length; i++)
					{
						origin.gradient.alphaKeys[i].alpha *= alpha;
					}
					break;
				default:
					Debug.Log($"TODO: Make all possible ParticleSystemGradientMode here!!!");
					break;
			}
			return origin;
		}

		public static Color SetColorAlpha(Color origin, float alpha)
		{
			return new Color(origin.r, origin.g, origin.b, alpha);
		}

		public static string CapitalSpaces(string phrase)
		{
			var words =
				Regex.Matches(phrase, @"([A-Z][a-z]+)")
					.Cast<Match>()
					.Select(m => m.Value);

			return string.Join(" ", words);
		}

		public static T GetNearestTo<T>(Vector3 observer)
			where T : MonoBehaviour
		{
			T[] allCheckers = GameObject.FindObjectsOfType<T>();
			if(allCheckers.Length == 0)
			{
				Debug.Log($"There are no objects with type {typeof(T)} on stage !!!");
			}
			T res = null;
			float minDist = float.MaxValue;
			for(int i = 0; i < allCheckers.Length; i++)
			{
				float dist = (allCheckers[i].transform.position - observer).sqrMagnitude;
				if(dist < minDist)
				{
					res = allCheckers[i];
					minDist = dist;
				}
			}
			return res;
		}



		public static T LoadFromPrefs<T>(string saveKey, T defValue = default)
		{
			string strData = PlayerPrefs.GetString(saveKey);
			if(!string.IsNullOrEmpty(strData))
			{
				T loaded = JsonUtility.FromJson<T>(strData);
				return loaded;
			}
			return defValue;
		}

		static public void Quit()
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				using (AndroidJavaClass javaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
				using (AndroidJavaObject javaActivity = javaClass.GetStatic<AndroidJavaObject>("currentActivity"))
				{
					javaActivity.Call<bool>("moveTaskToBack", true);
					javaActivity.Call("finish");

				}
			}
			else
			{
				Application.Quit();
			}
		}

		public static void Shuffle<TKey, TVal>(Dictionary<TKey, TVal> dict)
		{
			System.Random rand = new System.Random();
			dict = dict.OrderBy(x => rand.Next())
			  .ToDictionary(item => item.Key, item => item.Value);
		}

		public static void Shuffle<T>(List<T> list)
		{
			T[] array = list.ToArray();
			Shuffle(array);
			list.Clear();
			list.AddRange(array);
		}

		public static void Shuffle<T>(T[] array)
		{
			System.Random rng = new System.Random();
			int n = array.Length;
			while (n > 1)
			{
				int k = rng.Next(n--);
				T temp = array[n];
				array[n] = array[k];
				array[k] = temp;
			}
		}

		static private void _fillInComponentData<T>(T origin, T destination) where T : UnityEngine.Component
		{
			System.Type type = origin.GetType();
			
			BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Default | BindingFlags.DeclaredOnly;
			PropertyInfo[] pinfos = type.GetProperties(flags);
			FieldInfo[] fields = type.GetFields(flags);

			foreach (PropertyInfo pinfo in pinfos)
			{
				if (pinfo.CanWrite)
				{
					try
					{
						pinfo.SetValue(destination, pinfo.GetValue(origin, null), null);
					}
					catch { } // In case of NotImplementedException being thrown. For some reason specifying that exception didn't seem to catch it, so I didn't catch anything specific.
				}
			}
			foreach (FieldInfo field in fields)
			{
				field.SetValue(destination, field.GetValue(origin));
			}
		}

		static public T CopyComponent<T>(T origin, GameObject destination) where T : UnityEngine.Component
        {
            T copy = destination.AddComponent<T>();
			_fillInComponentData(origin, copy);
			return copy;
		}

		static public T CopyComponent<T>(T origin, T destination) where T : UnityEngine.Component
		{
			_fillInComponentData(origin, destination);
			return destination;
		}

		static public T[] EnumToArray<T>(T exclude)
		{
			return EnumToArray<T>(new T[] { exclude });
		}

		static public T[] EnumToArray<T>(T[] exclude = null)
		{
			T[] res = (T[])(Enum.GetValues(typeof(T)));
			if(exclude != null)
			{
				List<T> resList = new List<T>(res);
				for(int i = 0; i < exclude.Length; i++)
				{
					resList.Remove(exclude[i]);
				}
				res = resList.ToArray();
			}
			return res;
		}

		static public T[] ArrayUnshift<T>(T[] origin, T element)
		{
			if (origin == null)
			{
				origin = new T[] { element };
			}
			else
			{
				List<T> originList = new List<T>(origin);
				originList.Insert(0, element);
				origin = originList.ToArray();
			}
			return origin;
		}

		static public T[] ArrayPush<T>(T[] origin, T element)
		{
			if(origin == null)
			{
				origin = new T[] { element };
			}
			else
			{
				Array.Resize(ref origin, origin.Length + 1);
				origin[origin.GetUpperBound(0)] = element;
			}
			return origin;
		}

		static public T[] ArrayRemove<T>(T[] origin, T element)
		{
			List<T> originList = new List<T>(origin);
			originList.Remove(element);
			return originList.ToArray();
		}

		static public int GetAndroidSdkVersion()
		{
#if UNITY_ANDROID
			if (Application.platform == RuntimePlatform.Android)
			{
				using (var buildVersion = new AndroidJavaClass("android.os.Build$VERSION"))
				{
					int sdkLevel = buildVersion.GetStatic<int>("SDK_INT");
					return sdkLevel;
				}
			}
			else
			{
				return -2;
			}
#else
			return -1;
#endif
		}
	}
}







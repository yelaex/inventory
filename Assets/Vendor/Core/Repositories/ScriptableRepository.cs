using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using System.Xml.Linq;
using UnityEditor;

namespace Core
{
	abstract public class ScriptableRepository<TType, TCategory, TElement>
		: ScriptableRepository<TType, TElement>
	{
		abstract protected bool IsEqual(TCategory category, TElement checkElement);

		public void Go(TCategory category, Action<TElement> clb)
		{
			Go(element =>
			{
				if (IsEqual(category, element))
				{
					clb(element);
				}
			});
		}

		public TElement Get(TType type, TCategory category)
		{
			for (int i = 0; i < Items.Length; i++)
			{
				if (Items[i] == null)  // For some cases this happens - let's prevent errors here
					continue;
				if (IsEqual(type, Items[i]) && IsEqual(category, Items[i]))
					return Items[i];
			}
			Debug.Log($"Can't find {type}:{category} in {this}!!!");
			return default(TElement);
		}

		public bool Has(TType type, TCategory category)
		{
			bool has = false;
			Go(element =>
			{
				if (IsEqual(type, element) && IsEqual(category, element))
				{
					has = true;
					return false;
				}
				return true;
			});
			return has;
		}

		public bool Has(TCategory category)
		{
			bool has = false;
			Go(element =>
			{
				if (IsEqual(category, element))
				{
					has = true;
					return false;
				}
				return true;
			});
			return has;
		}
	}

	abstract public class ScriptableRepository<TType, TElement> : ScriptableObject
	{
		[SerializeField]
		private TElement[] _items;
		protected TElement[] Items => _items;

		public int Cnt => _items.Length;

		public TElement Get(TType type)
		{
			for(int i = 0; i < _items.Length; i++)
			{
				if (_items[i] == null)	// For some cases this happens - let's prevent errors here
					continue;
				if (IsEqual(type, _items[i]))
					return _items[i];
			}
			Debug.Log($"Can't find {type} in {this}!!!");
			return default(TElement);
		}

		public TElement GetRand()
		{
			return _items[UnityEngine.Random.Range(0, _items.Length)];
		}

		public bool GetNext(TType current, out TElement nextItem)
		{
			nextItem = default;
			for(int i = 0; i < _items.Length; i++)
			{
				if(IsEqual(current, _items[i]))
				{
					if(i < _items.Length - 1)
					{
						nextItem = _items[i + 1];
						return true;
					}
					break;
				}
			}
			return false;
		}

		abstract protected bool IsEqual(TType type, TElement checkElement);

		public void Go(Action<TElement> clb)
		{
			foreach(TElement element in _items)
			{
				clb.Invoke(element);
			}
		}

		public void Go(Action<int, TElement> clb)
		{
			for(int i = 0; i < _items.Length; i++)
			{
				clb.Invoke(i, _items[i]);
			}
		}

		public void Rearrange(TType[] order)
		{
			Array.Sort(_items, (a, b) => {
				int iA = -1;
				int iB = -1;
				for(int i = 0; i < order.Length; i++)
				{
					if (IsEqual(order[i], a))
					{
						iA = i;
					}
					if (IsEqual(order[i], b))
					{
						iB = i;
					}
					if (iA >= 0 && iB >= 0)
						break;
				}
				if (iA > iB)
					return 1;
				if (iA < iB)
					return -1;
				return 0;
			});
		}

		public void Go(TType[] order, Action<int, TElement> clb)
		{
			int id = 0;
			for(int i = 0; i < order.Length; i++)
			{
				clb.Invoke(id, Get(order[i]));
				id++;
			}
		}

		public void Go(Func<TElement, bool> clb)
		{
			foreach (TElement element in _items)
			{
				if(!clb.Invoke(element))
				{
					return;
				}
			}
		}

		// Those methods should be used only in editor, and not in gameplay
		public void SetItems(TElement[] items)
		{
			_items = items;
		}

		public void AddItem(TElement item)
		{
			Array.Resize(ref _items, _items.Length + 1);
			_items[_items.Length - 1] = item;
		}

		public void ClearItems()
		{
			_items = new TElement[0];
		}

		public bool Has(TType type)
		{
			for (int i = 0; i < _items.Length; i++)
			{
				if (_items[i] == null)  // For some cases this happens - let's prevent errors here
					continue;
				if (IsEqual(type, _items[i]))
					return true;
			}
			return false;
		}
	}

	abstract public class ScriptableRepository<TElement> : ScriptableObject
	{
		[SerializeField]
		private TElement[] _items;
		protected TElement[] Items => _items;

		public TElement Get<T>()
			where T : TElement
		{
			foreach (TElement element in _items)
			{
				Debug.Log($"element: {element}");
				if(element is T)
				{
					return (T)element;
				}
				//if(element.GetType().Equals(typeof(T)))
				//{
				//	return (T)element;
				//}
			}
			Debug.Log($"Can't find {typeof(T)} in {this}!!!");
			return default(TElement);
		}

		public TElement GetRand()
		{
			return _items[UnityEngine.Random.Range(0, _items.Length)];
		}

		public void Go(Action<TElement> clb)
		{
			foreach (TElement element in _items)
			{
				clb.Invoke(element);
			}
		}

		public void Go(Func<TElement, bool> clb)
		{
			foreach (TElement element in _items)
			{
				if (!clb.Invoke(element))
				{
					return;
				}
			}
		}

		public void ClearItems()
		{
			_items = new TElement[0];
		}

		public void AddItem(TElement item)
		{
			Array.Resize(ref _items, _items.Length + 1);
			_items[_items.Length - 1] = item;
		}
	}
}



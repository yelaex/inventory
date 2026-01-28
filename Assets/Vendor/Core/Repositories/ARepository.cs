using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Scripting;

namespace Core
{
	[Preserve]
	abstract public class ARepository<TElement>
	{
		public event Action<TElement> OnAdd;
		public event Action<TElement> OnRemove;

		private List<TElement> _items;
		public int Cnt => _items.Count;

		public List<TElement> Items => _items;

		protected ARepository()
		{
			_items = new List<TElement>();
		}

		public void Go(Action<TElement, int> clb)
		{
			int i = 0;
			foreach (TElement element in _items)
			{
				clb.Invoke(element, i++);
			}
		}

		public void Go(Action<TElement> clb)
		{
			Go((element, i) => {
				clb.Invoke(element);
			});
		}

		public void GoCopied(Action<TElement, int> clb)
		{
			int i = 0;
			foreach (TElement element in _items.ToArray())
			{
				clb.Invoke(element, i++);
			}
		}

		public void GoCopied(Action<TElement> clb)
		{
			GoCopied((element, i) => {
				clb(element);
			});
		}

		public void Go(Func<TElement, int, bool> clb)
		{
			int i = 0;
			foreach (TElement element in _items)
			{
				if (!clb.Invoke(element, i++))
				{
					return;
				}
			}
		}

		public void Go(Func<TElement, bool> clb)
		{
			Go((element, i) => {
				return clb(element);
			});
		}

		public void Add(TElement element)
		{
			_items.Add(element);
			OnAdd?.Invoke(element);
		}

		public int GetId(TElement element)
		{
			return _items.IndexOf(element);
		}

		public TElement GetById(int id)
		{
			return _items[id];
		}

		virtual public void Remove(TElement element)
		{
			_items.Remove(element);
			OnRemove?.Invoke(element);
		}

		virtual public void Clear()
		{
			_items.Clear();
		}
	}

	abstract public class ARepository<TType, TElement>
		: ARepository<TElement>
	{
		abstract protected bool IsEqual(TType type, TElement element);

		public TElement Get(TType type)
		{
			TElement res = default;
			Go(element => {
				if(IsEqual(type, element))
				{
					res = element;
					return false;
				}
				return true;
			});
			return res;
		}

		public void Go(TType type, Action<TElement> clb)
		{
			Go(element =>
			{
				if(IsEqual(type, element))
				{
					clb(element);
				}
			});
		}

		public bool Has(TType type)
		{
			bool has = false;
			Go(element =>
			{
				if (IsEqual(type, element))
				{
					has = true;
					return false;
				}
				return true;
			});
			return has;
		}
	}

	abstract public class ARepository<TType, TCategory, TElement>
		: ARepository<TType, TElement>
	{
		abstract protected bool IsEqual(TCategory category, TElement element);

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
}



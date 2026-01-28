using UnityEngine;
using Core;

namespace GameFrame
{
	public class G : AMonoSingleton<G>
	{
		[SerializeField]
		private Repositories _repositories;
		public Repositories Repositories => _repositories;
	}
}


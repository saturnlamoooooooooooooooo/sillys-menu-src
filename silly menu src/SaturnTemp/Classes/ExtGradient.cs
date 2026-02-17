using System;
using UnityEngine;

namespace SaturnTemp.Classes
{
	// Token: 0x02000013 RID: 19
	public class ExtGradient
	{
		// Token: 0x0400004B RID: 75
		public GradientColorKey[] colors = new GradientColorKey[]
		{
			new GradientColorKey(Color.blue, 0f),
			new GradientColorKey(Color.blue, 0.5f),
			new GradientColorKey(Color.blue, 1f)
		};

		// Token: 0x0400004C RID: 76
		public bool isRainbow = false;

		// Token: 0x0400004D RID: 77
		public bool copyRigColors = false;
	}
}

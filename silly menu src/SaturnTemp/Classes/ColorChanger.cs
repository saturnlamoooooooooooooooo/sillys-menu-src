using System;
using MelonLoader;
using UnityEngine;

namespace SaturnTemp.Classes
{
	// Token: 0x02000012 RID: 18
	[RegisterTypeInIl2Cpp]
	public class ColorChanger : TimedBehaviour
	{
		// Token: 0x06000057 RID: 87 RVA: 0x00007728 File Offset: 0x00005928
		public ColorChanger(IntPtr ptr)
			: base(ptr)
		{
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00007733 File Offset: 0x00005933
		public override void Start()
		{
			base.Start();
			this.renderer = base.GetComponent<Renderer>();
			this.Update();
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00007750 File Offset: 0x00005950
		public override void Update()
		{
			base.Update();
			bool flag = this.colorInfo != null;
			if (flag)
			{
				bool flag2 = !this.colorInfo.copyRigColors;
				if (flag2)
				{
					Color color = new Gradient
					{
						colorKeys = this.colorInfo.colors
					}.Evaluate(Time.time / 2f % 1f);
					bool isRainbow = this.colorInfo.isRainbow;
					if (isRainbow)
					{
						float num = (float)Time.frameCount / 180f % 1f;
						color = Color.HSVToRGB(num, 1f, 1f);
					}
					this.renderer.material.color = color;
				}
				else
				{
					this.renderer.material = GorillaTagger.Instance.offlineVRRig.mainSkin.material;
				}
			}
		}

		// Token: 0x04000049 RID: 73
		public Renderer renderer;

		// Token: 0x0400004A RID: 74
		public ExtGradient colorInfo;
	}
}

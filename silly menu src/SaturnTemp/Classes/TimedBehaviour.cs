using System;
using MelonLoader;
using UnityEngine;

namespace SaturnTemp.Classes
{
	// Token: 0x02000015 RID: 21
	[RegisterTypeInIl2Cpp]
	public class TimedBehaviour : MonoBehaviour
	{
		// Token: 0x06000063 RID: 99 RVA: 0x00007B0C File Offset: 0x00005D0C
		public TimedBehaviour(IntPtr ptr)
			: base(ptr)
		{
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00007B42 File Offset: 0x00005D42
		public virtual void Start()
		{
			this.startTime = Time.time;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00007B50 File Offset: 0x00005D50
		public virtual void Update()
		{
			bool flag = !this.complete;
			if (flag)
			{
				this.progress = Mathf.Clamp((Time.time - this.startTime) / this.duration, 0f, 1f);
				bool flag2 = Time.time - this.startTime > this.duration;
				if (flag2)
				{
					bool flag3 = this.loop;
					if (flag3)
					{
						this.OnLoop();
					}
					else
					{
						this.complete = true;
					}
				}
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00007BCD File Offset: 0x00005DCD
		public virtual void OnLoop()
		{
			this.startTime = Time.time;
		}

		// Token: 0x0400004E RID: 78
		public bool complete = false;

		// Token: 0x0400004F RID: 79
		public bool loop = true;

		// Token: 0x04000050 RID: 80
		public float progress = 0f;

		// Token: 0x04000051 RID: 81
		protected bool paused = false;

		// Token: 0x04000052 RID: 82
		protected float startTime;

		// Token: 0x04000053 RID: 83
		protected float duration = 2f;
	}
}

using System;
using MelonLoader;
using SaturnTemp.Menu;
using UnityEngine;

namespace SaturnTemp.Classes
{
	// Token: 0x02000010 RID: 16
	[RegisterTypeInIl2Cpp]
	public class Button : MonoBehaviour
	{
		// Token: 0x06000054 RID: 84 RVA: 0x00007625 File Offset: 0x00005825
		public Button(IntPtr ptr)
			: base(ptr)
		{
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00007630 File Offset: 0x00005830
		public void OnTriggerEnter(Collider collider)
		{
			bool flag = Time.time > Button.buttonCooldown && collider == Main.buttonCollider && Main.menu != null;
			if (flag)
			{
				Button.buttonCooldown = Time.time + 0.2f;
				GorillaTagger.Instance.StartVibration(Settings.rightHanded, GorillaTagger.Instance.tagHapticStrength / 2f, GorillaTagger.Instance.tagHapticDuration / 2f);
				GorillaTagger.Instance.offlineVRRig.PlayHandTap(8, Settings.rightHanded, 0.4f);
				Main.Toggle(this.relatedText);
			}
		}

		// Token: 0x0400003F RID: 63
		public string relatedText;

		// Token: 0x04000040 RID: 64
		public static float buttonCooldown;
	}
}

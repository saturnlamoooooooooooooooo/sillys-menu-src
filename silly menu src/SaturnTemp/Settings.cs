using System;
using SaturnTemp.Classes;
using SaturnTemp.Menu;
using UnityEngine;

namespace SaturnTemp
{
	// Token: 0x02000002 RID: 2
	internal class Settings
	{
		// Token: 0x04000001 RID: 1
		public static ExtGradient backgroundColor = new ExtGradient
		{
			colors = Main.GetSolidGradient(new Color(0f, 0f, 0f))
		};

		// Token: 0x04000002 RID: 2
		public static ExtGradient[] buttonColors = new ExtGradient[]
		{
			new ExtGradient
			{
				isRainbow = false
			},
			new ExtGradient
			{
				colors = Main.GetSolidGradient(new Color(0.054f, 0.054f, 0.054f))
			}
		};

		// Token: 0x04000003 RID: 3
		public static Color[] textColors = new Color[]
		{
			Color.white,
			Color.green
		};

		// Token: 0x04000004 RID: 4
		public static Font currentFont = Resources.GetBuiltinResource<Font>("Arial.ttf");

		// Token: 0x04000005 RID: 5
		public static bool fpsCounter = true;

		// Token: 0x04000006 RID: 6
		public static Color ButtonColor = new Color(0.054f, 0.054f, 0.054f);

		// Token: 0x04000007 RID: 7
		public static bool ping = true;

		// Token: 0x04000008 RID: 8
		public static bool disconnectButton = true;

		// Token: 0x04000009 RID: 9
		public static bool rightHanded = false;

		// Token: 0x0400000A RID: 10
		public static bool disableNotifications = false;

		// Token: 0x0400000B RID: 11
		public static KeyCode keyboardButton = 113;

		// Token: 0x0400000C RID: 12
		public static Vector3 menuSize = new Vector3(0.1f, 1f, 1f);

		// Token: 0x0400000D RID: 13
		public static int buttonsPerPage = 8;
	}
}

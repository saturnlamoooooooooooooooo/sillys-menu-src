using System;
using SaturnTemp.Menu;

namespace SaturnTemp.Mods
{
	// Token: 0x0200000A RID: 10
	internal class SettingsMods
	{
		// Token: 0x06000016 RID: 22 RVA: 0x0000288B File Offset: 0x00000A8B
		public static void EnterSettings()
		{
			Main.buttonsType = 1;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002894 File Offset: 0x00000A94
		public static void MenuSettings()
		{
			Main.buttonsType = 2;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000289D File Offset: 0x00000A9D
		public static void MovementSettings()
		{
			Main.buttonsType = 3;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000028A6 File Offset: 0x00000AA6
		public static void ProjectileSettings()
		{
			Main.buttonsType = 4;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000028AF File Offset: 0x00000AAF
		public static void EnterOp()
		{
			Main.buttonsType = 7;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000028B8 File Offset: 0x00000AB8
		public static void RightHand()
		{
			Settings.rightHanded = true;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000028C1 File Offset: 0x00000AC1
		public static void LeftHand()
		{
			Settings.rightHanded = false;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000028CA File Offset: 0x00000ACA
		public static void DisableFPSCounter()
		{
			Settings.fpsCounter = false;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000028D3 File Offset: 0x00000AD3
		public static void EnableNotifications()
		{
			Settings.disableNotifications = false;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000028DC File Offset: 0x00000ADC
		public static void DisableNotifications()
		{
			Settings.disableNotifications = true;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000028E5 File Offset: 0x00000AE5
		public static void EnableDisconnectButton()
		{
			Settings.disconnectButton = true;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000028EE File Offset: 0x00000AEE
		public static void DisableDisconnectButton()
		{
			Settings.disconnectButton = false;
		}
	}
}

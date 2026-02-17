using System;
using HarmonyLib;
using Photon.Pun;
using Photon.Realtime;
using SaturnTemp.Notifications;

namespace SaturnTemp.Patches
{
	// Token: 0x02000005 RID: 5
	[HarmonyPatch(typeof(MonoBehaviourPunCallbacks), "OnPlayerLeftRoom")]
	internal class LeavePatch
	{
		// Token: 0x06000006 RID: 6 RVA: 0x000021B8 File Offset: 0x000003B8
		private static void Prefix(Player otherPlayer)
		{
			bool flag = otherPlayer != PhotonNetwork.LocalPlayer && otherPlayer != LeavePatch.a;
			if (flag)
			{
				NotifiLib.SendNotification("<color=grey>[</color><color=red>LEAVE</color><color=grey>]</color> <color=white>Name: " + otherPlayer.NickName + "</color>");
				LeavePatch.a = otherPlayer;
			}
		}

		// Token: 0x04000013 RID: 19
		private static Player a;
	}
}

using System;
using HarmonyLib;
using Photon.Pun;
using Photon.Realtime;
using SaturnTemp.Notifications;

namespace SaturnTemp.Patches
{
	// Token: 0x02000004 RID: 4
	[HarmonyPatch(typeof(MonoBehaviourPunCallbacks), "OnPlayerEnteredRoom")]
	internal class JoinPatch
	{
		// Token: 0x06000004 RID: 4 RVA: 0x0000216C File Offset: 0x0000036C
		private static void Prefix(Player newPlayer)
		{
			bool flag = newPlayer != JoinPatch.oldnewplayer;
			if (flag)
			{
				NotifiLib.SendNotification("<color=grey>[</color><color=green>JOIN</color><color=grey>] </color><color=white>Name: " + newPlayer.NickName + "</color>");
				JoinPatch.oldnewplayer = newPlayer;
			}
		}

		// Token: 0x04000012 RID: 18
		private static Player oldnewplayer;
	}
}

using System;
using HarmonyLib;
using MelonLoader;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace SaturnTemp.Classes
{
	// Token: 0x02000014 RID: 20
	[RegisterTypeInIl2Cpp]
	public class RigManager : MonoBehaviour
	{
		// Token: 0x0600005B RID: 91 RVA: 0x000078A0 File Offset: 0x00005AA0
		public RigManager(IntPtr ptr)
			: base(ptr)
		{
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000078AC File Offset: 0x00005AAC
		public static VRRig GetVRRigFromPlayer(Player p)
		{
			VRRig vrrig = null;
			foreach (VRRig vrrig2 in GorillaParent.instance.vrrigs)
			{
				bool flag = vrrig2.photonView.Owner == p;
				if (flag)
				{
					vrrig = vrrig2;
					break;
				}
			}
			return vrrig;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00007900 File Offset: 0x00005B00
		public static VRRig GetRandomVRRig(bool includeSelf)
		{
			VRRig vrrig = GorillaParent.instance.vrrigs.ToArray()[Random.Range(0, GorillaParent.instance.vrrigs.Count - 1)];
			VRRig vrrig2;
			if (includeSelf)
			{
				vrrig2 = vrrig;
			}
			else
			{
				bool flag = vrrig != GorillaTagger.Instance.offlineVRRig;
				if (flag)
				{
					vrrig2 = vrrig;
				}
				else
				{
					vrrig2 = RigManager.GetRandomVRRig(includeSelf);
				}
			}
			return vrrig2;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x0000796C File Offset: 0x00005B6C
		public static VRRig GetClosestVRRig()
		{
			float num = float.MaxValue;
			VRRig vrrig = null;
			foreach (VRRig vrrig2 in GorillaParent.instance.vrrigs)
			{
				bool flag = Vector3.Distance(GorillaTagger.Instance.bodyCollider.transform.position, vrrig2.transform.position) < num;
				if (flag)
				{
					num = Vector3.Distance(GorillaTagger.Instance.bodyCollider.transform.position, vrrig2.transform.position);
					vrrig = vrrig2;
				}
			}
			return vrrig;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00007A04 File Offset: 0x00005C04
		public static PhotonView GetPhotonViewFromVRRig(VRRig p)
		{
			return (PhotonView)Traverse.Create(p).Field("photonView").GetValue();
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00007A30 File Offset: 0x00005C30
		public static Player GetRandomPlayer(bool includeSelf)
		{
			Player player;
			if (includeSelf)
			{
				player = PhotonNetwork.PlayerList[Random.Range(0, PhotonNetwork.PlayerList.Length - 1)];
			}
			else
			{
				player = PhotonNetwork.PlayerListOthers[Random.Range(0, PhotonNetwork.PlayerListOthers.Length - 1)];
			}
			return player;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00007A84 File Offset: 0x00005C84
		public static Player GetPlayerFromVRRig(VRRig p)
		{
			return RigManager.GetPhotonViewFromVRRig(p).Owner;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00007AA4 File Offset: 0x00005CA4
		public static Player GetPlayerFromID(string id)
		{
			Player player = null;
			foreach (Player player2 in PhotonNetwork.PlayerList)
			{
				bool flag = player2.UserId == id;
				if (flag)
				{
					player = player2;
					break;
				}
			}
			return player;
		}
	}
}

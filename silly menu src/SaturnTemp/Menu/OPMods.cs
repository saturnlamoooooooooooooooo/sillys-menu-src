using System;
using easyInputs;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace SaturnTemp.Menu
{
	// Token: 0x0200000F RID: 15
	internal class OPMods
	{
		// Token: 0x0600004B RID: 75 RVA: 0x00007260 File Offset: 0x00005460
		public static void AllCosmetics()
		{
			foreach (CosmeticsController.CosmeticItem cosmeticItem in CosmeticsController.instance.allCosmetics)
			{
				bool flag = CosmeticsController.instance != null;
				bool flag2 = flag;
				if (flag2)
				{
					CosmeticsController.instance.UnlockItem(cosmeticItem.itemName);
					CosmeticsController.instance.unlockedCosmetics.Add(cosmeticItem);
					CosmeticsController instance = CosmeticsController.instance;
					CosmeticsController cosmeticsController = instance;
					string concatStringCosmeticsAllowed = instance.concatStringCosmeticsAllowed;
					CosmeticsController.CosmeticItem cosmeticItem2 = cosmeticItem;
					cosmeticsController.concatStringCosmeticsAllowed = concatStringCosmeticsAllowed + ((cosmeticItem2 != null) ? cosmeticItem2.ToString() : null);
				}
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000072FC File Offset: 0x000054FC
		public static void KickAll()
		{
			PhotonNetwork.SetMasterClient(PhotonNetwork.LocalPlayer);
			PhotonNetwork.DestroyAll();
			PhotonNetwork.CurrentRoom.MaxPlayers = 1;
			foreach (Player player in PhotonNetwork.PlayerListOthers)
			{
				PhotonNetwork.CurrentRoom.RemovePlayer(player);
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00007370 File Offset: 0x00005570
		public static void DestroyAll()
		{
			PhotonNetwork.SetMasterClient(PhotonNetwork.LocalPlayer);
			PhotonNetwork.DestroyAll();
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00007384 File Offset: 0x00005584
		public static void TagAll()
		{
			bool triggerButtonDown = EasyInputs.GetTriggerButtonDown(EasyHand.LeftHand);
			bool flag = triggerButtonDown;
			bool flag2 = flag;
			if (flag2)
			{
				foreach (GorillaTagManager gorillaTagManager in Object.FindObjectsOfType<GorillaTagManager>())
				{
					bool flag3 = !gorillaTagManager.photonView.IsMine;
					bool flag4 = flag3;
					bool flag5 = flag4;
					if (flag5)
					{
						gorillaTagManager.photonView.RequestOwnership();
					}
					bool isMine = gorillaTagManager.photonView.IsMine;
					bool flag6 = isMine;
					bool flag7 = flag6;
					if (flag7)
					{
						foreach (Player player in PhotonNetwork.PlayerList)
						{
							gorillaTagManager.AddInfectedPlayer(player);
							gorillaTagManager.tagCoolDown = 0f;
							gorillaTagManager.checkCooldown = 0f;
						}
					}
				}
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00007494 File Offset: 0x00005694
		public static void AllSlow()
		{
			foreach (Player player in PhotonNetwork.PlayerListOthers)
			{
				GorillaGameManager instance = GorillaGameManager.instance;
				PhotonView photonView = instance.FindVRRigForPlayer(player);
				photonView.RPC("SetTaggedTime", player, null);
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000074FC File Offset: 0x000056FC
		public static void MatAll()
		{
			PhotonNetwork.SetMasterClient(PhotonNetwork.LocalPlayer);
			foreach (Player player in PhotonNetwork.PlayerListOthers)
			{
				foreach (GorillaTagManager gorillaTagManager in Object.FindObjectsOfType<GorillaTagManager>())
				{
					bool flag = gorillaTagManager.currentInfected.Contains(player);
					if (flag)
					{
						gorillaTagManager.currentInfected.Remove(player);
					}
					else
					{
						gorillaTagManager.currentInfected.Add(player);
					}
					gorillaTagManager.UpdateState();
				}
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000075C4 File Offset: 0x000057C4
		public static void SetMaster()
		{
			PhotonNetwork.SetMasterClient(PhotonNetwork.LocalPlayer);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000075D4 File Offset: 0x000057D4
		public static void SetMasterV2()
		{
			bool flag = !PhotonNetwork.LocalPlayer.IsMasterClient;
			if (flag)
			{
				GorillaGameManager.instance.currentMasterClient = PhotonNetwork.LocalPlayer;
				GorillaGameManager.instance.takeMaster = true;
				PhotonNetwork.SetMasterClient(PhotonNetwork.LocalPlayer);
			}
		}
	}
}

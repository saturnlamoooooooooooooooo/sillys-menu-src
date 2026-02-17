using System;
using easyInputs;
using GorillaLocomotion;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace SaturnTemp.Menu
{
	// Token: 0x0200000C RID: 12
	internal class FunMods
	{
		// Token: 0x06000025 RID: 37 RVA: 0x00003244 File Offset: 0x00001444
		public static void CubeSpam()
		{
			bool gripButtonDown = EasyInputs.GetGripButtonDown(EasyHand.LeftHand);
			bool flag = gripButtonDown;
			if (flag)
			{
				Vector3 position = Player.Instance.rightHandTransform.transform.position;
				Quaternion rotation = Player.Instance.rightHandTransform.transform.rotation;
				PhotonNetwork.Instantiate("bulletPrefab", position, rotation, 0, null);
			}
			bool gripButtonDown2 = EasyInputs.GetGripButtonDown(EasyHand.LeftHand);
			bool flag2 = gripButtonDown2;
			if (flag2)
			{
				Vector3 position2 = Player.Instance.leftHandTransform.transform.position;
				Quaternion rotation2 = Player.Instance.leftHandTransform.transform.rotation;
				PhotonNetwork.Instantiate("bulletPrefab", position2, rotation2, 0, null);
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000032E8 File Offset: 0x000014E8
		public static void BallSpam()
		{
			bool gripButtonDown = EasyInputs.GetGripButtonDown(EasyHand.LeftHand);
			bool flag = gripButtonDown;
			if (flag)
			{
				Vector3 position = Player.Instance.rightHandTransform.transform.position;
				Quaternion rotation = Player.Instance.rightHandTransform.transform.rotation;
				PhotonNetwork.Instantiate("Network Player", position, rotation, 0, null);
			}
			bool gripButtonDown2 = EasyInputs.GetGripButtonDown(EasyHand.LeftHand);
			bool flag2 = gripButtonDown2;
			if (flag2)
			{
				Vector3 position2 = Player.Instance.leftHandTransform.transform.position;
				Quaternion rotation2 = Player.Instance.leftHandTransform.transform.rotation;
				PhotonNetwork.Instantiate("Network Player", position2, rotation2, 0, null);
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x0000338C File Offset: 0x0000158C
		public static void CylinderSpam()
		{
			bool gripButtonDown = EasyInputs.GetGripButtonDown(EasyHand.LeftHand);
			bool flag = gripButtonDown;
			if (flag)
			{
				Vector3 position = Player.Instance.rightHandTransform.transform.position;
				Quaternion rotation = Player.Instance.rightHandTransform.transform.rotation;
				PhotonNetwork.Instantiate("gorillaprefabs/gorillaenemy", position, rotation, 0, null);
			}
			bool gripButtonDown2 = EasyInputs.GetGripButtonDown(EasyHand.LeftHand);
			bool flag2 = gripButtonDown2;
			if (flag2)
			{
				Vector3 position2 = Player.Instance.leftHandTransform.transform.position;
				Quaternion rotation2 = Player.Instance.leftHandTransform.transform.rotation;
				PhotonNetwork.Instantiate("gorillaprefabs/gorillaenemy", position2, rotation2, 0, null);
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003430 File Offset: 0x00001630
		public static void StickyTargetSpam()
		{
			bool gripButtonDown = EasyInputs.GetGripButtonDown(EasyHand.LeftHand);
			bool flag = gripButtonDown;
			if (flag)
			{
				Vector3 position = Player.Instance.rightHandTransform.transform.position;
				Quaternion rotation = Player.Instance.rightHandTransform.transform.rotation;
				PhotonNetwork.Instantiate("STICKABLE TARGET", position, rotation, 0, null);
			}
			bool gripButtonDown2 = EasyInputs.GetGripButtonDown(EasyHand.LeftHand);
			bool flag2 = gripButtonDown2;
			if (flag2)
			{
				Vector3 position2 = Player.Instance.leftHandTransform.transform.position;
				Quaternion rotation2 = Player.Instance.leftHandTransform.transform.rotation;
				PhotonNetwork.Instantiate("STICKABLE TARGET", position2, rotation2, 0, null);
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000034D4 File Offset: 0x000016D4
		public static void AllVibrate()
		{
			foreach (Player player in PhotonNetwork.PlayerListOthers)
			{
				GorillaGameManager instance = GorillaGameManager.instance;
				PhotonView photonView = instance.FindVRRigForPlayer(player);
				photonView.RPC("SetJoinTaggedTime", player, null);
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000353C File Offset: 0x0000173C
		public static void NoName()
		{
			PhotonNetwork.LocalPlayer.nickName = "\n\n";
			GorillaTagger.Instance.name = "\n\n";
		}
	}
}

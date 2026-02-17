using System;
using easyInputs;
using GorillaLocomotion;
using UnityEngine;

namespace SaturnTemp.Menu
{
	// Token: 0x0200000E RID: 14
	internal class MovementMods
	{
		// Token: 0x0600003E RID: 62 RVA: 0x00006AB3 File Offset: 0x00004CB3
		public static void LongArms()
		{
			Player.Instance.transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00006ADA File Offset: 0x00004CDA
		public static void ResetArms()
		{
			Player.Instance.transform.localScale = new Vector3(1f, 1f, 1f);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00006B04 File Offset: 0x00004D04
		public static void growlongarms()
		{
			bool triggerButtonDown = EasyInputs.GetTriggerButtonDown(EasyHand.LeftHand);
			bool flag = triggerButtonDown;
			if (flag)
			{
				Player instance = Player.Instance;
				instance.transform.localScale += new Vector3(0.01f, 0.01f, 0.01f);
				instance.maxArmLength = 100000f;
				instance.maxJumpSpeed = 50f;
			}
			else
			{
				bool gripButtonDown = EasyInputs.GetGripButtonDown(EasyHand.LeftHand);
				bool flag2 = gripButtonDown;
				if (flag2)
				{
					Player instance2 = Player.Instance;
					instance2.rightHandOffset = Vector3.zero;
					instance2.leftHandOffset = Vector3.zero;
					instance2.transform.localScale = Vector3.one;
					instance2.maxJumpSpeed = 7.5f;
				}
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00006BC0 File Offset: 0x00004DC0
		public static void GhostMonke()
		{
			bool primaryButtonDown = EasyInputs.GetPrimaryButtonDown(EasyHand.LeftHand);
			bool flag = primaryButtonDown;
			if (flag)
			{
				GorillaTagger.Instance.myVRRig.enabled = false;
			}
			else
			{
				GorillaTagger.Instance.myVRRig.enabled = true;
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00006C04 File Offset: 0x00004E04
		public static void Noclip()
		{
			bool triggerButtonDown = EasyInputs.GetTriggerButtonDown(EasyHand.LeftHand);
			bool flag = triggerButtonDown;
			bool flag2 = flag;
			bool flag3 = flag2;
			bool flag4 = flag3;
			if (flag4)
			{
				foreach (Collider collider in Object.FindObjectsOfType<MeshCollider>())
				{
					collider.enabled = false;
				}
				foreach (Collider collider2 in Object.FindObjectsOfType<BoxCollider>())
				{
					collider2.enabled = false;
				}
				foreach (Collider collider3 in Object.FindObjectsOfType<SphereCollider>())
				{
					collider3.enabled = false;
				}
			}
			else
			{
				foreach (Collider collider4 in Object.FindObjectsOfType<MeshCollider>())
				{
					collider4.enabled = true;
				}
				foreach (Collider collider5 in Object.FindObjectsOfType<BoxCollider>())
				{
					collider5.enabled = true;
				}
				foreach (Collider collider6 in Object.FindObjectsOfType<SphereCollider>())
				{
					collider6.enabled = true;
				}
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00006DE0 File Offset: 0x00004FE0
		public static void TriggerFly()
		{
			bool triggerButtonDown = EasyInputs.GetTriggerButtonDown(EasyHand.LeftHand);
			bool flag = triggerButtonDown;
			if (flag)
			{
				Player.Instance.transform.position += Player.Instance.rightHandTransform.transform.forward * 0.3f;
				Player.Instance.bodyCollider.attachedRigidbody.velocity = Vector3.zero;
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00006E50 File Offset: 0x00005050
		public static void Fly()
		{
			bool primaryButtonDown = EasyInputs.GetPrimaryButtonDown(EasyHand.LeftHand);
			bool flag = primaryButtonDown;
			if (flag)
			{
				Transform transform = Player.Instance.transform;
				transform.position += Player.Instance.headCollider.transform.forward * Time.deltaTime * 20f;
				Player.Instance.bodyCollider.attachedRigidbody.velocity = Vector3.zero;
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00006ECC File Offset: 0x000050CC
		public static void NoclipFly()
		{
			bool primaryButtonDown = EasyInputs.GetPrimaryButtonDown(EasyHand.LeftHand);
			bool flag = primaryButtonDown;
			bool flag2 = flag;
			bool flag3 = flag2;
			if (flag3)
			{
				Player.Instance.transform.position += Player.Instance.headCollider.transform.forward * Time.deltaTime * 15f;
				Player.Instance.GetComponent<Rigidbody>().velocity = Vector3.zero;
				foreach (Collider collider in Object.FindObjectsOfType<MeshCollider>())
				{
					collider.enabled = false;
				}
				foreach (Collider collider2 in Object.FindObjectsOfType<BoxCollider>())
				{
					collider2.enabled = false;
				}
				foreach (Collider collider3 in Object.FindObjectsOfType<SphereCollider>())
				{
					collider3.enabled = false;
				}
				foreach (BoxCollider boxCollider in Resources.FindObjectsOfTypeAll<BoxCollider>())
				{
					boxCollider.enabled = false;
				}
			}
			else
			{
				foreach (Collider collider4 in Object.FindObjectsOfType<MeshCollider>())
				{
					collider4.enabled = true;
				}
				foreach (Collider collider5 in Object.FindObjectsOfType<BoxCollider>())
				{
					collider5.enabled = true;
				}
				foreach (Collider collider6 in Object.FindObjectsOfType<SphereCollider>())
				{
					collider6.enabled = true;
				}
				foreach (BoxCollider boxCollider2 in Resources.FindObjectsOfTypeAll<BoxCollider>())
				{
					boxCollider2.enabled = true;
				}
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x0000718C File Offset: 0x0000538C
		public static void NoTagFreeze()
		{
			Player.Instance.disableMovement = false;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x0000719B File Offset: 0x0000539B
		public static void SpeedBoost()
		{
			Player.Instance.jumpMultiplier = 9.99f;
			Player.Instance.maxJumpSpeed = 9.99f;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000071BE File Offset: 0x000053BE
		public static void MosaSpeed()
		{
			Player.Instance.maxJumpSpeed = 1.5f;
			Player.Instance.jumpMultiplier = 1.5f;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000071E4 File Offset: 0x000053E4
		public static void UpAndDown()
		{
			bool triggerButtonDown = EasyInputs.GetTriggerButtonDown(EasyHand.RightHand);
			if (triggerButtonDown)
			{
				GorillaTagger.Instance.GetComponent<Rigidbody>().AddForce(new Vector3(0f, 50f, 0f), 5);
			}
			bool triggerButtonDown2 = EasyInputs.GetTriggerButtonDown(EasyHand.LeftHand);
			if (triggerButtonDown2)
			{
				GorillaTagger.Instance.GetComponent<Rigidbody>().AddForce(new Vector3(0f, -50f, 0f), 5);
			}
		}
	}
}

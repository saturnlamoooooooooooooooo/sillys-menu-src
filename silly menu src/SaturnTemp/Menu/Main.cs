using System;
using System.Linq;
using System.Runtime.CompilerServices;
using easyInputs;
using GorillaNetworking;
using MelonLoader;
using Photon.Pun;
using SaturnTemp.Classes;
using SaturnTemp.Notifications;
using UnhollowerRuntimeLib;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SaturnTemp.Menu
{
	// Token: 0x0200000D RID: 13
	public class Main : MelonMod
	{
		// Token: 0x0600002C RID: 44 RVA: 0x00003568 File Offset: 0x00001768
		public override void OnApplicationStart()
		{
			ClassInjector.RegisterTypeInIl2Cpp<NotifiLib>();
			ClassInjector.RegisterTypeInIl2Cpp<TimedBehaviour>();
			ClassInjector.RegisterTypeInIl2Cpp<RigManager>();
			ClassInjector.RegisterTypeInIl2Cpp<ColorChanger>();
			ClassInjector.RegisterTypeInIl2Cpp<Button>();
		}

		// Token: 0x0600002D RID: 45 RVA: 0x0000358C File Offset: 0x0000178C
		public override void OnUpdate()
		{
			try
			{
				bool flag = (!Settings.rightHanded && EasyInputs.GetSecondaryButtonDown(EasyHand.LeftHand)) || (Settings.rightHanded && EasyInputs.GetSecondaryButtonDown(EasyHand.RightHand));
				bool flag2 = false;
				bool flag3 = Main.menu == null;
				if (flag3)
				{
					bool flag4 = flag || flag2;
					if (flag4)
					{
						Main.CreateMenu();
						Main.RecenterMenu(Settings.rightHanded, flag2);
						bool flag5 = Main.reference == null;
						if (flag5)
						{
							Main.CreateReference(Settings.rightHanded);
						}
					}
				}
				else
				{
					bool flag6 = flag || flag2;
					if (flag6)
					{
						Main.RecenterMenu(Settings.rightHanded, flag2);
					}
					else
					{
						Rigidbody rigidbody = Main.menu.AddComponent(Il2CppType.From(typeof(Rigidbody))) as Rigidbody;
						Object.Destroy(Main.menu);
						Main.menu = null;
						Object.Destroy(Main.reference);
						Main.reference = null;
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(string.Format("{0} // Error initializing at {1}: {2}", "Sillys Menu", ex.StackTrace, ex.Message));
			}
			try
			{
				bool flag7 = Main.fpsObject != null;
				if (flag7)
				{
					Main.fpsObject.text = "FPS: " + Mathf.Ceil(1f / Time.unscaledDeltaTime).ToString();
				}
				foreach (ButtonInfo[] array in Buttons.buttons)
				{
					foreach (ButtonInfo buttonInfo in array)
					{
						bool enabled = buttonInfo.enabled;
						if (enabled)
						{
							bool flag8 = buttonInfo.method != null;
							if (flag8)
							{
								try
								{
									buttonInfo.method();
								}
								catch (Exception ex2)
								{
									Debug.LogError(string.Format("{0} // Error with mod {1} at {2}: {3}", new object[] { "Sillys Menu", buttonInfo.buttonText, ex2.StackTrace, ex2.Message }));
								}
							}
						}
					}
				}
			}
			catch (Exception ex3)
			{
				Debug.LogError(string.Format("{0} // Error with executing mods at {1}: {2}", "Sillys Menu", ex3.StackTrace, ex3.Message));
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00003828 File Offset: 0x00001A28
		public static void CreateMenu()
		{
			Main.menu = GameObject.CreatePrimitive(3);
			Object.Destroy(Main.menu.GetComponent<Rigidbody>());
			Object.Destroy(Main.menu.GetComponent<BoxCollider>());
			Object.Destroy(Main.menu.GetComponent<Renderer>());
			Main.menu.transform.localScale = new Vector3(0.1f, 0.3f, 0.3825f);
			GameObject gameObject = GameObject.CreatePrimitive(3);
			Object.Destroy(gameObject.GetComponent<Rigidbody>());
			Object.Destroy(gameObject.GetComponent<BoxCollider>());
			gameObject.transform.parent = Main.menu.transform;
			gameObject.transform.rotation = Quaternion.identity;
			gameObject.transform.localScale = Settings.menuSize;
			gameObject.transform.position = new Vector3(0.05f, 0f, 0f);
			gameObject.GetComponent<Renderer>().material.color = Settings.backgroundColor.colors[0].color;
			gameObject.GetComponent<Renderer>().enabled = false;
			Main.<>c__DisplayClass2_0 CS$<>8__locals1;
			CS$<>8__locals1.bevel = 0.02f;
			Renderer component = gameObject.GetComponent<Renderer>();
			GameObject gameObject2 = GameObject.CreatePrimitive(3);
			gameObject2.GetComponent<Renderer>().enabled = true;
			Object.Destroy(gameObject2.GetComponent<Collider>());
			gameObject2.transform.parent = Main.menu.transform;
			gameObject2.transform.rotation = Quaternion.identity;
			gameObject2.transform.localPosition = gameObject.transform.localPosition;
			gameObject2.transform.localScale = gameObject.transform.localScale + new Vector3(0f, CS$<>8__locals1.bevel * -2.55f, 0f);
			GameObject gameObject3 = GameObject.CreatePrimitive(3);
			gameObject3.GetComponent<Renderer>().enabled = true;
			Object.Destroy(gameObject3.GetComponent<Collider>());
			gameObject3.transform.parent = Main.menu.transform;
			gameObject3.transform.rotation = Quaternion.identity;
			gameObject3.transform.localPosition = gameObject.transform.localPosition;
			gameObject3.transform.localScale = gameObject.transform.localScale + new Vector3(0f, 0f, -CS$<>8__locals1.bevel * 2f);
			GameObject gameObject4 = GameObject.CreatePrimitive(2);
			gameObject4.GetComponent<Renderer>().enabled = true;
			Object.Destroy(gameObject4.GetComponent<Collider>());
			gameObject4.transform.parent = Main.menu.transform;
			gameObject4.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
			gameObject4.transform.localPosition = gameObject.transform.localPosition + new Vector3(0f, gameObject.transform.localScale.y / 2f - CS$<>8__locals1.bevel * 1.275f, gameObject.transform.localScale.z / 2f - CS$<>8__locals1.bevel);
			gameObject4.transform.localScale = new Vector3(CS$<>8__locals1.bevel * 2.55f, gameObject.transform.localScale.x / 2f, CS$<>8__locals1.bevel * 2f);
			GameObject gameObject5 = GameObject.CreatePrimitive(2);
			gameObject5.GetComponent<Renderer>().enabled = true;
			Object.Destroy(gameObject5.GetComponent<Collider>());
			gameObject5.transform.parent = Main.menu.transform;
			gameObject5.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
			gameObject5.transform.localPosition = gameObject.transform.localPosition + new Vector3(0f, -(gameObject.transform.localScale.y / 2f) + CS$<>8__locals1.bevel * 1.275f, gameObject.transform.localScale.z / 2f - CS$<>8__locals1.bevel);
			gameObject5.transform.localScale = new Vector3(CS$<>8__locals1.bevel * 2.55f, gameObject.transform.localScale.x / 2f, CS$<>8__locals1.bevel * 2f);
			GameObject gameObject6 = GameObject.CreatePrimitive(2);
			gameObject6.GetComponent<Renderer>().enabled = true;
			Object.Destroy(gameObject6.GetComponent<Collider>());
			gameObject6.transform.parent = Main.menu.transform;
			gameObject6.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
			gameObject6.transform.localPosition = gameObject.transform.localPosition + new Vector3(0f, gameObject.transform.localScale.y / 2f - CS$<>8__locals1.bevel * 1.275f, -(gameObject.transform.localScale.z / 2f) + CS$<>8__locals1.bevel);
			gameObject6.transform.localScale = new Vector3(CS$<>8__locals1.bevel * 2.55f, gameObject.transform.localScale.x / 2f, CS$<>8__locals1.bevel * 2f);
			GameObject gameObject7 = GameObject.CreatePrimitive(2);
			gameObject7.GetComponent<Renderer>().enabled = true;
			Object.Destroy(gameObject7.GetComponent<Collider>());
			gameObject7.transform.parent = Main.menu.transform;
			gameObject7.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
			gameObject7.transform.localPosition = gameObject.transform.localPosition + new Vector3(0f, -(gameObject.transform.localScale.y / 2f) + CS$<>8__locals1.bevel * 1.275f, -(gameObject.transform.localScale.z / 2f) + CS$<>8__locals1.bevel);
			gameObject7.transform.localScale = new Vector3(CS$<>8__locals1.bevel * 2.55f, gameObject.transform.localScale.x / 2f, CS$<>8__locals1.bevel * 2f);
			GameObject[] array = new GameObject[] { gameObject2, gameObject3, gameObject4, gameObject5, gameObject6, gameObject7 };
			foreach (GameObject gameObject8 in array)
			{
				gameObject8.GetComponent<Renderer>().material.color = Settings.backgroundColor.colors[0].color;
			}
			ColorChanger colorChanger = gameObject.AddComponent<ColorChanger>();
			colorChanger.colorInfo = Settings.backgroundColor;
			colorChanger.Start();
			Main.canvasObject = new GameObject();
			Main.canvasObject.transform.parent = Main.menu.transform;
			Canvas canvas = Main.canvasObject.AddComponent<Canvas>();
			CanvasScaler canvasScaler = Main.canvasObject.AddComponent<CanvasScaler>();
			Main.canvasObject.AddComponent<GraphicRaycaster>();
			canvas.renderMode = 2;
			canvasScaler.dynamicPixelsPerUnit = 3000f;
			Text text = new GameObject
			{
				transform = 
				{
					parent = Main.canvasObject.transform
				}
			}.AddComponent<Text>();
			text.font = Settings.currentFont;
			text.text = "Sillys Menu";
			text.fontSize = 1;
			text.color = Settings.textColors[0];
			text.supportRichText = true;
			text.fontStyle = 0;
			text.alignment = 4;
			text.resizeTextForBestFit = true;
			text.resizeTextMinSize = 0;
			RectTransform rectTransform = text.GetComponent<RectTransform>();
			rectTransform.localPosition = Vector3.zero;
			rectTransform.sizeDelta = new Vector2(0.18f, 0.04f);
			rectTransform.position = new Vector3(0.06f, 0f, 0.17f);
			rectTransform.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
			bool fpsCounter = Settings.fpsCounter;
			if (fpsCounter)
			{
				Main.fpsObject = new GameObject
				{
					transform = 
					{
						parent = Main.canvasObject.transform
					}
				}.AddComponent<Text>();
				Main.fpsObject.font = Settings.currentFont;
				Main.fpsObject.text = "Is Master: " + PhotonNetwork.IsMasterClient.ToString();
				Main.fpsObject.color = Settings.textColors[0];
				Main.fpsObject.fontSize = 1;
				Main.fpsObject.supportRichText = true;
				Main.fpsObject.fontStyle = 0;
				Main.fpsObject.alignment = 4;
				Main.fpsObject.horizontalOverflow = 1;
				Main.fpsObject.resizeTextForBestFit = true;
				Main.fpsObject.resizeTextMinSize = 0;
				RectTransform component2 = Main.fpsObject.GetComponent<RectTransform>();
				component2.localPosition = Vector3.zero;
				component2.sizeDelta = new Vector2(0.09f, 0.01f);
				component2.position = new Vector3(0.06f, 0.12f, -0.185f);
				component2.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
			}
			bool ping = Settings.ping;
			if (ping)
			{
				Text text2 = new GameObject
				{
					transform = 
					{
						parent = Main.canvasObject.transform
					}
				}.AddComponent<Text>();
				text2.font = Settings.currentFont;
				text2.fontSize = 1;
				text2.color = Settings.textColors[0];
				text2.supportRichText = true;
				text2.fontStyle = 0;
				text2.alignment = 4;
				text2.resizeTextForBestFit = true;
				text2.resizeTextMinSize = 0;
				text2.text = "Ping: " + PhotonNetwork.GetPing().ToString();
				RectTransform component3 = text2.GetComponent<RectTransform>();
				component3.localPosition = Vector3.zero;
				component3.sizeDelta = new Vector2(0.09f, 0.01f);
				component3.position = new Vector3(0.06f, 0.08f, -0.185f);
				component3.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
			}
			bool disconnectButton = Settings.disconnectButton;
			if (disconnectButton)
			{
				GameObject gameObject9 = GameObject.CreatePrimitive(3);
				gameObject9.layer = 2;
				Object.Destroy(gameObject9.GetComponent<Rigidbody>());
				gameObject9.GetComponent<BoxCollider>().isTrigger = true;
				gameObject9.transform.parent = Main.menu.transform;
				gameObject9.transform.rotation = Quaternion.identity;
				gameObject9.transform.localScale = new Vector3(0.09f, 0.9f, 0.07f);
				gameObject9.transform.localPosition = new Vector3(0.56f, 0f, 0.55f);
				Color color = Settings.buttonColors[0].colors[0].color;
				gameObject9.GetComponent<Renderer>().material.color = color;
				gameObject9.AddComponent<Button>().relatedText = "Disconnect";
				gameObject9.GetComponent<Renderer>().enabled = false;
				GameObject gameObject10 = GameObject.CreatePrimitive(3);
				Object.Destroy(gameObject10.GetComponent<Collider>());
				gameObject10.GetComponent<Renderer>().material.color = color;
				gameObject10.transform.parent = Main.menu.transform;
				gameObject10.transform.rotation = Quaternion.identity;
				gameObject10.transform.localPosition = gameObject9.transform.localPosition;
				gameObject10.transform.localScale = gameObject9.transform.localScale + new Vector3(0f, -CS$<>8__locals1.bevel * 2.55f, 0f);
				GameObject gameObject11 = GameObject.CreatePrimitive(3);
				Object.Destroy(gameObject11.GetComponent<Collider>());
				gameObject11.GetComponent<Renderer>().material.color = color;
				gameObject11.transform.parent = Main.menu.transform;
				gameObject11.transform.rotation = Quaternion.identity;
				gameObject11.transform.localPosition = gameObject9.transform.localPosition;
				gameObject11.transform.localScale = gameObject9.transform.localScale + new Vector3(0f, 0f, -CS$<>8__locals1.bevel * 2f);
				GameObject gameObject12 = GameObject.CreatePrimitive(2);
				Object.Destroy(gameObject12.GetComponent<Collider>());
				gameObject12.GetComponent<Renderer>().material.color = color;
				gameObject12.transform.parent = Main.menu.transform;
				gameObject12.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
				gameObject12.transform.localPosition = gameObject9.transform.localPosition + new Vector3(0f, gameObject9.transform.localScale.y / 2f - CS$<>8__locals1.bevel * 1.275f, gameObject9.transform.localScale.z / 2f - CS$<>8__locals1.bevel);
				gameObject12.transform.localScale = new Vector3(CS$<>8__locals1.bevel * 2.55f, gameObject9.transform.localScale.x / 2f, CS$<>8__locals1.bevel * 2f);
				GameObject gameObject13 = GameObject.CreatePrimitive(2);
				Object.Destroy(gameObject13.GetComponent<Collider>());
				gameObject13.GetComponent<Renderer>().material.color = color;
				gameObject13.transform.parent = Main.menu.transform;
				gameObject13.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
				gameObject13.transform.localPosition = gameObject9.transform.localPosition + new Vector3(0f, -(gameObject9.transform.localScale.y / 2f) + CS$<>8__locals1.bevel * 1.275f, gameObject9.transform.localScale.z / 2f - CS$<>8__locals1.bevel);
				gameObject13.transform.localScale = new Vector3(CS$<>8__locals1.bevel * 2.55f, gameObject9.transform.localScale.x / 2f, CS$<>8__locals1.bevel * 2f);
				GameObject gameObject14 = GameObject.CreatePrimitive(2);
				Object.Destroy(gameObject14.GetComponent<Collider>());
				gameObject14.GetComponent<Renderer>().material.color = color;
				gameObject14.transform.parent = Main.menu.transform;
				gameObject14.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
				gameObject14.transform.localPosition = gameObject9.transform.localPosition + new Vector3(0f, gameObject9.transform.localScale.y / 2f - CS$<>8__locals1.bevel * 1.275f, -(gameObject9.transform.localScale.z / 2f) + CS$<>8__locals1.bevel);
				gameObject14.transform.localScale = new Vector3(CS$<>8__locals1.bevel * 2.55f, gameObject9.transform.localScale.x / 2f, CS$<>8__locals1.bevel * 2f);
				GameObject gameObject15 = GameObject.CreatePrimitive(2);
				Object.Destroy(gameObject15.GetComponent<Collider>());
				gameObject15.GetComponent<Renderer>().material.color = color;
				gameObject15.transform.parent = Main.menu.transform;
				gameObject15.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
				gameObject15.transform.localPosition = gameObject9.transform.localPosition + new Vector3(0f, -(gameObject9.transform.localScale.y / 2f) + CS$<>8__locals1.bevel * 1.275f, -(gameObject9.transform.localScale.z / 2f) + CS$<>8__locals1.bevel);
				gameObject15.transform.localScale = new Vector3(CS$<>8__locals1.bevel * 2.55f, gameObject9.transform.localScale.x / 2f, CS$<>8__locals1.bevel * 2f);
				GameObject[] array3 = new GameObject[] { gameObject10, gameObject11, gameObject12, gameObject13, gameObject14, gameObject15 };
				colorChanger = gameObject9.AddComponent<ColorChanger>();
				colorChanger.colorInfo = Settings.buttonColors[0];
				colorChanger.Start();
				Text text3 = new GameObject
				{
					transform = 
					{
						parent = Main.canvasObject.transform
					}
				}.AddComponent<Text>();
				text3.text = "Disconnect";
				text3.font = Settings.currentFont;
				text3.fontSize = 1;
				text3.color = Settings.textColors[0];
				text3.alignment = 4;
				text3.resizeTextForBestFit = true;
				text3.resizeTextMinSize = 0;
				RectTransform component4 = text3.GetComponent<RectTransform>();
				component4.localPosition = Vector3.zero;
				component4.sizeDelta = new Vector2(0.2f, 0.03f);
				component4.localPosition = new Vector3(0.064f, 0f, 0.21f);
				component4.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
			}
			GameObject gameObject16 = GameObject.CreatePrimitive(3);
			gameObject16.layer = 2;
			Object.Destroy(gameObject16.GetComponent<Rigidbody>());
			gameObject16.GetComponent<BoxCollider>().isTrigger = true;
			gameObject16.transform.parent = Main.menu.transform;
			gameObject16.transform.rotation = Quaternion.identity;
			gameObject16.transform.localScale = new Vector3(0.09f, 0.2f, 0.9f);
			gameObject16.transform.localPosition = new Vector3(0.56f, 0.62f, 0f);
			gameObject16.GetComponent<Renderer>().enabled = false;
			gameObject16.AddComponent<Button>().relatedText = "PreviousPage";
			GameObject gameObject17 = GameObject.CreatePrimitive(3);
			Object.Destroy(gameObject17.GetComponent<Collider>());
			gameObject17.GetComponent<Renderer>().material.color = Settings.ButtonColor;
			gameObject17.transform.parent = Main.menu.transform;
			gameObject17.transform.rotation = Quaternion.identity;
			gameObject17.transform.localPosition = gameObject16.transform.localPosition;
			gameObject17.transform.localScale = gameObject16.transform.localScale + new Vector3(0f, -CS$<>8__locals1.bevel * 2.55f, 0f);
			GameObject gameObject18 = GameObject.CreatePrimitive(3);
			Object.Destroy(gameObject18.GetComponent<Collider>());
			gameObject18.GetComponent<Renderer>().material.color = Settings.ButtonColor;
			gameObject18.transform.parent = Main.menu.transform;
			gameObject18.transform.rotation = Quaternion.identity;
			gameObject18.transform.localPosition = gameObject16.transform.localPosition;
			gameObject18.transform.localScale = gameObject16.transform.localScale + new Vector3(0f, 0f, -CS$<>8__locals1.bevel * 2f);
			CS$<>8__locals1.center = gameObject16.transform.localPosition;
			CS$<>8__locals1.scale = gameObject16.transform.localScale;
			Main.<CreateMenu>g__CreateCorner|2_0(new Vector3(0f, CS$<>8__locals1.scale.y / 2f - CS$<>8__locals1.bevel * 1.275f, CS$<>8__locals1.scale.z / 2f - CS$<>8__locals1.bevel), "CornerTopFront", ref CS$<>8__locals1);
			Main.<CreateMenu>g__CreateCorner|2_0(new Vector3(0f, -(CS$<>8__locals1.scale.y / 2f) + CS$<>8__locals1.bevel * 1.275f, CS$<>8__locals1.scale.z / 2f - CS$<>8__locals1.bevel), "CornerBottomFront", ref CS$<>8__locals1);
			Main.<CreateMenu>g__CreateCorner|2_0(new Vector3(0f, CS$<>8__locals1.scale.y / 2f - CS$<>8__locals1.bevel * 1.275f, -(CS$<>8__locals1.scale.z / 2f) + CS$<>8__locals1.bevel), "CornerTopBack", ref CS$<>8__locals1);
			Main.<CreateMenu>g__CreateCorner|2_0(new Vector3(0f, -(CS$<>8__locals1.scale.y / 2f) + CS$<>8__locals1.bevel * 1.275f, -(CS$<>8__locals1.scale.z / 2f) + CS$<>8__locals1.bevel), "CornerBottomBack", ref CS$<>8__locals1);
			colorChanger = gameObject16.AddComponent<ColorChanger>();
			colorChanger.colorInfo = Settings.buttonColors[0];
			colorChanger.Start();
			text = new GameObject
			{
				transform = 
				{
					parent = Main.canvasObject.transform
				}
			}.AddComponent<Text>();
			text.font = Settings.currentFont;
			text.text = "<";
			text.fontSize = 1;
			text.color = Settings.textColors[0];
			text.alignment = 4;
			text.resizeTextForBestFit = true;
			text.resizeTextMinSize = 0;
			rectTransform = text.GetComponent<RectTransform>();
			rectTransform.localPosition = Vector3.zero;
			rectTransform.sizeDelta = new Vector2(0.2f, 0.03f);
			rectTransform.localPosition = new Vector3(0.064f, 0.187f, 0f);
			rectTransform.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
			GameObject gameObject19 = GameObject.CreatePrimitive(3);
			gameObject19.layer = 2;
			Object.Destroy(gameObject19.GetComponent<Rigidbody>());
			gameObject19.GetComponent<BoxCollider>().isTrigger = true;
			gameObject19.transform.parent = Main.menu.transform;
			gameObject19.transform.rotation = Quaternion.identity;
			gameObject19.transform.localScale = new Vector3(0.09f, 0.2f, 0.9f);
			gameObject19.transform.localPosition = new Vector3(0.56f, -0.62f, 0f);
			gameObject19.GetComponent<Renderer>().enabled = false;
			gameObject19.AddComponent<Button>().relatedText = "NextPage";
			CS$<>8__locals1.cornerRadius = 0.01f;
			GameObject gameObject20 = GameObject.CreatePrimitive(3);
			Object.Destroy(gameObject20.GetComponent<Collider>());
			gameObject20.GetComponent<Renderer>().material.color = Settings.ButtonColor;
			gameObject20.transform.parent = Main.menu.transform;
			gameObject20.transform.rotation = Quaternion.identity;
			gameObject20.transform.localPosition = gameObject19.transform.localPosition;
			gameObject20.transform.localScale = gameObject19.transform.localScale + new Vector3(0f, -CS$<>8__locals1.cornerRadius * 2.55f, 0f);
			GameObject gameObject21 = GameObject.CreatePrimitive(3);
			Object.Destroy(gameObject21.GetComponent<Collider>());
			gameObject21.GetComponent<Renderer>().material.color = Settings.ButtonColor;
			gameObject21.transform.parent = Main.menu.transform;
			gameObject21.transform.rotation = Quaternion.identity;
			gameObject21.transform.localPosition = gameObject19.transform.localPosition;
			gameObject21.transform.localScale = gameObject19.transform.localScale + new Vector3(0f, 0f, -CS$<>8__locals1.cornerRadius * 2f);
			CS$<>8__locals1.buttonCenter = gameObject19.transform.localPosition;
			CS$<>8__locals1.buttonScale = gameObject19.transform.localScale;
			Main.<CreateMenu>g__CreateButtonCorner|2_1(new Vector3(0f, CS$<>8__locals1.buttonScale.y / 2f - CS$<>8__locals1.cornerRadius * 1.275f, CS$<>8__locals1.buttonScale.z / 2f - CS$<>8__locals1.cornerRadius), "TopFrontCorner", ref CS$<>8__locals1);
			Main.<CreateMenu>g__CreateButtonCorner|2_1(new Vector3(0f, -(CS$<>8__locals1.buttonScale.y / 2f) + CS$<>8__locals1.cornerRadius * 1.275f, CS$<>8__locals1.buttonScale.z / 2f - CS$<>8__locals1.cornerRadius), "BottomFrontCorner", ref CS$<>8__locals1);
			Main.<CreateMenu>g__CreateButtonCorner|2_1(new Vector3(0f, CS$<>8__locals1.buttonScale.y / 2f - CS$<>8__locals1.cornerRadius * 1.275f, -(CS$<>8__locals1.buttonScale.z / 2f) + CS$<>8__locals1.cornerRadius), "TopBackCorner", ref CS$<>8__locals1);
			Main.<CreateMenu>g__CreateButtonCorner|2_1(new Vector3(0f, -(CS$<>8__locals1.buttonScale.y / 2f) + CS$<>8__locals1.cornerRadius * 1.275f, -(CS$<>8__locals1.buttonScale.z / 2f) + CS$<>8__locals1.cornerRadius), "BottomBackCorner", ref CS$<>8__locals1);
			colorChanger = gameObject16.AddComponent<ColorChanger>();
			colorChanger.colorInfo = Settings.buttonColors[0];
			colorChanger.Start();
			text = new GameObject
			{
				transform = 
				{
					parent = Main.canvasObject.transform
				}
			}.AddComponent<Text>();
			text.font = Settings.currentFont;
			text.text = ">";
			text.fontSize = 1;
			text.color = Settings.textColors[0];
			text.alignment = 4;
			text.resizeTextForBestFit = true;
			text.resizeTextMinSize = 0;
			rectTransform = text.GetComponent<RectTransform>();
			rectTransform.localPosition = Vector3.zero;
			rectTransform.sizeDelta = new Vector2(0.2f, 0.03f);
			rectTransform.localPosition = new Vector3(0.064f, -0.188f, 0f);
			rectTransform.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
			ButtonInfo[] array4 = Buttons.buttons[Main.buttonsType].Skip(Main.pageNumber * Settings.buttonsPerPage).Take(Settings.buttonsPerPage).ToArray<ButtonInfo>();
			for (int j = 0; j < array4.Length; j++)
			{
				Main.CreateButton((float)j * 0.1f, array4[j]);
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00005378 File Offset: 0x00003578
		public static void CreateButton(float offset, ButtonInfo method)
		{
			GameObject gameObject = GameObject.CreatePrimitive(3);
			gameObject.layer = 2;
			Object.Destroy(gameObject.GetComponent<Rigidbody>());
			gameObject.GetComponent<BoxCollider>().isTrigger = true;
			gameObject.transform.parent = Main.menu.transform;
			gameObject.transform.rotation = Quaternion.identity;
			gameObject.transform.localScale = new Vector3(0.06f, 0.9f, 0.09f);
			gameObject.transform.localPosition = new Vector3(0.56f, 0f, 0.32f - offset);
			gameObject.GetComponent<Renderer>().enabled = false;
			float num = 0.02f;
			GameObject gameObject2 = GameObject.CreatePrimitive(3);
			gameObject2.GetComponent<Renderer>().enabled = true;
			Object.Destroy(gameObject2.GetComponent<Collider>());
			gameObject2.transform.parent = Main.menu.transform;
			gameObject2.transform.rotation = Quaternion.identity;
			gameObject2.transform.localPosition = gameObject.transform.localPosition;
			gameObject2.transform.localScale = gameObject.transform.localScale + new Vector3(0f, num * -2.55f, 0f);
			gameObject2.GetComponent<Renderer>().material.color = Settings.ButtonColor;
			GameObject gameObject3 = GameObject.CreatePrimitive(3);
			gameObject3.GetComponent<Renderer>().enabled = true;
			Object.Destroy(gameObject3.GetComponent<Collider>());
			gameObject3.transform.parent = Main.menu.transform;
			gameObject3.transform.rotation = Quaternion.identity;
			gameObject3.transform.localPosition = gameObject.transform.localPosition;
			gameObject3.transform.localScale = gameObject.transform.localScale + new Vector3(0f, 0f, -num * 2f);
			gameObject3.GetComponent<Renderer>().material.color = Settings.ButtonColor;
			GameObject gameObject4 = GameObject.CreatePrimitive(2);
			gameObject4.GetComponent<Renderer>().enabled = true;
			Object.Destroy(gameObject4.GetComponent<Collider>());
			gameObject4.transform.parent = Main.menu.transform;
			gameObject4.transform.rotation = Quaternion.identity * Quaternion.Euler(0f, 0f, 90f);
			gameObject4.transform.localPosition = gameObject.transform.localPosition + new Vector3(0f, gameObject.transform.localScale.y / 2f - num * 1.275f, gameObject.transform.localScale.z / 2f - num);
			gameObject4.transform.localScale = new Vector3(num * 2.55f, gameObject.transform.localScale.x / 2f, num * 2f);
			gameObject4.GetComponent<Renderer>().material.color = Settings.ButtonColor;
			GameObject gameObject5 = GameObject.CreatePrimitive(2);
			gameObject5.GetComponent<Renderer>().enabled = true;
			Object.Destroy(gameObject5.GetComponent<Collider>());
			gameObject5.transform.parent = Main.menu.transform;
			gameObject5.transform.rotation = Quaternion.identity * Quaternion.Euler(0f, 0f, 90f);
			gameObject5.transform.localPosition = gameObject.transform.localPosition + new Vector3(0f, -(gameObject.transform.localScale.y / 2f) + num * 1.275f, gameObject.transform.localScale.z / 2f - num);
			gameObject5.transform.localScale = new Vector3(num * 2.55f, gameObject.transform.localScale.x / 2f, num * 2f);
			gameObject5.GetComponent<Renderer>().material.color = Settings.ButtonColor;
			GameObject gameObject6 = GameObject.CreatePrimitive(2);
			gameObject6.GetComponent<Renderer>().enabled = true;
			Object.Destroy(gameObject6.GetComponent<Collider>());
			gameObject6.transform.parent = Main.menu.transform;
			gameObject6.transform.rotation = Quaternion.identity * Quaternion.Euler(0f, 0f, 90f);
			gameObject6.transform.localPosition = gameObject.transform.localPosition + new Vector3(0f, gameObject.transform.localScale.y / 2f - num * 1.275f, -(gameObject.transform.localScale.z / 2f) + num);
			gameObject6.transform.localScale = new Vector3(num * 2.55f, gameObject.transform.localScale.x / 2f, num * 2f);
			gameObject6.GetComponent<Renderer>().material.color = Settings.ButtonColor;
			GameObject gameObject7 = GameObject.CreatePrimitive(2);
			gameObject7.GetComponent<Renderer>().enabled = true;
			Object.Destroy(gameObject7.GetComponent<Collider>());
			gameObject7.transform.parent = Main.menu.transform;
			gameObject7.transform.rotation = Quaternion.identity * Quaternion.Euler(0f, 0f, 90f);
			gameObject7.transform.localPosition = gameObject.transform.localPosition + new Vector3(0f, -(gameObject.transform.localScale.y / 2f) + num * 1.275f, -(gameObject.transform.localScale.z / 2f) + num);
			gameObject7.transform.localScale = new Vector3(num * 2.55f, gameObject.transform.localScale.x / 2f, num * 2f);
			gameObject7.GetComponent<Renderer>().material.color = Settings.ButtonColor;
			gameObject.AddComponent<Button>().relatedText = method.buttonText;
			gameObject.GetComponent<Renderer>().material.color = Settings.ButtonColor;
			GameObject[] array = new GameObject[] { gameObject2, gameObject3, gameObject4, gameObject5, gameObject6, gameObject7 };
			ColorChanger colorChanger = gameObject.AddComponent<ColorChanger>();
			bool enabled = method.enabled;
			if (enabled)
			{
				colorChanger.colorInfo = Settings.buttonColors[1];
			}
			else
			{
				colorChanger.colorInfo = Settings.buttonColors[0];
			}
			colorChanger.Start();
			Text text = new GameObject
			{
				transform = 
				{
					parent = Main.canvasObject.transform
				}
			}.AddComponent<Text>();
			text.font = Settings.currentFont;
			text.text = method.buttonText;
			bool flag = method.overlapText != null;
			if (flag)
			{
				text.text = method.overlapText;
			}
			text.supportRichText = true;
			text.fontSize = 1;
			bool enabled2 = method.enabled;
			if (enabled2)
			{
				text.color = Settings.textColors[1];
			}
			else
			{
				text.color = Settings.textColors[0];
			}
			text.alignment = 4;
			text.fontStyle = 0;
			text.resizeTextForBestFit = true;
			text.resizeTextMinSize = 0;
			RectTransform component = text.GetComponent<RectTransform>();
			component.localPosition = Vector3.zero;
			component.sizeDelta = new Vector2(0.2f, 0.03f);
			component.localPosition = new Vector3(0.064f, 0f, 0.125f - offset / 2.6f);
			component.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00005B80 File Offset: 0x00003D80
		public static void RecreateMenu()
		{
			bool flag = Main.menu != null;
			if (flag)
			{
				Object.Destroy(Main.menu);
				Main.menu = null;
				Main.CreateMenu();
				Main.RecenterMenu(Settings.rightHanded, false);
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00005BC4 File Offset: 0x00003DC4
		public static void RecenterMenu(bool isRightHanded, bool isKeyboardCondition)
		{
			bool flag = !isKeyboardCondition;
			if (flag)
			{
				bool flag2 = !isRightHanded;
				if (flag2)
				{
					Main.menu.transform.position = GorillaTagger.Instance.leftHandTransform.position;
					Main.menu.transform.rotation = GorillaTagger.Instance.leftHandTransform.rotation;
				}
				else
				{
					Main.menu.transform.position = GorillaTagger.Instance.rightHandTransform.position;
					Vector3 vector = GorillaTagger.Instance.rightHandTransform.rotation.eulerAngles;
					vector += new Vector3(0f, 0f, 180f);
					Main.menu.transform.rotation = Quaternion.Euler(vector);
				}
			}
			else
			{
				try
				{
					Main.TPC = GameObject.Find("Player Objects/Third Person Camera/Shoulder Camera").GetComponent<Camera>();
				}
				catch
				{
				}
				bool flag3 = Main.TPC != null;
				if (flag3)
				{
					Main.TPC.transform.position = new Vector3(-999f, -999f, -999f);
					Main.TPC.transform.rotation = Quaternion.identity;
					GameObject gameObject = GameObject.CreatePrimitive(3);
					gameObject.transform.localScale = new Vector3(10f, 10f, 0.01f);
					gameObject.transform.transform.position = Main.TPC.transform.position + Main.TPC.transform.forward;
					gameObject.GetComponent<Renderer>().material.color = new Color32((byte)(Settings.backgroundColor.colors[0].color.r * 50f), (byte)(Settings.backgroundColor.colors[0].color.g * 50f), (byte)(Settings.backgroundColor.colors[0].color.b * 50f), byte.MaxValue);
					Object.Destroy(gameObject, Time.deltaTime);
					Main.menu.transform.parent = Main.TPC.transform;
					Main.menu.transform.position = Main.TPC.transform.position + Vector3.Scale(Main.TPC.transform.forward, new Vector3(0.5f, 0.5f, 0.5f)) + Vector3.Scale(Main.TPC.transform.up, new Vector3(-0.02f, -0.02f, -0.02f));
					Vector3 eulerAngles = Main.TPC.transform.rotation.eulerAngles;
					eulerAngles..ctor(eulerAngles.x - 90f, eulerAngles.y + 90f, eulerAngles.z);
					Main.menu.transform.rotation = Quaternion.Euler(eulerAngles);
					bool flag4 = Main.reference != null;
					if (flag4)
					{
						bool isPressed = Mouse.current.leftButton.isPressed;
						if (isPressed)
						{
							Ray ray = Main.TPC.ScreenPointToRay(Mouse.current.position.ReadValue());
							RaycastHit raycastHit;
							bool flag5 = Physics.Raycast(ray, ref raycastHit, 100f);
							bool flag6 = flag5;
							if (flag6)
							{
								Button component = raycastHit.transform.gameObject.GetComponent<Button>();
								bool flag7 = component != null;
								if (flag7)
								{
									component.OnTriggerEnter(Main.buttonCollider);
								}
							}
						}
						else
						{
							Main.reference.transform.position = new Vector3(999f, -999f, -999f);
						}
					}
				}
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00005FB0 File Offset: 0x000041B0
		public static void CreateReference(bool isRightHanded)
		{
			Main.reference = GameObject.CreatePrimitive(0);
			if (isRightHanded)
			{
				Main.reference.transform.parent = GorillaTagger.Instance.leftHandTransform;
			}
			else
			{
				Main.reference.transform.parent = GorillaTagger.Instance.rightHandTransform;
			}
			Main.reference.GetComponent<Renderer>().material.color = Settings.backgroundColor.colors[0].color;
			Main.reference.transform.localPosition = new Vector3(0f, -0f, 0.1f);
			Main.reference.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
			Main.buttonCollider = Main.reference.GetComponent<SphereCollider>();
			ColorChanger colorChanger = Main.reference.AddComponent<ColorChanger>();
			colorChanger.colorInfo = Settings.backgroundColor;
			colorChanger.Start();
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000060A8 File Offset: 0x000042A8
		public static void Toggle(string buttonText)
		{
			int num = (Buttons.buttons[Main.buttonsType].Length + Settings.buttonsPerPage - 1) / Settings.buttonsPerPage - 1;
			bool flag = buttonText == "PreviousPage";
			if (flag)
			{
				Main.pageNumber--;
				bool flag2 = Main.pageNumber < 0;
				if (flag2)
				{
					Main.pageNumber = num;
				}
			}
			else
			{
				bool flag3 = buttonText == "NextPage";
				if (flag3)
				{
					Main.pageNumber++;
					bool flag4 = Main.pageNumber > num;
					if (flag4)
					{
						Main.pageNumber = 0;
					}
				}
				else
				{
					ButtonInfo index = Main.GetIndex(buttonText);
					bool flag5 = index != null;
					if (flag5)
					{
						bool isTogglable = index.isTogglable;
						if (isTogglable)
						{
							index.enabled = !index.enabled;
							bool enabled = index.enabled;
							if (enabled)
							{
								NotifiLib.SendNotification("<color=grey>[</color><color=green>ENABLE</color><color=grey>]</color> " + index.toolTip);
								bool flag6 = index.enableMethod != null;
								if (flag6)
								{
									try
									{
										index.enableMethod();
									}
									catch
									{
									}
								}
							}
							else
							{
								NotifiLib.SendNotification("<color=grey>[</color><color=red>DISABLE</color><color=grey>]</color> " + index.toolTip);
								bool flag7 = index.disableMethod != null;
								if (flag7)
								{
									try
									{
										index.disableMethod();
									}
									catch
									{
									}
								}
							}
						}
						else
						{
							NotifiLib.SendNotification("<color=grey>[</color><color=green>ENABLE</color><color=grey>]</color> " + index.toolTip);
							bool flag8 = index.method != null;
							if (flag8)
							{
								try
								{
									index.method();
								}
								catch
								{
								}
							}
						}
					}
					else
					{
						Debug.LogError(buttonText + " does not exist");
					}
				}
			}
			Main.RecreateMenu();
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000062A0 File Offset: 0x000044A0
		public static GradientColorKey[] GetSolidGradient(Color color)
		{
			return new GradientColorKey[]
			{
				new GradientColorKey(color, 0f),
				new GradientColorKey(color, 1f)
			};
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000062DC File Offset: 0x000044DC
		public static ButtonInfo GetIndex(string buttonText)
		{
			foreach (ButtonInfo[] array in Buttons.buttons)
			{
				foreach (ButtonInfo buttonInfo in array)
				{
					bool flag = buttonInfo.buttonText == buttonText;
					if (flag)
					{
						return buttonInfo;
					}
				}
			}
			return null;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00006344 File Offset: 0x00004544
		private static void Init()
		{
			Main.MainCamera = GameObject.Find("Player/GorillaPlayer/TurnParent/Main Camera");
			Main.HUDObj = new GameObject();
			Main.HUDObj2 = new GameObject();
			Main.HUDObj2.name = "NOTIFICATIONLIB_HUD_OBJ";
			Main.HUDObj.name = "NOTIFICATIONLIB_HUD_OBJ";
			Main.HUDObj.AddComponent<Canvas>();
			Main.HUDObj.AddComponent<CanvasScaler>();
			Main.HUDObj.AddComponent<GraphicRaycaster>();
			Main.HUDObj.GetComponent<Canvas>().enabled = true;
			Main.HUDObj.GetComponent<Canvas>().renderMode = 2;
			Main.HUDObj.GetComponent<Canvas>().worldCamera = Main.MainCamera.GetComponent<Camera>();
			Main.HUDObj.GetComponent<RectTransform>().sizeDelta = new Vector2(5f, 5f);
			Main.HUDObj.GetComponent<RectTransform>().position = new Vector3(Main.MainCamera.transform.position.x, Main.MainCamera.transform.position.y, Main.MainCamera.transform.position.z);
			Main.HUDObj2.transform.position = new Vector3(Main.MainCamera.transform.position.x, Main.MainCamera.transform.position.y, Main.MainCamera.transform.position.z - 4.6f);
			Main.HUDObj.transform.parent = Main.HUDObj2.transform;
			Main.HUDObj.GetComponent<RectTransform>().localPosition = new Vector3(0f, 0f, 1.6f);
			Vector3 eulerAngles = Main.HUDObj.GetComponent<RectTransform>().rotation.eulerAngles;
			eulerAngles.y = -270f;
			Main.HUDObj.transform.localScale = new Vector3(1f, 1f, 1f);
			Main.HUDObj.GetComponent<RectTransform>().rotation = Quaternion.Euler(eulerAngles);
			Main.Testtext = new GameObject
			{
				transform = 
				{
					parent = Main.HUDObj.transform
				}
			}.AddComponent<Text>();
			Main.Testtext.text = "";
			Main.Testtext.fontSize = 10;
			Main.Testtext.font = GameObject.Find("Level/forest/lower level/UI/Tree Room Texts/COC Text").GetComponent<Text>().font;
			Main.Testtext.rectTransform.sizeDelta = new Vector2(260f, 70f);
			Main.Testtext.alignment = 6;
			Main.Testtext.rectTransform.localScale = new Vector3(0.01f, 0.01f, 1f);
			Main.Testtext.rectTransform.localPosition = new Vector3(-1.5f, -0.9f, -0.6f);
			Main.Testtext.material = Main.AlertText;
			Main.NotifiText = Main.Testtext;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00006644 File Offset: 0x00004844
		public static void SendNotification(string NotificationText)
		{
			bool flag = !Settings.disableNotifications && Main.IsEnabled;
			if (flag)
			{
				bool flag2 = !NotificationText.Contains(Environment.NewLine);
				if (flag2)
				{
					NotificationText += Environment.NewLine;
				}
				Main.NotifiText.text = Main.NotifiText.text + NotificationText;
				Main.PreviousNotifi = NotificationText;
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000066AC File Offset: 0x000048AC
		public static void ChangeName(string PlayerName)
		{
			PhotonNetwork.LocalPlayer.NickName = PlayerName;
			PhotonNetwork.NickName = PlayerName;
			PlayerPrefs.SetString("playerName", PlayerName);
			GorillaComputer.instance.currentName = PlayerName;
			GorillaComputer.instance.offlineVRRigNametagText.text = PlayerName;
			PlayerPrefs.Save();
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000066FC File Offset: 0x000048FC
		public static void ChangeColor(Color color)
		{
			bool inRoom = PhotonNetwork.InRoom;
			if (inRoom)
			{
				bool flag = GorillaComputer.instance.friendJoinCollider.playerIDsCurrentlyTouching.Contains(PhotonNetwork.LocalPlayer.UserId);
				if (flag)
				{
					PlayerPrefs.SetFloat("redValue", Mathf.Clamp(color.r, 0f, 1f));
					PlayerPrefs.SetFloat("greenValue", Mathf.Clamp(color.g, 0f, 1f));
					PlayerPrefs.SetFloat("blueValue", Mathf.Clamp(color.b, 0f, 1f));
					GorillaTagger.Instance.UpdateColor(color.r, color.g, color.b);
					PlayerPrefs.Save();
					GorillaTagger.Instance.offlineVRRig.InitializeNoobMaterial(color.r, color.g, color.b, Main.nall);
					GorillaTagger.Instance.myVRRig.InitializeNoobMaterial(color.r, color.g, color.b, Main.nall);
				}
			}
			else
			{
				PlayerPrefs.SetFloat("redValue", Mathf.Clamp(color.r, 0f, 1f));
				PlayerPrefs.SetFloat("greenValue", Mathf.Clamp(color.g, 0f, 1f));
				PlayerPrefs.SetFloat("blueValue", Mathf.Clamp(color.b, 0f, 1f));
				GorillaTagger.Instance.UpdateColor(color.r, color.g, color.b);
				PlayerPrefs.Save();
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00006924 File Offset: 0x00004B24
		[CompilerGenerated]
		internal static void <CreateMenu>g__CreateCorner|2_0(Vector3 offset, string name, ref Main.<>c__DisplayClass2_0 A_2)
		{
			GameObject gameObject = GameObject.CreatePrimitive(2);
			Object.Destroy(gameObject.GetComponent<Collider>());
			gameObject.name = name;
			gameObject.GetComponent<Renderer>().material.color = Settings.ButtonColor;
			gameObject.transform.parent = Main.menu.transform;
			gameObject.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
			gameObject.transform.localPosition = A_2.center + offset;
			gameObject.transform.localScale = new Vector3(A_2.bevel * 2.55f, A_2.scale.x / 2f, A_2.bevel * 2f);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000069EC File Offset: 0x00004BEC
		[CompilerGenerated]
		internal static void <CreateMenu>g__CreateButtonCorner|2_1(Vector3 offset, string cornerName, ref Main.<>c__DisplayClass2_0 A_2)
		{
			GameObject gameObject = GameObject.CreatePrimitive(2);
			Object.Destroy(gameObject.GetComponent<Collider>());
			gameObject.name = cornerName;
			gameObject.GetComponent<Renderer>().material.color = Settings.ButtonColor;
			gameObject.transform.parent = Main.menu.transform;
			gameObject.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
			gameObject.transform.localPosition = A_2.buttonCenter + offset;
			gameObject.transform.localScale = new Vector3(A_2.cornerRadius * 2.55f, A_2.buttonScale.x / 2f, A_2.cornerRadius * 2f);
		}

		// Token: 0x04000023 RID: 35
		public static float colorChangerDelay = 0f;

		// Token: 0x04000024 RID: 36
		public static GameObject menu;

		// Token: 0x04000025 RID: 37
		public static GameObject menuBackground;

		// Token: 0x04000026 RID: 38
		public static GameObject reference;

		// Token: 0x04000027 RID: 39
		public static GameObject canvasObject;

		// Token: 0x04000028 RID: 40
		public static SphereCollider buttonCollider;

		// Token: 0x04000029 RID: 41
		public static Camera TPC;

		// Token: 0x0400002A RID: 42
		public static Text fpsObject;

		// Token: 0x0400002B RID: 43
		public static VRRig whoCopy = null;

		// Token: 0x0400002C RID: 44
		public static bool isCopying = false;

		// Token: 0x0400002D RID: 45
		public static bool ThickMenu = false;

		// Token: 0x0400002E RID: 46
		public static float beesDelay = 0f;

		// Token: 0x0400002F RID: 47
		public static GameObject CheckPoint;

		// Token: 0x04000030 RID: 48
		public static Vector3 pointerOffset = new Vector3(0f, -0.1f, 0f);

		// Token: 0x04000031 RID: 49
		public static bool shinymenu = false;

		// Token: 0x04000032 RID: 50
		public static int pointerIndex = 0;

		// Token: 0x04000033 RID: 51
		private static GameObject MainCamera;

		// Token: 0x04000034 RID: 52
		private static GameObject HUDObj;

		// Token: 0x04000035 RID: 53
		private static GameObject HUDObj2;

		// Token: 0x04000036 RID: 54
		private static Text Testtext;

		// Token: 0x04000037 RID: 55
		private static Material AlertText = new Material(Shader.Find("GUI/Text Shader"));

		// Token: 0x04000038 RID: 56
		private static Text NotifiText;

		// Token: 0x04000039 RID: 57
		public static bool IsEnabled = true;

		// Token: 0x0400003A RID: 58
		public static int pageNumber = 0;

		// Token: 0x0400003B RID: 59
		public static int buttonsType = 0;

		// Token: 0x0400003C RID: 60
		private static PhotonMessageInfo nall;

		// Token: 0x0400003D RID: 61
		public static string PreviousNotifi;

		// Token: 0x0400003E RID: 62
		internal static VRRig currentvrrig;
	}
}

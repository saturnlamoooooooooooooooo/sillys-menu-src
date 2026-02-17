using System;
using SaturnTemp.Classes;
using SaturnTemp.Mods;

namespace SaturnTemp.Menu
{
	// Token: 0x0200000B RID: 11
	internal class Buttons
	{
		// Token: 0x04000022 RID: 34
		public static ButtonInfo[][] buttons = new ButtonInfo[][]
		{
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Settings",
					method = delegate
					{
						SettingsMods.EnterSettings();
					},
					isTogglable = false,
					toolTip = "Opens the main settings page for the menu."
				},
				new ButtonInfo
				{
					buttonText = "Movement",
					method = delegate
					{
						MovementMods.EnterMovement();
					},
					isTogglable = false,
					toolTip = "Opens the main Movement Mods page for the menu."
				},
				new ButtonInfo
				{
					buttonText = "Fun",
					method = delegate
					{
						Fun.EnterFun();
					},
					isTogglable = false,
					toolTip = "Opens the main Fun Mods page for the menu."
				},
				new ButtonInfo
				{
					buttonText = "OP",
					method = delegate
					{
						SettingsMods.EnterOp();
					},
					isTogglable = false,
					toolTip = "Opens the main Fun Mods page for the menu."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "<color=red>Exit</color>",
					method = delegate
					{
						Global.ReturnHome();
					},
					isTogglable = false,
					toolTip = "Returns to the main page of the menu."
				},
				new ButtonInfo
				{
					buttonText = "Menu",
					method = delegate
					{
						SettingsMods.MenuSettings();
					},
					isTogglable = false,
					toolTip = "Opens the settings for the menu."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "<color=red>Exit</color>",
					method = delegate
					{
						SettingsMods.EnterSettings();
					},
					isTogglable = false,
					toolTip = "Returns to the main settings page for the menu."
				},
				new ButtonInfo
				{
					buttonText = "Right Hand",
					enableMethod = delegate
					{
						SettingsMods.RightHand();
					},
					disableMethod = delegate
					{
						SettingsMods.LeftHand();
					},
					toolTip = "Puts the menu on your right hand."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "<color=red>Exit</color>",
					method = delegate
					{
						SettingsMods.EnterSettings();
					},
					isTogglable = false,
					toolTip = "Returns to the main settings page for the menu."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "<color=red>Exit</color>",
					method = delegate
					{
						SettingsMods.MenuSettings();
					},
					isTogglable = false,
					toolTip = "Opens the settings for the menu."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "<color=red>Exit</color>",
					method = delegate
					{
						Global.ReturnHome();
					},
					isTogglable = false,
					toolTip = "Returns to the main page of the menu."
				},
				new ButtonInfo
				{
					buttonText = "Longarms",
					method = delegate
					{
						MovementMods.LongArms();
					},
					isTogglable = false,
					toolTip = "Now your tall."
				},
				new ButtonInfo
				{
					buttonText = "Reset Arms",
					method = delegate
					{
						MovementMods.ResetArms();
					},
					isTogglable = false,
					toolTip = "Now your Short."
				},
				new ButtonInfo
				{
					buttonText = "Grow Arms",
					method = delegate
					{
						MovementMods.growlongarms();
					},
					isTogglable = true,
					toolTip = "Now your Taller."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Monke",
					method = delegate
					{
						MovementMods.GhostMonke();
					},
					isTogglable = true,
					toolTip = "PBBV."
				},
				new ButtonInfo
				{
					buttonText = "Noclip",
					method = delegate
					{
						MovementMods.Noclip();
					},
					isTogglable = true,
					toolTip = "Backrooms?"
				},
				new ButtonInfo
				{
					buttonText = "(LT) Hand Fly",
					method = delegate
					{
						MovementMods.TriggerFly();
					},
					isTogglable = true,
					toolTip = "Mom look!"
				},
				new ButtonInfo
				{
					buttonText = "(X) Head Fly",
					method = delegate
					{
						MovementMods.Fly();
					},
					isTogglable = true,
					toolTip = "Mom look again!"
				},
				new ButtonInfo
				{
					buttonText = "(X) Noclip Fly",
					method = delegate
					{
						MovementMods.NoclipFly();
					},
					isTogglable = true,
					toolTip = "Backrooms cheats."
				},
				new ButtonInfo
				{
					buttonText = "No tag freeze",
					method = delegate
					{
						MovementMods.NoTagFreeze();
					},
					isTogglable = true,
					toolTip = "Haha I dont freeze."
				},
				new ButtonInfo
				{
					buttonText = "Speed ",
					method = delegate
					{
						MovementMods.SpeedBoost();
					},
					isTogglable = true,
					toolTip = "Gas Gas Gas!"
				},
				new ButtonInfo
				{
					buttonText = "Up N Down",
					method = delegate
					{
						MovementMods.UpAndDown();
					},
					isTogglable = true,
					toolTip = "Anime?"
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "<color=red>Exit</color>",
					method = delegate
					{
						Global.ReturnHome();
					},
					isTogglable = false,
					toolTip = "Returns to the main page of the menu."
				},
				new ButtonInfo
				{
					buttonText = "Cube Spam",
					method = delegate
					{
						FunMods.CubeSpam();
					},
					isTogglable = true,
					toolTip = "I like cubes"
				},
				new ButtonInfo
				{
					buttonText = "Ball Spam",
					method = delegate
					{
						FunMods.BallSpam();
					},
					isTogglable = true,
					toolTip = "My balls itch"
				},
				new ButtonInfo
				{
					buttonText = "Cylinder Spam",
					method = delegate
					{
						FunMods.CylinderSpam();
					},
					isTogglable = true,
					toolTip = "PURPLE"
				},
				new ButtonInfo
				{
					buttonText = "Target Spam",
					method = delegate
					{
						FunMods.StickyTargetSpam();
					},
					isTogglable = true,
					toolTip = "Pew"
				},
				new ButtonInfo
				{
					buttonText = "(M?) Vibrate All",
					method = delegate
					{
						FunMods.AllVibrate();
					},
					isTogglable = true,
					toolTip = "Toy heh"
				},
				new ButtonInfo
				{
					buttonText = "No Name",
					method = delegate
					{
						FunMods.NoName();
					},
					isTogglable = false,
					toolTip = "Spy Man"
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "<color=red>Exit</color>",
					method = delegate
					{
						Global.ReturnHome();
					},
					isTogglable = false,
					toolTip = "Returns to the main page of the menu."
				},
				new ButtonInfo
				{
					buttonText = "(SS) Give all Cosmetics",
					method = delegate
					{
						OPMods.AllCosmetics();
					},
					isTogglable = false,
					toolTip = "Cosmeicx but ss."
				},
				new ButtonInfo
				{
					buttonText = "Destroy all",
					method = delegate
					{
						OPMods.DestroyAll();
					},
					isTogglable = true,
					toolTip = "Laggy."
				},
				new ButtonInfo
				{
					buttonText = "Kick All",
					method = delegate
					{
						OPMods.KickAll();
					},
					isTogglable = true,
					toolTip = "Super Laggy!"
				},
				new ButtonInfo
				{
					buttonText = "Tag All",
					method = delegate
					{
						OPMods.TagAll();
					},
					isTogglable = true,
					toolTip = "HAHA."
				},
				new ButtonInfo
				{
					buttonText = "(M?) Slow All",
					method = delegate
					{
						OPMods.AllSlow();
					},
					isTogglable = true,
					toolTip = "HAHA again."
				},
				new ButtonInfo
				{
					buttonText = "Mat All",
					method = delegate
					{
						OPMods.MatAll();
					},
					isTogglable = true,
					toolTip = "Who did that?"
				},
				new ButtonInfo
				{
					buttonText = "Set Master V1",
					method = delegate
					{
						OPMods.SetMaster();
					},
					isTogglable = false,
					toolTip = "Sets you as master client"
				},
				new ButtonInfo
				{
					buttonText = "Set Master V2",
					method = delegate
					{
						OPMods.SetMasterV2();
					},
					isTogglable = true,
					toolTip = "Sets you as master client but better"
				}
			}
		};
	}
}

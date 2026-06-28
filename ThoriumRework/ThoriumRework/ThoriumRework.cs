using System;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumRework.Projectiles;

namespace ThoriumRework;

public class ThoriumRework : Mod
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static hook_GetProjectileDesiredShader _003C_003E9__3_0;

		public static hook_DashMovement _003C_003E9__3_1;

		internal int _003CLoad_003Eb__3_0(orig_GetProjectileDesiredShader orig, Projectile self)
		{
			if (self.owner != 255)
			{
				if (self.ModProjectile is QueenJellyPin)
				{
					return Main.player[self.owner].cFace;
				}
				if (self.ModProjectile is BandofCratons)
				{
					return Main.player[self.owner].cHandOn;
				}
				if (self.ModProjectile is BannerofWar)
				{
					return Main.player[self.owner].cBack;
				}
			}
			return orig.Invoke(self);
		}

		internal void _003CLoad_003Eb__3_1(orig_DashMovement orig, Player self)
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			if (self.dash == 2 && self.eocDash > 0 && self.GetModPlayer<ThoriumPlayer>().championsRebuttal)
			{
				if (self.eocHit < 0)
				{
					Vector2 oldVel = ((Entity)self).velocity;
					self.GetDamage(DamageClass.Melee).Flat += 15f;
					orig.Invoke(self);
					self.GetDamage(DamageClass.Melee).Flat -= 15f;
					if (self.eocHit >= 0)
					{
						((Entity)self).velocity = oldVel;
						self.GiveImmuneTimeForCollisionAttack(40);
						if (Main.myPlayer == ((Entity)self).whoAmI)
						{
							NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((Entity)self).GetSource_OnHit((Entity)(object)Main.npc[self.eocHit], (string)null), ((Entity)Main.npc[self.eocHit]).Center, ((Entity)self).velocity * 0f, ModContent.ProjectileType<ChampionsRebuttal>(), 45, 0f, ((Entity)self).whoAmI, (float)self.eocHit, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
						}
						ThoriumPlayer modPlayer = self.GetModPlayer<ThoriumPlayer>();
						modPlayer.championDamage += 90;
						CombatText.NewText(((Entity)self).Hitbox, new Color(255, 100, 50), "+" + 90, false, true);
					}
				}
				else
				{
					orig.Invoke(self);
					if ((self.controlLeft && !(((Entity)self).velocity.X >= 0f)) || (self.controlRight && !(((Entity)self).velocity.X <= 0f)))
					{
						((Entity)self).velocity.X *= 0.95f;
					}
				}
			}
			else
			{
				orig.Invoke(self);
			}
		}
	}

	internal static bool actuallyKilledForgottenOne;

	internal static Texture2D[] lichP1;

	internal static Texture2D[] lichP2;

	public static bool Enabled
	{
		get
		{
			bool active = false;
			if (ModContent.GetInstance<CompatConfig>().eternityModeOnly)
			{
				Mod FargoSouls = default(Mod);
				bool em = default(bool);
				int num;
				if (ModLoader.TryGetMod("FargowiltasSouls", ref FargoSouls))
				{
					object obj = FargoSouls.Call(new object[1] { "EternityMode" });
					if (obj is bool)
					{
						em = (bool)obj;
						num = 1;
					}
					else
					{
						num = 0;
					}
				}
				else
				{
					num = 0;
				}
				active = (byte)((uint)num & (em ? 1u : 0u)) != 0;
			}
			if (!active && ModContent.GetInstance<CompatConfig>().infernumModeOnly)
			{
				Mod Infernum = default(Mod);
				bool im = default(bool);
				int num2;
				if (ModLoader.TryGetMod("InfernumMode", ref Infernum))
				{
					object obj = Infernum.Call(new object[1] { "GetInfernumActive" });
					if (obj is bool)
					{
						im = (bool)obj;
						num2 = 1;
					}
					else
					{
						num2 = 0;
					}
				}
				else
				{
					num2 = 0;
				}
				active = (byte)((uint)num2 & (im ? 1u : 0u)) != 0;
			}
			return active;
		}
	}

	public static bool Disabled
	{
		get
		{
			bool active = false;
			if (ModContent.GetInstance<CompatConfig>().eternityModeOnly)
			{
				Mod FargoSouls = default(Mod);
				active = ModLoader.TryGetMod("FargowiltasSouls", ref FargoSouls) && FargoSouls.Call(new object[1] { "EternityMode" }) is bool em && !em;
			}
			if (!active && ModContent.GetInstance<CompatConfig>().infernumModeOnly)
			{
				Mod Infernum = default(Mod);
				active = ModLoader.TryGetMod("InfernumMode", ref Infernum) && Infernum.Call(new object[1] { "GetInfernumActive" }) is bool im && !im;
			}
			return active;
		}
	}

	public static bool TerminalLucidity
	{
		get
		{
			if (Main.netMode != 0)
			{
				return false;
			}
			Mod Calamity = default(Mod);
			Mod FargoSouls = default(Mod);
			switch (ModContent.GetInstance<ReworkTogglesConfig>().terminalLucidity)
			{
			case 0:
			{
				bool br = default(bool);
				int num8;
				if (ModLoader.TryGetMod("CalamityMod", ref Calamity))
				{
					object obj = Calamity.Call(new object[2] { "GetDifficultyActive", "BossRush" });
					if (obj is bool)
					{
						br = (bool)obj;
						num8 = 1;
					}
					else
					{
						num8 = 0;
					}
				}
				else
				{
					num8 = 0;
				}
				return (byte)((uint)num8 & (br ? 1u : 0u)) != 0;
			}
			default:
				return true;
			case 2:
				if (!Main.masterMode)
				{
					bool rv = default(bool);
					int num7;
					if (ModLoader.TryGetMod("CalamityMod", ref Calamity))
					{
						object obj = Calamity.Call(new object[2] { "GetDifficultyActive", "Revengeance" });
						if (obj is bool)
						{
							rv = (bool)obj;
							num7 = 1;
						}
						else
						{
							num7 = 0;
						}
					}
					else
					{
						num7 = 0;
					}
					return (byte)((uint)num7 & (rv ? 1u : 0u)) != 0;
				}
				return true;
			case 3:
				if (!Main.getGoodWorld)
				{
					bool dm = default(bool);
					int num5;
					if (ModLoader.TryGetMod("CalamityMod", ref Calamity))
					{
						object obj = Calamity.Call(new object[2] { "GetDifficultyActive", "Death" });
						if (obj is bool)
						{
							dm = (bool)obj;
							num5 = 1;
						}
						else
						{
							num5 = 0;
						}
					}
					else
					{
						num5 = 0;
					}
					if (((uint)num5 & (dm ? 1u : 0u)) == 0)
					{
						bool em = default(bool);
						int num6;
						if (ModLoader.TryGetMod("FargowiltasSouls", ref FargoSouls))
						{
							object obj = FargoSouls.Call(new object[1] { "EternityMode" });
							if (obj is bool)
							{
								em = (bool)obj;
								num6 = 1;
							}
							else
							{
								num6 = 0;
							}
						}
						else
						{
							num6 = 0;
						}
						return (byte)((uint)num6 & (em ? 1u : 0u)) != 0;
					}
				}
				return true;
			case 4:
				if (!Main.zenithWorld)
				{
					Mod Infernum = default(Mod);
					bool im = default(bool);
					int num;
					if (ModLoader.TryGetMod("InfernumMode", ref Infernum))
					{
						object obj = Infernum.Call(new object[1] { "GetInfernumActive" });
						if (obj is bool)
						{
							im = (bool)obj;
							num = 1;
						}
						else
						{
							num = 0;
						}
					}
					else
					{
						num = 0;
					}
					if (((uint)num & (im ? 1u : 0u)) == 0)
					{
						if (ModLoader.TryGetMod("FargowiltasSouls", ref FargoSouls))
						{
							object obj = FargoSouls.Call(new object[1] { "MasochistModeReal" });
							bool mm = default(bool);
							int num2;
							if (obj is bool)
							{
								mm = (bool)obj;
								num2 = 1;
							}
							else
							{
								num2 = 0;
							}
							if (((uint)num2 & (mm ? 1u : 0u)) != 0)
							{
								return true;
							}
						}
						bool edm = default(bool);
						int num3;
						if (ModLoader.TryGetMod("CalamityMod", ref Calamity))
						{
							object obj = Calamity.Call(new object[2] { "GetDifficultyActive", "Death" });
							if (obj is bool)
							{
								edm = (bool)obj;
								num3 = 1;
							}
							else
							{
								num3 = 0;
							}
						}
						else
						{
							num3 = 0;
						}
						bool dem = default(bool);
						int num4;
						if (((uint)num3 & (edm ? 1u : 0u)) != 0)
						{
							object obj = FargoSouls.Call(new object[1] { "EternityMode" });
							if (obj is bool)
							{
								dem = (bool)obj;
								num4 = 1;
							}
							else
							{
								num4 = 0;
							}
						}
						else
						{
							num4 = 0;
						}
						return (byte)((uint)num4 & (dem ? 1u : 0u)) != 0;
					}
				}
				return true;
			}
		}
	}

	public override void Load()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		if (ModLoader.HasMod("FargowiltasSouls") && ModContent.GetInstance<CompatConfig>().eternityModeOnly && ModContent.GetInstance<CompatConfig>().extraItems)
		{
			object obj = _003C_003Ec._003C_003E9__3_0;
			if (obj == null)
			{
				hook_GetProjectileDesiredShader val = delegate(orig_GetProjectileDesiredShader orig, Projectile self)
				{
					if (self.owner != 255)
					{
						if (self.ModProjectile is QueenJellyPin)
						{
							return Main.player[self.owner].cFace;
						}
						if (self.ModProjectile is BandofCratons)
						{
							return Main.player[self.owner].cHandOn;
						}
						if (self.ModProjectile is BannerofWar)
						{
							return Main.player[self.owner].cBack;
						}
					}
					return orig.Invoke(self);
				};
				_003C_003Ec._003C_003E9__3_0 = val;
				obj = (object)val;
			}
			On_Main.GetProjectileDesiredShader += (hook_GetProjectileDesiredShader)obj;
		}
		if (!ModContent.GetInstance<ItemReworksConfig>().ChampionsRebuttal)
		{
			return;
		}
		object obj2 = _003C_003Ec._003C_003E9__3_1;
		if (obj2 == null)
		{
			hook_DashMovement val2 = delegate(orig_DashMovement orig, Player self)
			{
				//IL_0035: Unknown result type (might be due to invalid IL or missing references)
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				//IL_007f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0080: Unknown result type (might be due to invalid IL or missing references)
				//IL_0127: Unknown result type (might be due to invalid IL or missing references)
				//IL_0135: Unknown result type (might be due to invalid IL or missing references)
				//IL_00be: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
				if (self.dash == 2 && self.eocDash > 0 && self.GetModPlayer<ThoriumPlayer>().championsRebuttal)
				{
					if (self.eocHit < 0)
					{
						Vector2 velocity = ((Entity)self).velocity;
						self.GetDamage(DamageClass.Melee).Flat += 15f;
						orig.Invoke(self);
						self.GetDamage(DamageClass.Melee).Flat -= 15f;
						if (self.eocHit >= 0)
						{
							((Entity)self).velocity = velocity;
							self.GiveImmuneTimeForCollisionAttack(40);
							if (Main.myPlayer == ((Entity)self).whoAmI)
							{
								NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((Entity)self).GetSource_OnHit((Entity)(object)Main.npc[self.eocHit], (string)null), ((Entity)Main.npc[self.eocHit]).Center, ((Entity)self).velocity * 0f, ModContent.ProjectileType<ChampionsRebuttal>(), 45, 0f, ((Entity)self).whoAmI, (float)self.eocHit, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
							}
							ThoriumPlayer modPlayer = self.GetModPlayer<ThoriumPlayer>();
							modPlayer.championDamage += 90;
							CombatText.NewText(((Entity)self).Hitbox, new Color(255, 100, 50), "+" + 90, false, true);
						}
					}
					else
					{
						orig.Invoke(self);
						if ((self.controlLeft && !(((Entity)self).velocity.X >= 0f)) || (self.controlRight && !(((Entity)self).velocity.X <= 0f)))
						{
							((Entity)self).velocity.X *= 0.95f;
						}
					}
				}
				else
				{
					orig.Invoke(self);
				}
			};
			_003C_003Ec._003C_003E9__3_1 = val2;
			obj2 = (object)val2;
		}
		On_Player.DashMovement += (hook_DashMovement)obj2;
	}

	public override void Unload()
	{
		lichP1 = null;
		lichP2 = null;
	}

	public override object Call(params object[] args)
	{
		_ = args.Length;
		Array.Resize(ref args, 4);
		string callType = args[0] as string;
		switch (callType)
		{
		default:
			throw new Exception("Call Error: Call type \"" + callType + "\" does not exist.");
		case "GetActiveAccessories":
			if (args[2] is string s3)
			{
				object obj2 = args[1];
				Player player2 = (Player)((obj2 is Player) ? obj2 : null);
				if (player2 != null)
				{
					return handleExtrasGetter(player2, s3);
				}
				if (args[1] is int i2)
				{
					return handleExtrasGetter(Main.player[i2], s3);
				}
				throw new Exception("Call Error: Parameter 2 of \"GetActiveAccessories\" must be an instance of Terraria.Player or a whoAmI index!");
			}
			throw new Exception("Call Error: Parameter 3 of \"GetActiveAccessories\" must be a string!");
		case "SetActiveAccessories":
			if (args[3] is bool b)
			{
				if (args[2] is string s2)
				{
					object obj = args[1];
					Player player = (Player)((obj is Player) ? obj : null);
					if (player != null)
					{
						handleExtrasSetter(player, s2, b);
					}
					else
					{
						if (!(args[1] is int i))
						{
							throw new Exception("Call Error: Parameter 2 of \"SetActiveAccessories\" must be an instance of Terraria.Player or a whoAmI index!");
						}
						handleExtrasSetter(Main.player[i], s2, b);
					}
					return "Success!";
				}
				throw new Exception("Call Error: Parameter 3 of \"SetActiveAccessories\" must be a string!");
			}
			throw new Exception("Call Error: Parameter 4 of \"SetActiveAccessories\" must be true or false!");
		case "ArePrimordialsRetiered":
			return ModContent.GetInstance<CompatConfig>().postDoGRag && (ModLoader.HasMod("FargowiltasSouls") || ModLoader.HasMod("CalamityMod"));
		}
	}

	private bool handleExtrasGetter(Player player, string s)
	{
		switch (s)
		{
		default:
			throw new Exception("Call Error: No accessory effect found");
		case "contract":
		case "Contract":
		case "SealedContract":
		case "sealedContract":
		case "executionersContract":
		case "ExecutionersContract":
		case "Sealed Contract":
		case "Executioner's Contract":
			return player.GetModPlayer<ThoriumPlayer>().contract;
		case "loudener":
		case "Loudener":
			return player.GetModPlayer<ThoriumPlayer>().loudener;
		case "PebblePick":
		case "pebblePick":
		case "pickShapedPebble":
		case "PickShapedPebble":
		case "Pick Shaped Pebble":
		case "Pick-Shaped Pebble":
			return player.GetModPlayer<ThoriumPlayer>().pebblePick;
		case "impulseAmp":
		case "impulseAmplifier":
		case "ImpulseAmplifier":
		case "Impulse Amplifier":
			return player.GetModPlayer<ThoriumPlayer>().impulseAmp;
		case "concussiveInstrument":
		case "ConcussiveInstrument":
		case "Concussive Instrument":
			return player.GetModPlayer<ThoriumPlayer>().concussion;
		case "lunateCharm":
		case "LunateCharm":
		case "Lunate Charm":
			return player.GetModPlayer<ThoriumPlayer>().lunateCharm;
		case "flyingFlute":
		case "FlyingFlute":
		case "Flying Flute":
			return player.GetModPlayer<ThoriumPlayer>().flyingFlute;
		}
	}

	private void handleExtrasSetter(Player player, string s, bool b)
	{
		switch (s)
		{
		default:
			throw new Exception("Call Error: No accessory effect found");
		case "contract":
		case "Contract":
		case "SealedContract":
		case "sealedContract":
		case "executionersContract":
		case "ExecutionersContract":
		case "Sealed Contract":
		case "Executioner's Contract":
			player.GetModPlayer<ThoriumPlayer>().contract = b;
			break;
		case "loudener":
		case "Loudener":
			player.GetModPlayer<ThoriumPlayer>().loudener = b;
			break;
		case "PebblePick":
		case "pebblePick":
		case "pickShapedPebble":
		case "PickShapedPebble":
		case "Pick Shaped Pebble":
		case "Pick-Shaped Pebble":
			player.GetModPlayer<ThoriumPlayer>().pebblePick = b;
			break;
		case "impulseAmp":
		case "impulseAmplifier":
		case "ImpulseAmplifier":
		case "Impulse Amplifier":
			player.GetModPlayer<ThoriumPlayer>().impulseAmp = b;
			break;
		case "concussiveInstrument":
		case "ConcussiveInstrument":
		case "Concussive Instrument":
			player.GetModPlayer<ThoriumPlayer>().concussion = b;
			break;
		case "lunateCharm":
		case "LunateCharm":
		case "Lunate Charm":
			player.GetModPlayer<ThoriumPlayer>().lunateCharm = b;
			break;
		case "flyingFlute":
		case "FlyingFlute":
		case "Flying Flute":
			player.GetModPlayer<ThoriumPlayer>().flyingFlute = b;
			break;
		}
	}
}

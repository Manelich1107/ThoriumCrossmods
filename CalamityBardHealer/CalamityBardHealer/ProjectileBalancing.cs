using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityBardHealer;

public class ProjectileBalancing : GlobalProjectile
{
	public override bool AppliesToEntity(Projectile projectile, bool lateInstatiation)
	{
		ModProjectile modProjectile = projectile.ModProjectile;
		if (((modProjectile != null) ? ((ModType)modProjectile).Mod.Name : null) == "ThoriumMod")
		{
			if (ModLoader.HasMod("ThoriumRework"))
			{
				ModProjectile modProjectile2 = projectile.ModProjectile;
				if (modProjectile2 != null && ((object)modProjectile2).GetType().Namespace.StartsWith("ThoriumMod.Projectiles.Boss"))
				{
					goto IL_0078;
				}
			}
			ModProjectile modProjectile3 = projectile.ModProjectile;
			if (modProjectile3 == null || !((object)modProjectile3).GetType().Namespace.StartsWith("ThoriumMod.Projectiles."))
			{
				goto IL_0078;
			}
			goto IL_00b3;
		}
		return false;
		IL_00b3:
		return true;
		IL_0078:
		ModProjectile modProjectile4 = projectile.ModProjectile;
		if (modProjectile4 == null || !((ModType)modProjectile4).Name.Contains("RealitySlasher"))
		{
			ModProjectile modProjectile5 = projectile.ModProjectile;
			return ((modProjectile5 != null) ? ((ModType)modProjectile5).Name : null) == "BlackMIDIPro";
		}
		goto IL_00b3;
	}

	public override void ModifyHitNPC(Projectile projectile, NPC target, ref HitModifiers modifiers)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		ModNPC modNPC = target.ModNPC;
		if (!(((modNPC != null) ? ((ModType)modNPC).Mod.Name : null) == "CalamityMod"))
		{
			return;
		}
		ModProjectile modProjectile = projectile.ModProjectile;
		if (modProjectile != null && ((ModType)modProjectile).Name.Contains("RealitySlasher"))
		{
			ModNPC modNPC2 = target.ModNPC;
			if (modNPC2 != null && ((ModType)modNPC2).Name.StartsWith("Ares"))
			{
				ref StatModifier sourceDamage = ref modifiers.SourceDamage;
				sourceDamage *= 0.45f;
				return;
			}
			ModNPC modNPC3 = target.ModNPC;
			if (modNPC3 != null && ((ModType)modNPC3).Name.StartsWith("SupremeCa"))
			{
				ref StatModifier sourceDamage2 = ref modifiers.SourceDamage;
				sourceDamage2 *= 0.85f;
				return;
			}
			ModNPC modNPC4 = target.ModNPC;
			if (modNPC4 != null && ((ModType)modNPC4).Name.StartsWith("Thanatos"))
			{
				ref StatModifier sourceDamage3 = ref modifiers.SourceDamage;
				sourceDamage3 *= 0.25f;
			}
			return;
		}
		ModProjectile modProjectile2 = projectile.ModProjectile;
		if (!(((modProjectile2 != null) ? ((ModType)modProjectile2).Name : null) == "BlackMIDIPro"))
		{
			return;
		}
		ModNPC modNPC5 = target.ModNPC;
		if (modNPC5 != null && ((ModType)modNPC5).Name.StartsWith("Ares"))
		{
			ref StatModifier finalDamage = ref modifiers.FinalDamage;
			finalDamage *= 0.6f;
			return;
		}
		ModNPC modNPC6 = target.ModNPC;
		if (modNPC6 != null && ((ModType)modNPC6).Name.StartsWith("SupremeCa"))
		{
			ref StatModifier sourceDamage4 = ref modifiers.SourceDamage;
			sourceDamage4 *= 0.3f;
			return;
		}
		ModNPC modNPC7 = target.ModNPC;
		if (modNPC7 != null && ((ModType)modNPC7).Name.StartsWith("Thanatos"))
		{
			ref StatModifier sourceDamage5 = ref modifiers.SourceDamage;
			sourceDamage5 *= 0.85f;
		}
	}

	public override void SetDefaults(Projectile projectile)
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && projectile.hostile)
		{
			calamity.Call(new object[3] { "SetDefenseDamageProjectile", projectile, true });
		}
		ModProjectile modProjectile = projectile.ModProjectile;
		switch (((modProjectile != null) ? ((ModType)modProjectile).Name : null) ?? "")
		{
		case "DreadSpiritPro":
			projectile.tileCollide = false;
			break;
		case "FlameLash":
		case "FlamePulsePro":
		case "FlameNova":
		case "AquaSplash":
			projectile.timeLeft *= 3;
			break;
		case "MainBeamCheese":
		case "MainBeamOuter":
			projectile.timeLeft = 0;
			break;
		case "MainBeam":
		case "BioCoreBeam":
		case "CryoCoreBeam":
		case "MoltenCoreBeam":
			projectile.MaxUpdates = projectile.timeLeft;
			break;
		}
	}

	public override bool PreAI(Projectile projectile)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Expected O, but got Unknown
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_060f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0614: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		ModProjectile modProjectile = projectile.ModProjectile;
		string n = ((modProjectile != null) ? ((ModType)modProjectile).Name : null) ?? "";
		if (!ModLoader.HasMod("ThoriumRework") && n == "ZRealitySlasherSlash")
		{
			return false;
		}
		switch (n)
		{
		case "FlameLash":
		case "FlamePulsePro":
		case "FlameNova":
			projectile.aiStyle = -1;
			if (projectile.ai[2] > 0f && ((Vector2)(ref ((Entity)projectile).velocity)).Length() < projectile.ai[2])
			{
				((Entity)projectile).velocity = ((Entity)projectile).velocity * 1.005f;
			}
			break;
		case "AquaSplash":
			if (projectile.ai[2] > 1000f)
			{
				projectile.aiStyle = -1;
				projectile.rotation = Utils.ToRotation(((Entity)projectile).velocity) + (float)Math.PI / 2f;
				((Entity)projectile).velocity = ((Entity)projectile).velocity + Utils.ToRotationVector2(projectile.ai[2] - 1000f) * 0.43f;
				((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.97f;
				break;
			}
			goto default;
		default:
			if (n == "DeathCircle" && projectile.alpha > 0)
			{
				projectile.alpha -= 17;
				break;
			}
			switch (n)
			{
			case "AquaBomb":
			case "LucidBomb":
			{
				int who = -1;
				float maxRange = 6400f;
				Enumerator<Player> enumerator = Main.ActivePlayers.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Player target = enumerator.Current;
					if (((Entity)target).Distance(((Entity)projectile).Center) < maxRange)
					{
						maxRange = ((Entity)target).Distance(((Entity)projectile).Center);
						who = ((Entity)target).whoAmI;
					}
				}
				if (who >= 0)
				{
					((Entity)projectile).velocity = Vector2.Normalize(((Entity)Main.player[who]).Center - ((Entity)projectile).Center) * 4f;
				}
				break;
			}
			case "MainBeamCheese":
			case "MainBeamOuter":
				projectile.Kill();
				return false;
			case "MainBeam":
				if (projectile.localAI[0] == 0f && projectile.localAI[1] == 0f)
				{
					projectile.localAI[0] = ((Entity)projectile).Center.X - ((Entity)projectile).velocity.X;
					projectile.localAI[1] = ((Entity)projectile).Center.Y - ((Entity)projectile).velocity.Y;
					Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)Main.LocalPlayer).Center, Vector2.UnitY, 8f, 10f, 60, 1600f, "Laser Screenshake"));
					SoundEngine.PlaySound(ref SoundID.NPCDeath56, (Vector2?)((Entity)projectile).Center, (SoundUpdateCallback)null);
				}
				if (projectile.ai[0] > 0f || (projectile.timeLeft <= 2 && projectile.ai[0] == 0f))
				{
					projectile.extraUpdates = 0;
					projectile.timeLeft = 2;
					((Entity)projectile).velocity = Vector2.Zero;
					if (projectile.ai[0] < 20f * (float)projectile.MaxUpdates)
					{
						projectile.ai[0] += 1f;
					}
					else
					{
						((Entity)projectile).active = false;
					}
				}
				else if (projectile.ai[1] == 0f)
				{
					bool spawnProj = false;
					Vector2 platformCheck = default(Vector2);
					((Vector2)(ref platformCheck))._002Ector((float)(int)(((Entity)projectile).position.X / 16f), (float)(int)(((Entity)projectile).position.Y / 16f));
					for (int i = 0; i < ((Entity)projectile).width / 16; i++)
					{
						platformCheck.X += i;
						for (int j = 0; j < ((Entity)projectile).height / 16; j++)
						{
							platformCheck.Y += j;
							Tile val = ((Tilemap)(ref Main.tile))[(int)platformCheck.X, (int)platformCheck.Y];
							if (((Tile)(ref val)).HasUnactuatedTile)
							{
								bool[] tileSolidTop = Main.tileSolidTop;
								val = ((Tilemap)(ref Main.tile))[(int)platformCheck.X, (int)platformCheck.Y];
								if (tileSolidTop[((Tile)(ref val)).TileType])
								{
									spawnProj = true;
								}
							}
							if (spawnProj)
							{
								break;
							}
						}
						if (spawnProj)
						{
							break;
						}
					}
					if (spawnProj && Main.netMode != 1)
					{
						Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center, Vector2.UnitX * 6f, ModLoader.GetMod("ThoriumMod").Find<ModProjectile>("VaporizePulse").Type, 16, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center, Vector2.UnitX * -6f, ModLoader.GetMod("ThoriumMod").Find<ModProjectile>("VaporizePulse").Type, 16, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					if (spawnProj)
					{
						projectile.ai[1] = ((Vector2)(ref ((Entity)projectile).velocity)).Length();
					}
				}
				else
				{
					projectile.ai[1] -= 1f;
				}
				return false;
			case "BioCoreBeam":
			case "CryoCoreBeam":
			case "MoltenCoreBeam":
				if (projectile.localAI[0] == 0f && projectile.localAI[1] == 0f)
				{
					projectile.localAI[0] = ((Entity)projectile).Center.X - ((Entity)projectile).velocity.X;
					projectile.localAI[1] = ((Entity)projectile).Center.Y - ((Entity)projectile).velocity.Y;
					SoundEngine.PlaySound(ref SoundID.Item12, (Vector2?)((Entity)projectile).Center, (SoundUpdateCallback)null);
				}
				if (projectile.ai[0] > 0f || (projectile.timeLeft <= 2 && projectile.ai[0] == 0f))
				{
					projectile.extraUpdates = 0;
					projectile.timeLeft = 2;
					((Entity)projectile).velocity = Vector2.Zero;
					if (projectile.ai[0] < 20f * (float)projectile.MaxUpdates)
					{
						projectile.ai[0] += 1f;
					}
					else
					{
						((Entity)projectile).active = false;
					}
				}
				return false;
			}
			break;
		}
		return ((GlobalProjectile)this).PreAI(projectile);
	}

	public override Color? GetAlpha(Projectile projectile, Color lightColor)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		ModProjectile modProjectile = projectile.ModProjectile;
		if (modProjectile != null && ((object)modProjectile).GetType().Namespace.Equals("ThoriumMod.Projectiles.Boss"))
		{
			ModProjectile modProjectile2 = projectile.ModProjectile;
			if (modProjectile2 == null || !((ModType)modProjectile2).Name.StartsWith("Viscount"))
			{
				return Color.White * projectile.Opacity;
			}
		}
		return ((GlobalProjectile)this).GetAlpha(projectile, lightColor);
	}

	public override bool PreDraw(Projectile projectile, ref Color lightColor)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0612: Unknown result type (might be due to invalid IL or missing references)
		//IL_0635: Unknown result type (might be due to invalid IL or missing references)
		//IL_063b: Unknown result type (might be due to invalid IL or missing references)
		//IL_064d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_0686: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		ModProjectile m = projectile.ModProjectile;
		if (m != null)
		{
			string n = ((ModType)m).Name;
			switch (n)
			{
			case "MainBeam":
			case "BioCoreBeam":
			case "CryoCoreBeam":
			case "MoltenCoreBeam":
			{
				for (int i = 0; i < 2; i++)
				{
					Vector2 unitX = Vector2.UnitX;
					double num = projectile.ai[0] / (20f * (float)projectile.MaxUpdates) * (float)Math.PI;
					Vector2 val = default(Vector2);
					float laserSize = Utils.RotatedBy(unitX, num, val).Y * projectile.scale;
					if (i > 0)
					{
						lightColor = new Color(200, 200, 200, 0);
					}
					else
					{
						switch (n)
						{
						case "MainBeam":
							lightColor = Color.Lerp(new Color(189, 48, 255, 255), new Color(227, 168, 255, 255), laserSize);
							break;
						case "BioCoreBeam":
							lightColor = Color.Lime;
							break;
						case "CryoCoreBeam":
							lightColor = Color.Cyan;
							break;
						case "MoltenCoreBeam":
							lightColor = Color.Orange;
							break;
						}
					}
					float num2 = laserSize;
					val = ((Entity)projectile).Size;
					laserSize = num2 * (0.075f * ((Vector2)(ref val)).Length());
					if (i > 0)
					{
						laserSize *= 0.5f;
					}
					Texture2D texture2 = (Texture2D)ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2);
					Main.EntitySpriteDraw(texture2, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture2.Height / 2 - 1, texture2.Width, 1), lightColor, Utils.ToRotation(new Vector2(projectile.localAI[0], projectile.localAI[1]) - ((Entity)projectile).Center) - (float)Math.PI / 2f, new Vector2((float)texture2.Width * 0.5f, 0f), new Vector2(laserSize, Vector2.Distance(new Vector2(projectile.localAI[0], projectile.localAI[1]), ((Entity)projectile).Center)), (SpriteEffects)0, 0f);
					lightColor *= 0.5f;
					Main.EntitySpriteDraw(texture2, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture2) * 0.5f, laserSize, (SpriteEffects)0, 0f);
					Main.EntitySpriteDraw(texture2, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * -(float)Math.PI, Utils.Size(texture2) * 0.5f, laserSize, (SpriteEffects)0, 0f);
					Main.EntitySpriteDraw(texture2, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * (float)Math.PI - (float)Math.PI / 2f, Utils.Size(texture2) * 0.5f, laserSize, (SpriteEffects)0, 0f);
					Main.EntitySpriteDraw(texture2, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * -(float)Math.PI + (float)Math.PI / 2f, Utils.Size(texture2) * 0.5f, laserSize, (SpriteEffects)0, 0f);
					Main.EntitySpriteDraw(texture2, new Vector2(projectile.localAI[0], projectile.localAI[1]) - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture2) * 0.5f, laserSize, (SpriteEffects)0, 0f);
					Main.EntitySpriteDraw(texture2, new Vector2(projectile.localAI[0], projectile.localAI[1]) - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * -(float)Math.PI, Utils.Size(texture2) * 0.5f, laserSize, (SpriteEffects)0, 0f);
					Main.EntitySpriteDraw(texture2, new Vector2(projectile.localAI[0], projectile.localAI[1]) - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * (float)Math.PI - (float)Math.PI / 2f, Utils.Size(texture2) * 0.5f, laserSize, (SpriteEffects)0, 0f);
					Main.EntitySpriteDraw(texture2, new Vector2(projectile.localAI[0], projectile.localAI[1]) - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * -(float)Math.PI + (float)Math.PI / 2f, Utils.Size(texture2) * 0.5f, laserSize, (SpriteEffects)0, 0f);
				}
				break;
			}
			default:
				if (!ModLoader.HasMod("ThoriumRework") && n == "ZRealitySlasherSlash")
				{
					if (projectile.timeLeft < 2)
					{
						return false;
					}
					Texture2D texture = (Texture2D)ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2);
					Main.EntitySpriteDraw(texture, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(189, 48, 255, 0) * (MathHelper.Clamp((float)(projectile.timeLeft - 2), 0f, 5f) / 5f), Utils.ToRotation(((Entity)projectile).velocity) + (float)Math.PI / 2f, Utils.Size(texture) * 0.5f, new Vector2(projectile.scale * 0.8f, MathHelper.Clamp((float)(projectile.timeLeft - 2), 0f, 5f) / 5f), (SpriteEffects)0, 0f);
					Main.EntitySpriteDraw(texture, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(227, 168, 255, 55) * (MathHelper.Clamp((float)(projectile.timeLeft - 2), 0f, 5f) / 5f), Utils.ToRotation(((Entity)projectile).velocity) + (float)Math.PI / 2f, Utils.Size(texture) * 0.5f, new Vector2(projectile.scale * 0.6f, MathHelper.Clamp((float)(projectile.timeLeft - 2), 0f, 5f) / 5f), (SpriteEffects)0, 0f);
					return false;
				}
				break;
			}
			return ((GlobalProjectile)this).PreDraw(projectile, ref lightColor);
		}
		return ((GlobalProjectile)this).PreDraw(projectile, ref lightColor);
	}

	public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		ModProjectile m = projectile.ModProjectile;
		if (m != null)
		{
			string n = ((ModType)m).Name;
			if (n == "EdgeofImaginationPro" && Main.myPlayer == projectile.owner)
			{
				int who = 0;
				float maxRange = 800f;
				for (int i = 0; i < Main.maxNPCs; i++)
				{
					if (Main.npc[i].CanBeChasedBy((object)projectile, false) && Collision.CanHitLine(((Entity)projectile).position - oldVelocity, ((Entity)projectile).width, ((Entity)projectile).height, ((Entity)Main.npc[i]).position, ((Entity)Main.npc[i]).width, ((Entity)Main.npc[i]).height) && ((Entity)Main.npc[i]).Distance(((Entity)projectile).Center) < maxRange)
					{
						maxRange = ((Entity)Main.npc[i]).Distance(((Entity)projectile).Center);
						who = i + 1;
					}
				}
				if (who > 0)
				{
					((Entity)projectile).velocity = Vector2.Normalize(((Entity)Main.npc[who - 1]).Center + ((Entity)Main.npc[who - 1]).velocity - ((Entity)projectile).Center) * ((Vector2)(ref oldVelocity)).Length();
					NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
					return false;
				}
			}
			else
			{
				switch (n)
				{
				case "MainBeam":
				case "BioCoreBeam":
				case "CryoCoreBeam":
				case "MoltenCoreBeam":
					if (n == "MainBeam" && ((Entity)projectile).velocity != Vector2.Zero && Main.netMode != 1)
					{
						Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center, Vector2.UnitX * 6f, ModLoader.GetMod("ThoriumMod").Find<ModProjectile>("VaporizePulse").Type, 16, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center, Vector2.UnitX * -6f, ModLoader.GetMod("ThoriumMod").Find<ModProjectile>("VaporizePulse").Type, 16, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					projectile.extraUpdates = 0;
					projectile.tileCollide = false;
					((Entity)projectile).velocity = Vector2.Zero;
					return false;
				}
			}
			return ((GlobalProjectile)this).OnTileCollide(projectile, oldVelocity);
		}
		return ((GlobalProjectile)this).OnTileCollide(projectile, oldVelocity);
	}
}

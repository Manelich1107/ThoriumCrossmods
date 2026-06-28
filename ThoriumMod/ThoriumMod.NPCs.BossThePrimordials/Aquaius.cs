using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.BackgroundProviders;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Items.BossThePrimordials;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossThePrimordials;

[AutoloadBossHead]
public class Aquaius : PrimordialBase
{
	public bool phase2;

	public bool phase3;

	public bool phase4;

	public Vector2 flareLocation = Vector2.Zero;

	public override Vector2 LockedToPlayerLocationRelative => new Vector2(350f, 250f);

	protected override PhaseChangeData InitPhaseChangeData()
	{
		return new PhaseChangeData(15, 255, 3f, 67, 125, 2.5f, 0.05f, 0.2f, 0.5f);
	}

	protected override int InitSecondType()
	{
		return ModContent.NPCType<Omnicide>();
	}

	protected override int InitThirdType()
	{
		return ModContent.NPCType<SlagFury>();
	}

	protected override int InitMaskType()
	{
		return ModContent.ItemType<AquaMask>();
	}

	public override void SetStaticDefaults()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		base.SetStaticDefaults();
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 7;
		Sets.BossBestiaryPriority.Add(((ModNPC)this).NPC.type);
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Position = new Vector2(0f, -4f);
		value.PortraitPositionYOverride = -20f;
		value.Velocity = 0.5f;
		value.Direction = -1;
		value.Scale = 1f;
		nPCBestiaryDrawOffset[type] = value;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortBeforeCriterion(ModContent.NPCType<DreamEater>()));
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		bestiaryEntry.SetNameOverride((ModNPC)(object)this);
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[2]
		{
			(IBestiaryInfoElement)new SearchAliasInfoElement("primordials"),
			BackgroundProviderBase<DreamBackgroundProvider>.Instance
		});
	}

	public override void OnHitPlayer(Player target, HurtInfo hurtInfo)
	{
		target.AddBuff(36, 600, true, false);
	}

	public override void SafeAI_Active(Player player)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf9: Unknown result type (might be due to invalid IL or missing references)
		//IL_077c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0787: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c83: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0703: Unknown result type (might be due to invalid IL or missing references)
		//IL_0709: Unknown result type (might be due to invalid IL or missing references)
		//IL_070b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0715: Unknown result type (might be due to invalid IL or missing references)
		//IL_071a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0723: Unknown result type (might be due to invalid IL or missing references)
		//IL_0728: Unknown result type (might be due to invalid IL or missing references)
		//IL_072f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0808: Unknown result type (might be due to invalid IL or missing references)
		//IL_0818: Unknown result type (might be due to invalid IL or missing references)
		//IL_081d: Unknown result type (might be due to invalid IL or missing references)
		//IL_081f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0839: Unknown result type (might be due to invalid IL or missing references)
		//IL_083f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0851: Unknown result type (might be due to invalid IL or missing references)
		//IL_0853: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0862: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e21: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0edf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eeb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e90: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_090b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0946: Unknown result type (might be due to invalid IL or missing references)
		//IL_0957: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a81: Unknown result type (might be due to invalid IL or missing references)
		//IL_104d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1057: Unknown result type (might be due to invalid IL or missing references)
		//IL_105c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a99: Unknown result type (might be due to invalid IL or missing references)
		//IL_1068: Unknown result type (might be due to invalid IL or missing references)
		//IL_106a: Unknown result type (might be due to invalid IL or missing references)
		//IL_106f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1076: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1193: Unknown result type (might be due to invalid IL or missing references)
		//IL_1198: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 2))
		{
			Main.dust[Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, ((Entity)((ModNPC)this).NPC).velocity.X, ((Entity)((ModNPC)this).NPC).velocity.Y, 255, default(Color), dustScale)].noGravity = true;
			Main.dust[Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 67, ((Entity)((ModNPC)this).NPC).velocity.X, ((Entity)((ModNPC)this).NPC).velocity.Y, 125, default(Color), dustScale * 0.75f)].noGravity = true;
		}
		IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
		if ((double)((ModNPC)this).NPC.life > (double)((ModNPC)this).NPC.lifeMax * 0.75)
		{
			followIntensity = 1.15f;
			base.AttackTimer++;
			if (base.AttackTimer > 60)
			{
				SoundEngine.PlaySound(ref SoundID.Item21, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				if (Main.netMode != 1)
				{
					float numberProjectiles = 3f;
					float rotation = MathHelper.ToRadians(5f);
					Vector2 directionToPlayer = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center);
					int type = ModContent.ProjectileType<AquaSplash>();
					for (int i = 0; (float)i < numberProjectiles; i++)
					{
						Vector2 perturbedSpeed = Utils.RotatedBy(directionToPlayer, (double)MathHelper.Lerp(0f - rotation, rotation, (float)i / (numberProjectiles - 1f)), default(Vector2)) * 1f;
						Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, perturbedSpeed * 18f, type, 50, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
				}
				base.AttackTimer = 0;
			}
		}
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.75 && (double)((ModNPC)this).NPC.life >= (double)((ModNPC)this).NPC.lifeMax * 0.5)
		{
			followIntensity = 1.3f;
			if (!phase2)
			{
				phasing = true;
				phase2 = true;
			}
			base.AttackTimer++;
			if (base.AttackTimer % 60 == 0 && base.AttackTimer < 540)
			{
				SoundEngine.PlaySound(ref SoundID.Item21, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				if (Main.netMode != 1)
				{
					float numberProjectiles2 = 3f;
					float rotation2 = MathHelper.ToRadians(5f);
					Vector2 directionToPlayer2 = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center);
					int type2 = ModContent.ProjectileType<AquaSplash>();
					for (int j = 0; (float)j < numberProjectiles2; j++)
					{
						Vector2 perturbedSpeed2 = Utils.RotatedBy(directionToPlayer2, (double)MathHelper.Lerp(0f - rotation2, rotation2, (float)j / (numberProjectiles2 - 1f)), default(Vector2)) * 1f;
						Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, perturbedSpeed2 * 18f, type2, 50, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
				}
			}
			if (base.AttackTimer == 540)
			{
				SoundEngine.PlaySound(ref SoundID.Item119, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			}
			if (base.AttackTimer > 540)
			{
				followIntensity = 0f;
				base.Animation = 1;
				Vector2 offset = default(Vector2);
				for (int k = 0; k < 2; k++)
				{
					((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-100, 101), (float)Main.rand.Next(-100, 101));
					Dust obj = Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 20f) + offset, 1, 1, 67, 0f, 0f, 150, default(Color), 2.5f);
					obj.noGravity = true;
					obj.velocity = -offset * 0.05f;
				}
				if (base.AttackTimer > 600)
				{
					if (base.AttackTimer % 40 == 0)
					{
						SoundEngine.PlaySound(ref SoundID.Item86, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
						Rectangle dustRect = Utils.CenteredRectangle(((Entity)((ModNPC)this).NPC).Center, new Vector2(40f));
						for (int l = 0; l < 25; l++)
						{
							Dust.NewDustDirect(Utils.TopLeft(dustRect), dustRect.Width, dustRect.Height, 15, Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -5f, 5f), 255, default(Color), 3f).noGravity = true;
						}
						if (Main.netMode != 1)
						{
							int index = NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y, ModContent.NPCType<AquaiusBubble>(), 0, (float)((Entity)((ModNPC)this).NPC).whoAmI, 0f, 0f, 0f, 255);
							if (index < Main.maxNPCs && Main.netMode == 2)
							{
								NetMessage.SendData(23, -1, -1, (NetworkText)null, index, 0f, 0f, 0f, 0, 0, 0);
							}
						}
					}
					base.Animation = 2;
				}
				if (base.AttackTimer > 720)
				{
					base.AttackTimer = 0;
					base.Animation = 0;
				}
			}
		}
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.5 && (double)((ModNPC)this).NPC.life >= (double)((ModNPC)this).NPC.lifeMax * 0.25)
		{
			followIntensity = 1.45f;
			if (!phase3)
			{
				phasing = true;
				phase3 = true;
			}
			base.AttackTimer++;
			if (base.AttackTimer % 45 == 0 && base.AttackTimer < 240)
			{
				SoundEngine.PlaySound(ref SoundID.Item21, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				if (Main.netMode != 1)
				{
					float numberProjectiles3 = 4f;
					float rotation3 = MathHelper.ToRadians(8f);
					Vector2 directionToPlayer3 = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center);
					int type3 = ModContent.ProjectileType<AquaSplash>();
					for (int m = 0; (float)m < numberProjectiles3; m++)
					{
						Vector2 perturbedSpeed3 = Utils.RotatedBy(directionToPlayer3, (double)MathHelper.Lerp(0f - rotation3, rotation3, (float)m / (numberProjectiles3 - 1f)), default(Vector2)) * 1f;
						Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, perturbedSpeed3 * 18f, type3, 50, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
				}
			}
			if (base.AttackTimer == 240)
			{
				SoundEngine.PlaySound(ref SoundID.Item119, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			}
			if (base.AttackTimer > 240)
			{
				if (base.AttackTimer < 300)
				{
					base.Animation = 1;
				}
				else
				{
					base.Animation = 2;
				}
				followIntensity = 0f;
				Vector2 offset2 = default(Vector2);
				for (int n = 0; n < 2; n++)
				{
					((Vector2)(ref offset2))._002Ector((float)Main.rand.Next(-100, 101), (float)Main.rand.Next(-100, 101));
					Dust obj2 = Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 20f) + offset2, 1, 1, 15, 0f, 0f, 255, default(Color), 2.5f);
					obj2.noGravity = true;
					obj2.velocity = -offset2 * 0.05f;
				}
				if (base.AttackTimer == 300 || base.AttackTimer == 330 || base.AttackTimer == 360 || base.AttackTimer == 390 || base.AttackTimer == 420 || base.AttackTimer == 450)
				{
					flareLocation = ((Entity)player).Center;
					if (Main.netMode != 1 && ((Entity)player).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 56250000f)
					{
						Projectile.NewProjectile(source, ((Entity)player).Center.X + 1200f, ((Entity)player).Center.Y, -15f, 0f, ModContent.ProjectileType<AquaTyphoon2>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source, ((Entity)player).Center.X - 1200f, ((Entity)player).Center.Y, 15f, 0f, ModContent.ProjectileType<AquaTyphoon2>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
				}
				if (base.AttackTimer == 315 || base.AttackTimer == 345 || base.AttackTimer == 375 || base.AttackTimer == 405 || base.AttackTimer == 435 || base.AttackTimer == 465)
				{
					Rectangle dustRect2 = Utils.CenteredRectangle(((Entity)((ModNPC)this).NPC).Center, new Vector2(20f));
					for (int num = 0; num < 25; num++)
					{
						Dust.NewDustDirect(Utils.TopLeft(dustRect2), dustRect2.Width, dustRect2.Height, 15, Utils.NextFloat(Main.rand, -12f, 12f), Utils.NextFloat(Main.rand, -12f, 12f), 255, default(Color), 2f).noGravity = true;
					}
					SoundEngine.PlaySound(ref SoundID.Item84, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
					if (Main.netMode != 1 && ((Entity)player).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 56250000f)
					{
						Projectile.NewProjectile(source, flareLocation.X + 1200f, flareLocation.Y, -12f, 0f, ModContent.ProjectileType<AquaTyphoon>(), 50, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source, flareLocation.X - 1200f, flareLocation.Y, 12f, 0f, ModContent.ProjectileType<AquaTyphoon>(), 50, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					flareLocation = Vector2.Zero;
				}
				if (base.AttackTimer > 480)
				{
					base.Animation = 0;
					base.AttackTimer = 0;
				}
			}
		}
		if (!((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.25))
		{
			return;
		}
		followIntensity = 1.5f;
		if (!phase4)
		{
			phasing = true;
			phase4 = true;
		}
		base.AttackTimer++;
		if (base.AttackTimer % 45 == 0 && base.AttackTimer < 240)
		{
			SoundEngine.PlaySound(ref SoundID.Item21, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			if (Main.netMode != 1)
			{
				float numberProjectiles4 = 5f;
				float rotation4 = MathHelper.ToRadians(8f);
				Vector2 directionToPlayer4 = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center);
				int type4 = ModContent.ProjectileType<AquaSplash>();
				for (int num2 = 0; (float)num2 < numberProjectiles4; num2++)
				{
					Vector2 perturbedSpeed4 = Utils.RotatedBy(directionToPlayer4, (double)MathHelper.Lerp(0f - rotation4, rotation4, (float)num2 / (numberProjectiles4 - 1f)), default(Vector2)) * 1f;
					Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, perturbedSpeed4 * 18f, type4, 50, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
			}
		}
		if (base.AttackTimer == 240)
		{
			SoundEngine.PlaySound(ref SoundID.Item119, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
		}
		if (base.AttackTimer <= 240)
		{
			return;
		}
		if (base.AttackTimer < 300)
		{
			base.Animation = 1;
		}
		else
		{
			base.Animation = 2;
		}
		followIntensity = 0f;
		Vector2 offset3 = default(Vector2);
		for (int num3 = 0; num3 < 2; num3++)
		{
			((Vector2)(ref offset3))._002Ector((float)Main.rand.Next(-100, 101), (float)Main.rand.Next(-100, 101));
			Dust obj3 = Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 20f) + offset3, 1, 1, 15, 0f, 0f, 255, default(Color), 2.5f);
			obj3.noGravity = true;
			obj3.velocity = -offset3 * 0.05f;
		}
		if (base.AttackTimer == 300 || base.AttackTimer == 330 || base.AttackTimer == 360 || base.AttackTimer == 390 || base.AttackTimer == 420 || base.AttackTimer == 450)
		{
			flareLocation = ((Entity)player).Center;
			if (Main.netMode != 1)
			{
				Projectile.NewProjectile(source, ((Entity)player).Center.X + 1200f, ((Entity)player).Center.Y, -15f, 0f, ModContent.ProjectileType<AquaTyphoon2>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)player).Center.X - 1200f, ((Entity)player).Center.Y, 15f, 0f, ModContent.ProjectileType<AquaTyphoon2>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			SoundEngine.PlaySound(ref SoundID.Item86, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			Rectangle dustRect3 = Utils.CenteredRectangle(((Entity)((ModNPC)this).NPC).Center, new Vector2(40f));
			for (int num4 = 0; num4 < 25; num4++)
			{
				Dust.NewDustDirect(Utils.TopLeft(dustRect3), dustRect3.Width, dustRect3.Height, 15, Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -5f, 5f), 255, default(Color), 3f).noGravity = true;
			}
			if (Main.netMode != 1)
			{
				int index2 = NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y, ModContent.NPCType<AquaiusBubble>(), 0, (float)((Entity)((ModNPC)this).NPC).whoAmI, 0f, 0f, 0f, 255);
				if (Main.netMode == 2 && index2 < Main.maxNPCs)
				{
					NetMessage.SendData(23, -1, -1, (NetworkText)null, index2, 0f, 0f, 0f, 0, 0, 0);
				}
			}
		}
		if (base.AttackTimer == 315 || base.AttackTimer == 345 || base.AttackTimer == 375 || base.AttackTimer == 405 || base.AttackTimer == 435 || base.AttackTimer == 465)
		{
			Rectangle dustRect4 = Utils.CenteredRectangle(((Entity)((ModNPC)this).NPC).Center, new Vector2(20f));
			for (int num5 = 0; num5 < 25; num5++)
			{
				Dust.NewDustDirect(Utils.TopLeft(dustRect4), dustRect4.Width, dustRect4.Height, 15, Utils.NextFloat(Main.rand, -12f, 12f), Utils.NextFloat(Main.rand, -12f, 12f), 255, default(Color), 2f).noGravity = true;
			}
			SoundEngine.PlaySound(ref SoundID.Item84, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			if (Main.netMode != 1)
			{
				Projectile.NewProjectile(source, flareLocation.X + 1200f, flareLocation.Y, -12f, 0f, ModContent.ProjectileType<AquaTyphoon>(), 50, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, flareLocation.X - 1200f, flareLocation.Y, 12f, 0f, ModContent.ProjectileType<AquaTyphoon>(), 50, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			flareLocation = Vector2.Zero;
		}
		if (base.AttackTimer > 480)
		{
			base.Animation = 0;
			base.AttackTimer = 0;
		}
	}

	public override void ModifyMovement(ref float trailLimit, ref float slowApproach1, ref float slowApproach2, ref float slowApproach3)
	{
		trailLimit = 3f;
		slowApproach1 = 0.3f;
		slowApproach2 = 0.2f;
		slowApproach3 = 0.1f;
	}

	public override void SafeHitEffect(HitInfo hit)
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 18; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 67, 2.5f * (float)hit.HitDirection, -2.5f, 125, default(Color), 1.5f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, 2.5f * (float)hit.HitDirection, -2.5f, 255, default(Color), 1.15f);
			}
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, (float)hit.HitDirection, -1f, 255, default(Color), 1f);
			}
		}
	}

	public override void SafeAI_ChargingUp(Player player)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		Vector2 offset = default(Vector2);
		for (int k = 0; k < 5; k++)
		{
			((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-200, 201), (float)Main.rand.Next(-200, 201));
			Dust obj = Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).Center + offset, 1, 1, 15, 0f, 0f, 255, default(Color), 1.5f);
			obj.noGravity = true;
			obj.velocity = -offset * 0.05f;
		}
	}

	public override void OnChargedUp()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.NPCDeath10, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
		Rectangle dustRect = Utils.CenteredRectangle(((Entity)((ModNPC)this).NPC).Center, new Vector2(40f));
		for (int k = 0; k < 25; k++)
		{
			Dust.NewDustDirect(Utils.TopLeft(dustRect), dustRect.Width, dustRect.Height, 15, Utils.NextFloat(Main.rand, -8f, 8f), Utils.NextFloat(Main.rand, -8f, 8f), 255, default(Color), 3f).noGravity = true;
		}
		for (int i = 0; i < 25; i++)
		{
			Dust.NewDustDirect(Utils.TopLeft(dustRect), dustRect.Width, dustRect.Height, 67, Utils.NextFloat(Main.rand, -8f, 8f), Utils.NextFloat(Main.rand, -8f, 8f), 125, default(Color), 2.5f).noGravity = true;
		}
	}

	public override void OnActivate()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		Rectangle dustRect = Utils.CenteredRectangle(((Entity)((ModNPC)this).NPC).Center, new Vector2(40f));
		for (int k = 0; k < 25; k++)
		{
			Dust.NewDustDirect(Utils.TopLeft(dustRect), dustRect.Width, dustRect.Height, 15, Utils.NextFloat(Main.rand, -8f, 8f), Utils.NextFloat(Main.rand, -8f, 8f), 255, default(Color), 2.5f).noGravity = true;
		}
		for (int i = 0; i < 25; i++)
		{
			Dust.NewDustDirect(Utils.TopLeft(dustRect), dustRect.Width, dustRect.Height, 67, Utils.NextFloat(Main.rand, -8f, 8f), Utils.NextFloat(Main.rand, -8f, 8f), 125, default(Color), 2f).noGravity = true;
		}
		SoundEngine.PlaySound(ref SoundID.NPCDeath10, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
	}

	public override void TelegraphActivation()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		Vector2 offset = default(Vector2);
		for (int k = 0; k < 5; k++)
		{
			((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-150, 151), (float)Main.rand.Next(-150, 151));
			Dust obj = Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y) + offset, 1, 1, 15, 0f, 0f, 255, default(Color), 1.5f);
			obj.noGravity = true;
			obj.velocity = -offset * 0.05f;
		}
	}

	public override void OnDeactivate()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		Vector2 offset = default(Vector2);
		for (int k = 0; k < 10; k++)
		{
			((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-150, 151), (float)Main.rand.Next(-150, 151));
			Dust obj = Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y) + offset, 1, 1, 15, 0f, 0f, 255, default(Color), 1.5f);
			obj.noGravity = true;
			obj.velocity = -offset * 0.05f;
		}
	}
}

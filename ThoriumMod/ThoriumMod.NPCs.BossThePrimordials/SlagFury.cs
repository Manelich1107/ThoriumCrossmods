using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.BackgroundProviders;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Items.BossThePrimordials;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossThePrimordials;

[AutoloadBossHead]
public class SlagFury : PrimordialBase
{
	public bool phase2;

	public bool phase3;

	public override Vector2 LockedToPlayerLocationRelative => new Vector2(0f, -350f);

	protected override PhaseChangeData InitPhaseChangeData()
	{
		return new PhaseChangeData(55, 75, 2f, 174, 75, 4f, 0.08f, 0.25f, 0.75f);
	}

	protected override int InitSecondType()
	{
		return ModContent.NPCType<Aquaius>();
	}

	protected override int InitThirdType()
	{
		return ModContent.NPCType<Omnicide>();
	}

	protected override int InitMaskType()
	{
		return ModContent.ItemType<SlagMask>();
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
		value.Position = new Vector2(0f, -6f);
		value.PortraitPositionYOverride = -16f;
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

	public override void FindFrame(int frameHeight)
	{
		base.FindFrame(frameHeight);
		if (base.State == 0 && !((ModNPC)this).NPC.IsABestiaryIconDummy)
		{
			((ModNPC)this).NPC.spriteDirection = 1;
		}
	}

	public override void OnHitPlayer(Player target, HurtInfo hurtInfo)
	{
		target.AddBuff(24, 300, true, false);
	}

	public override void SafeAI_NotActive(Player player)
	{
	}

	public override void SafeAI_Active(Player player)
	{
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_092b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0936: Unknown result type (might be due to invalid IL or missing references)
		//IL_076a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0775: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0796: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07df: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0841: Unknown result type (might be due to invalid IL or missing references)
		//IL_0847: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		//IL_095d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0967: Unknown result type (might be due to invalid IL or missing references)
		//IL_096c: Unknown result type (might be due to invalid IL or missing references)
		//IL_096e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0970: Unknown result type (might be due to invalid IL or missing references)
		//IL_0984: Unknown result type (might be due to invalid IL or missing references)
		//IL_098a: Unknown result type (might be due to invalid IL or missing references)
		//IL_098c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0991: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_09af: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0899: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_057b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 2))
		{
			Main.dust[Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 6, ((Entity)((ModNPC)this).NPC).velocity.X, ((Entity)((ModNPC)this).NPC).velocity.Y, 0, default(Color), dustScale)].noGravity = true;
			Main.dust[Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 174, ((Entity)((ModNPC)this).NPC).velocity.X, ((Entity)((ModNPC)this).NPC).velocity.Y, 0, default(Color), dustScale * 0.75f)].noGravity = true;
		}
		IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
		int fireSmall = ModContent.ProjectileType<FlameLash>();
		int fireMedium = ModContent.ProjectileType<FlamePulsePro>();
		int fireBig = ModContent.ProjectileType<FlameNova>();
		Vector2 directionToPlayer = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center);
		if ((double)((ModNPC)this).NPC.life > (double)((ModNPC)this).NPC.lifeMax * 0.66)
		{
			followIntensity = 1.2f;
			base.AttackTimer++;
			if (base.AttackTimer >= 0)
			{
				if (Main.netMode != 1)
				{
					if (base.AttackTimer % 300 == 0)
					{
						Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, directionToPlayer * 16f, fireMedium, 45, 0f, Main.myPlayer, 92f, 0f, 0f);
					}
					else if (base.AttackTimer % 30 == 0)
					{
						Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, directionToPlayer * 7f, fireSmall, 35, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
				}
				if (base.AttackTimer % 300 == 0)
				{
					base.AttackTimer = 0;
				}
			}
		}
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.66 && (double)((ModNPC)this).NPC.life > (double)((ModNPC)this).NPC.lifeMax * 0.33)
		{
			followIntensity = 1.4f;
			if (!phase2)
			{
				phasing = true;
				phase2 = true;
			}
			base.AttackTimer++;
			if (base.AttackTimer >= 0)
			{
				if (Main.netMode != 1 && base.AttackTimer % 20 == 0 && base.AttackTimer < 240)
				{
					Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, directionToPlayer * 10f, fireSmall, 35, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				if (base.AttackTimer > 400)
				{
					base.Animation = 0;
					base.AttackTimer = 0;
					((ModNPC)this).NPC.frameCounter = 0.0;
				}
				else if (base.AttackTimer >= 300)
				{
					base.Animation = 2;
					if (base.AttackTimer % 50 == 0 && base.AttackTimer != 350)
					{
						if (Main.netMode != 1)
						{
							float numberProjectiles = 3f;
							float rotation = MathHelper.ToRadians(25f);
							for (int i = 0; (float)i < numberProjectiles; i++)
							{
								Vector2 perturbedSpeed = Utils.RotatedBy(directionToPlayer, (double)MathHelper.Lerp(0f - rotation, rotation, (float)i / (numberProjectiles - 1f)), default(Vector2)) * 1f;
								Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, perturbedSpeed * 18f, fireBig, 50, 0f, Main.myPlayer, 0f, 0f, 0f);
							}
						}
					}
					else if (base.AttackTimer % 50 == 0 && Main.netMode != 1)
					{
						float numberProjectiles2 = 5f;
						float rotation2 = MathHelper.ToRadians(35f);
						for (int j = 0; (float)j < numberProjectiles2; j++)
						{
							Vector2 perturbedSpeed2 = Utils.RotatedBy(directionToPlayer, (double)MathHelper.Lerp(0f - rotation2, rotation2, (float)j / (numberProjectiles2 - 1f)), default(Vector2)) * 1f;
							Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, perturbedSpeed2 * 18f, fireMedium, 40, 0f, Main.myPlayer, (float)((j == 0) ? 74 : (-1)), 0f, 0f);
						}
					}
				}
				else if (base.AttackTimer >= 240)
				{
					base.Animation = 1;
					((ModNPC)this).NPC.frameCounter = 0.0;
					followIntensity = 1.5f;
					if (base.AttackTimer == 240)
					{
						SoundEngine.PlaySound(ref SoundID.Item119, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
					}
					if (Utils.NextBool(Main.rand, 2))
					{
						Main.dust[Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 6, ((Entity)((ModNPC)this).NPC).velocity.X, ((Entity)((ModNPC)this).NPC).velocity.Y, 0, default(Color), 4f)].noGravity = true;
						Main.dust[Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 174, ((Entity)((ModNPC)this).NPC).velocity.X, ((Entity)((ModNPC)this).NPC).velocity.Y, 0, default(Color), 2f)].noGravity = true;
					}
				}
			}
		}
		if (!((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.33))
		{
			return;
		}
		followIntensity = 1.6f;
		if (!phase3)
		{
			phasing = true;
			phase3 = true;
		}
		base.AttackTimer++;
		if (base.AttackTimer < 0)
		{
			return;
		}
		if (base.AttackTimer % 45 == 0 && base.AttackTimer < 240 && Main.netMode != 1)
		{
			float numberProjectiles3 = 3f;
			float rotation3 = MathHelper.ToRadians(15f);
			for (int k = 0; (float)k < numberProjectiles3; k++)
			{
				Vector2 perturbedSpeed3 = Utils.RotatedBy(directionToPlayer, (double)MathHelper.Lerp(0f - rotation3, rotation3, (float)k / (numberProjectiles3 - 1f)), default(Vector2)) * 1f;
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, perturbedSpeed3 * 18f, fireMedium, 40, 0f, Main.myPlayer, (float)((k == 0) ? 74 : (-1)), 0f, 0f);
			}
		}
		if (base.AttackTimer >= 240)
		{
			base.Animation = 1;
			((ModNPC)this).NPC.frameCounter = 0.0;
			followIntensity = 1.25f;
			if (base.AttackTimer == 240)
			{
				SoundEngine.PlaySound(ref SoundID.Item119, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			}
			if (Utils.NextBool(Main.rand, 2))
			{
				Main.dust[Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 6, ((Entity)((ModNPC)this).NPC).velocity.X, ((Entity)((ModNPC)this).NPC).velocity.Y, 140, default(Color), 6f)].noGravity = true;
				Main.dust[Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 55, ((Entity)((ModNPC)this).NPC).velocity.X, ((Entity)((ModNPC)this).NPC).velocity.Y, 140, default(Color), 3.5f)].noGravity = true;
			}
			Vector2 offset = default(Vector2);
			for (int l = 0; l < 3; l++)
			{
				((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-150, 151), (float)Main.rand.Next(-150, 151));
				Dust obj = Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y) + offset, 1, 1, 174, 0f, 0f, 0, default(Color), 1.5f);
				obj.noGravity = true;
				obj.velocity = -offset * 0.05f;
			}
		}
		if (base.AttackTimer < 300)
		{
			return;
		}
		SoundEngine.PlaySound(ref ThoriumSounds.SlagDetonation, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
		if (Main.netMode != 1)
		{
			float num102 = 15f;
			int m = 0;
			int flameFury = ModContent.ProjectileType<FlameFury>();
			for (; (float)m < num102; m++)
			{
				Vector2 vector12 = Vector2.UnitX * 0f;
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)m * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(30f, 30f);
				vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModNPC)this).NPC).velocity), default(Vector2));
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center + vector12, ((Entity)((ModNPC)this).NPC).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 7.5f, flameFury, 50, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
		}
		base.AttackTimer = 0;
		base.Animation = 0;
		((ModNPC)this).NPC.frameCounter = 0.0;
	}

	public override void ModifyMovement(ref float trailLimit, ref float slowApproach1, ref float slowApproach2, ref float slowApproach3)
	{
		trailLimit = 4f;
		slowApproach1 = 0.4f;
		slowApproach2 = 0.25f;
		slowApproach3 = 0.1f;
	}

	public override void SafeHitEffect(HitInfo hit)
	{
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 30; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 6, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.75f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 174, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 55, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.75f);
			}
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 174, (float)hit.HitDirection, -1f, 0, default(Color), 1f);
			}
		}
	}

	public override void SafeAI_ChargingUp(Player player)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		Vector2 offset = default(Vector2);
		for (int k = 0; k < 5; k++)
		{
			((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-200, 201), (float)Main.rand.Next(-200, 201));
			Dust obj = Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y) + offset, 1, 1, 174, 0f, 0f, 0, default(Color), 1.5f);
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
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.NPCDeath10, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
		Rectangle dustRect = Utils.CenteredRectangle(((Entity)((ModNPC)this).NPC).Center, new Vector2(40f));
		for (int k = 0; k < 25; k++)
		{
			Dust.NewDustDirect(Utils.TopLeft(dustRect), dustRect.Width, dustRect.Height, 6, Utils.NextFloat(Main.rand, -8f, 8f), Utils.NextFloat(Main.rand, -8f, 8f), 255, default(Color), 3f).noGravity = true;
		}
		for (int i = 0; i < 25; i++)
		{
			Dust.NewDustDirect(Utils.TopLeft(dustRect), dustRect.Width, dustRect.Height, 174, Utils.NextFloat(Main.rand, -8f, 8f), Utils.NextFloat(Main.rand, -8f, 8f), 125, default(Color), 2.5f).noGravity = true;
		}
		base.State = 2;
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
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		Rectangle dustRect = Utils.CenteredRectangle(((Entity)((ModNPC)this).NPC).Center, new Vector2(40f));
		for (int k = 0; k < 25; k++)
		{
			Dust.NewDustDirect(Utils.TopLeft(dustRect), dustRect.Width, dustRect.Height, 6, Utils.NextFloat(Main.rand, -8f, 8f), Utils.NextFloat(Main.rand, -8f, 8f), 75, default(Color), 2f).noGravity = true;
		}
		for (int i = 0; i < 25; i++)
		{
			Dust.NewDustDirect(Utils.TopLeft(dustRect), dustRect.Width, dustRect.Height, 174, Utils.NextFloat(Main.rand, -8f, 8f), Utils.NextFloat(Main.rand, -8f, 8f), 75, default(Color), 4f).noGravity = true;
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
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		Vector2 offset = default(Vector2);
		for (int k = 0; k < 5; k++)
		{
			((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-150, 151), (float)Main.rand.Next(-150, 151));
			Dust obj = Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y) + offset, 1, 1, 174, 0f, 0f, 0, default(Color), 1.5f);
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
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		Vector2 offset = default(Vector2);
		for (int k = 0; k < 10; k++)
		{
			((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-150, 151), (float)Main.rand.Next(-150, 151));
			Dust obj = Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y) + offset, 1, 1, 174, 0f, 0f, 0, default(Color), 1.5f);
			obj.noGravity = true;
			obj.velocity = -offset * 0.05f;
		}
	}
}

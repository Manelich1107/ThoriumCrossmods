using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Empowerments;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public abstract class BardProjectile : ThoriumProjectile
{
	protected BitsByte HitInfo;

	public virtual BardInstrumentType InstrumentType => BardInstrumentType.Other;

	public virtual void BardModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
	}

	public virtual void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
	}

	public override void AutoStaticDefaults()
	{
		((ModProjectile)this).AutoStaticDefaults();
		Sets.NeedsUUID[((ModProjectile)this).Projectile.type] = true;
		if (InstrumentType == BardInstrumentType.Wind)
		{
			ThoriumGlobalPro.NeedsInitialVelocity.Add(((ModProjectile)this).Projectile.type);
		}
	}

	protected static void HomeInHelper(Projectile proj)
	{
		BardProjectile obj = (BardProjectile)(object)proj.ModProjectile;
		float? accelerationOverride = 0.08f;
		obj.WindHomingCommon(null, 384f, null, accelerationOverride);
	}

	/// <summary>
	/// Method used by primarily wind instrument projectiles to facilitate homing, taking into account buffs from Mouthpiece and similar effects
	/// </summary>
	public bool WindHomingCommon(NPC targetOverride = null, float range = 384f, float? speedOverride = null, float? accelerationOverride = null, bool skipCondition = false)
	{
		ThoriumPlayer thoriumPlayer = Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer();
		ThoriumGlobalPro globalPro = null;
		if ((skipCondition || thoriumPlayer.accWindHoming) && (speedOverride.HasValue || (((ModProjectile)this).Projectile.TryGetGlobalProjectile<ThoriumGlobalPro>(ref globalPro) && globalPro.HasInitialVelocity)))
		{
			range = ((StatModifier)(ref thoriumPlayer.bardHomingRangeBonus)).ApplyTo(range);
			NPC target = targetOverride ?? ((ModProjectile)this).Projectile.FindNearestNPC(range);
			if (target != null)
			{
				float initialVelocity = speedOverride ?? globalPro.InitialVelocity;
				float speed = ((StatModifier)(ref thoriumPlayer.bardHomingSpeedBonus)).ApplyTo(initialVelocity);
				float accel = accelerationOverride ?? (1f / 21f);
				accel += speed / 300f;
				accel = Math.Min(1f, accel);
				((ModProjectile)this).Projectile.HomeInOnTarget((Entity)(object)target, speed, accel);
				return true;
			}
		}
		return false;
	}

	public sealed override void SetDefaults()
	{
		SetBardDefaults();
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
	}

	/// <summary>
	/// Set default values for bard projectiles. Bard projectiles can't have any vanilla damage type.
	/// </summary>
	public virtual void SetBardDefaults()
	{
	}

	public sealed override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer bard = Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer();
		BardModifyHitNPC(target, ref modifiers);
		if (InstrumentType == BardInstrumentType.Percussion)
		{
			StatModifier critDamageBonus = bard.bardPercussionCritDamage;
			modifiers.CritDamage = ((StatModifier)(ref modifiers.CritDamage)).CombineWith(critDamageBonus);
		}
	}

	public sealed override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_0582: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0835: Unknown result type (might be due to invalid IL or missing references)
		//IL_083a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0841: Unknown result type (might be due to invalid IL or missing references)
		//IL_0848: Unknown result type (might be due to invalid IL or missing references)
		//IL_0862: Unknown result type (might be due to invalid IL or missing references)
		//IL_0865: Unknown result type (might be due to invalid IL or missing references)
		//IL_0853: Unknown result type (might be due to invalid IL or missing references)
		//IL_0871: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_060f: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_0694: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0929: Unknown result type (might be due to invalid IL or missing references)
		//IL_0944: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a57: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer bard = player.GetThoriumPlayer();
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null);
		int projSpawnDamage = ((ModProjectile)this).Projectile.damage;
		bool tuneEffect = false;
		bool muteEffect = false;
		bool noteEffect = false;
		if (InstrumentType == BardInstrumentType.Percussion)
		{
			if (hit.Crit && (bard.accPercussionTuner1 || bard.accPercussionTuner2))
			{
				tuneEffect = true;
				if (bard.accPercussionTuner2)
				{
					target.AddBuff(ModContent.BuffType<Stunned>(), 90, false);
				}
				else if (bard.accPercussionTuner1)
				{
					target.AddBuff(ModContent.BuffType<Stunned>(), 60, false);
				}
			}
			if (bard.accKickPedal.Active && Utils.NextFloat(Main.rand) < (float)KickPetal.Chance / 100f)
			{
				int petalType = ModContent.ProjectileType<KickPetalPro>();
				for (int i = 0; i < Main.maxProjectiles; i++)
				{
					Projectile petal = Main.projectile[i];
					if (((Entity)petal).active && petal.owner == ((ModProjectile)this).Projectile.owner && petal.ai[1] != 1f && petal.type == petalType)
					{
						petal.ai[1] = 1f;
						petal.NetSync();
						break;
					}
				}
			}
		}
		else if (InstrumentType == BardInstrumentType.Brass)
		{
			if (hit.Crit && (bard.accBrassMute1 || bard.accBrassMute2))
			{
				muteEffect = true;
				Vector2 vector = ((Entity)target).Center - ((Entity)player).Center;
				float speed = 2f;
				float mag = ((Vector2)(ref vector)).Length();
				if (mag > speed)
				{
					mag = speed / mag;
					vector *= mag;
				}
				if (bard.accBrassMute2)
				{
					float numberProjectiles = 3f;
					float rotation = MathHelper.ToRadians(8f);
					for (int j = 0; (float)j < numberProjectiles; j++)
					{
						bool isEven = j % 2 == 0;
						float playSound = ((j == 0) ? 1f : 0f);
						Vector2 perturbedSpeed = Utils.RotatedBy(vector, (double)MathHelper.Lerp(0f - rotation, rotation, (float)j / (numberProjectiles - 1f)), default(Vector2)) * 1f;
						Projectile.NewProjectile(source, ((Entity)target).Center.X, ((Entity)target).Center.Y, perturbedSpeed.X, perturbedSpeed.Y, isEven ? ModContent.ProjectileType<MuteBurst1>() : ModContent.ProjectileType<MuteBurst2>(), (int)((float)((ModProjectile)this).Projectile.damage * 0.75f), 2f, ((ModProjectile)this).Projectile.owner, playSound, 0f, 0f);
					}
				}
				else if (bard.accBrassMute1)
				{
					float numberProjectiles2 = 2f;
					float rotation2 = MathHelper.ToRadians(5f);
					for (int k = 0; (float)k < numberProjectiles2; k++)
					{
						float playSound2 = ((k == 0) ? 1f : 0f);
						Vector2 perturbedSpeed2 = Utils.RotatedBy(vector, (double)MathHelper.Lerp(0f - rotation2, rotation2, (float)k / (numberProjectiles2 - 1f)), default(Vector2)) * 1f;
						Projectile.NewProjectile(source, ((Entity)target).Center.X, ((Entity)target).Center.Y, perturbedSpeed2.X, perturbedSpeed2.Y, ModContent.ProjectileType<MuteBurst1>(), (int)((float)((ModProjectile)this).Projectile.damage * 0.5f), 2f, ((ModProjectile)this).Projectile.owner, playSound2, 0f, 0f);
					}
				}
			}
			if (bard.accBrassCap && Utils.NextFloat(Main.rand) < (float)BrassCap.TuneChance / 100f)
			{
				target.AddBuff(ModContent.BuffType<Tuned>(), 300, false);
				Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<BongoEffect>(), 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				for (int l = 0; l < 10; l++)
				{
					Dust.NewDustDirect(((Entity)target).Center, 10, 10, 87, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 75, default(Color), 1f).noGravity = true;
				}
			}
		}
		else if (InstrumentType == BardInstrumentType.Wind)
		{
			if (bard.accFabergeEgg && target.IsBossOrRelated())
			{
				bard.accFabergeEggHit++;
				if (bard.accFabergeEggHit >= 25)
				{
					Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<FabergeEggPro>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
					bard.accFabergeEggHit = 0;
				}
			}
		}
		else if (InstrumentType == BardInstrumentType.String && ((ModProjectile)this).Projectile.penetrate != 1)
		{
			((ModProjectile)this).Projectile.damage = (int)((float)((ModProjectile)this).Projectile.damage * bard.bardStringPierceDamage);
			if (bard.accWaxyRosin)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				((Entity)projectile).velocity = ((Entity)projectile).velocity * 1.1f;
			}
			if (((ModProjectile)this).Projectile.damage <= 1 || ((HitInfo)(ref hit)).Damage == 1)
			{
				((ModProjectile)this).Projectile.penetrate = 1;
			}
		}
		int note1 = ModContent.ProjectileType<MixtapeNote>();
		int note2 = ModContent.ProjectileType<MixtapeNote2>();
		if (bard.accMixtape || bard.accDissTrack)
		{
			if (bard.accMixtape)
			{
				target.AddBuff(ModContent.BuffType<Singed>(), 120, false);
			}
			if (bard.accDissTrack)
			{
				target.AddBuff(153, 120, false);
			}
			if (hit.Crit && ((ModProjectile)this).Projectile.type != note1 && ((ModProjectile)this).Projectile.type != note2)
			{
				noteEffect = true;
				int shot = Main.rand.Next(3);
				if (bard.accMixtape)
				{
					int mixTapeDamage = (int)((float)projSpawnDamage * ((float)MixTape.AccDamage / 100f));
					for (int m = 0; m < 6; m++)
					{
						Projectile.NewProjectile(source, ((Entity)target).Center, new Vector2(Utils.NextFloat(Main.rand, -7.5f, 7.5f), Utils.NextFloat(Main.rand, -7.5f, 7.5f)), note1, mixTapeDamage, 2f, ((ModProjectile)this).Projectile.owner, (float)shot, 0f, 0f);
					}
				}
				if (bard.accDissTrack)
				{
					int dissTrackDamage = (int)((float)projSpawnDamage * ((float)DissTrack.AccDamage / 100f));
					for (int n = 0; n < 10; n++)
					{
						Projectile.NewProjectile(source, ((Entity)target).Center, new Vector2(Utils.NextFloat(Main.rand, -12f, 12f), Utils.NextFloat(Main.rand, -12f, 12f)), note2, dissTrackDamage, 3f, ((ModProjectile)this).Projectile.owner, (float)shot, 0f, 0f);
					}
				}
			}
		}
		if (bard.setJester && hit.Crit)
		{
			for (int num = 0; num < Main.maxProjectiles; num++)
			{
				Projectile bell = Main.projectile[num];
				if (((Entity)bell).active && bell.owner == ((ModProjectile)this).Projectile.owner && bell.type == ModContent.ProjectileType<JestersBell>())
				{
					bell.Kill();
				}
			}
			float maxRange = 500 + bard.bardRangeBoost;
			maxRange *= maxRange;
			for (int num2 = 0; num2 < Main.maxNPCs; num2++)
			{
				NPC victim = Main.npc[num2];
				if (victim.CanBeChasedBy((object)((ModProjectile)this).Projectile, true) && ((Entity)victim).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < maxRange)
				{
					victim.AddBuff(ModContent.BuffType<DistortedTimeEnemy>(), 90, false);
				}
			}
			tuneEffect = true;
			Projectile.NewProjectile(source, ((Entity)player).Center.X, ((Entity)player).Center.Y - 50f, 0f, 0f, ModContent.ProjectileType<JestersBell>(), 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
		if (bard.accShockAbsorber.Active && target.IsHostile())
		{
			bard.accShockAbsorberStorage += (ushort)Math.Min(damageDone, 65535);
		}
		BitsByte effects = default(BitsByte);
		((BitsByte)(ref effects))._002Ector(tuneEffect, muteEffect, noteEffect, false, false, false, false, false);
		HitInfo = BitsByte.op_Implicit((byte)0);
		BardOnHitNPC(target, hit, damageDone);
		if (BitsByte.op_Implicit(effects) > 0 || BitsByte.op_Implicit(HitInfo) > 0)
		{
			NetHitNPCEffect(target, effects, HitInfo);
		}
		BitsByte empowerBools = default(BitsByte);
		((BitsByte)(ref empowerBools))._002Ector(hit.Crit, bard.accAutoTuner && Utils.NextFloat(Main.rand) < (float)AutoTuner.LevelIncreaseChance / 100f, false, false, false, false, false, false);
		EmpowermentLoader.OnHitEmpowerments(player, target, empowerBools);
		if (((Entity)target).active)
		{
			return;
		}
		if (InstrumentType == BardInstrumentType.Wind && bard.accFabergeEgg)
		{
			Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<FabergeEggPro>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		if (bard.accFullScore)
		{
			int clapDamage = (int)((float)(projSpawnDamage * FullScore.AccDamage) / 100f);
			int clapType = ModContent.ProjectileType<ClapPro>();
			for (int num3 = 0; num3 < 4; num3++)
			{
				int clap = Projectile.NewProjectile(source, ((Entity)target).Center.X + (float)Main.rand.Next(-20, 21), ((Entity)target).Center.Y + (float)Main.rand.Next(-20, 21), 0f, 0f, clapType, clapDamage, 1f, ((Entity)player).whoAmI, 0f, 0f, 0f);
				Main.projectile[clap].timeLeft = 20 + 15 * num3;
			}
		}
		if (target.damage <= 0 || !target.HasOnDeathEffects() || target.SpawnedFromStatue)
		{
			return;
		}
		float noteChance = 0.1f + bard.bardResourceDrop;
		if (!(Utils.NextFloat(Main.rand) <= noteChance))
		{
			return;
		}
		int item;
		if (!bard.armInspirator)
		{
			item = ((!bard.setNoble) ? Item.NewItem(source, ((Entity)target).Hitbox, ModContent.ItemType<InspirationNote>(), 1, false, 0, false, false) : Item.NewItem(source, ((Entity)target).Hitbox, ModContent.ItemType<InspirationNoteNoble>(), 1, false, 0, false, false));
		}
		else
		{
			item = Item.NewItem(source, ((Entity)target).Hitbox, ModContent.ItemType<InspirationNoteRhapsodist>(), 1, false, 0, false, false);
			Item obj = Main.item[item];
			if (((obj != null) ? obj.ModItem : null) is InspirationNoteRhapsodist note3)
			{
				note3.OwnerRangeBonus = bard.bardRangeBoost;
				note3.OwnerDurationBonus = bard.bardBuffDuration;
			}
		}
		if (Main.netMode == 1)
		{
			NetMessage.SendData(21, -1, -1, (NetworkText)null, item, 1f, 0f, 0f, 0, 0, 0);
		}
	}

	public virtual void BardHitNPCEffect(NPC target, BitsByte hitInfo)
	{
	}

	public sealed override void HitNPCEffect(NPC target, BitsByte netInfo, BitsByte netInfo2)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode != 2)
		{
			if (((BitsByte)(ref netInfo))[0])
			{
				SoundEngine.PlaySound(ref SoundID.Item35, (Vector2?)((Entity)target).Center, (SoundUpdateCallback)null);
			}
			if (((BitsByte)(ref netInfo))[1])
			{
				SoundEngine.PlaySound(ref SoundID.Item42, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			}
			if (((BitsByte)(ref netInfo))[2])
			{
				SoundEngine.PlaySound(ref SoundID.Item73, (Vector2?)((Entity)target).Center, (SoundUpdateCallback)null);
			}
			BardHitNPCEffect(target, netInfo2);
		}
	}
}

using System;
using System.Collections.Generic;
using CalamityBardHealer.Projectiles;
using CalamityMod;
using CalamityMod.Dusts;
using CalamityMod.Projectiles.Typeless;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityBardHealer;

public class ProjectileChanges : GlobalProjectile
{
	public override bool AppliesToEntity(Projectile projectile, bool lateInstatiation)
	{
		return projectile.ModProjectile is Luxor;
	}

	public override bool PreAI(Projectile projectile)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0687: Unknown result type (might be due to invalid IL or missing references)
		//IL_068d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0693: Unknown result type (might be due to invalid IL or missing references)
		//IL_0698: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_0598: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		ModProjectile modProjectile = projectile.ModProjectile;
		Luxor luxor = (Luxor)(object)((modProjectile is Luxor) ? modProjectile : null);
		if (luxor != null && !luxor.moddedOwner.luxorsGiftVanity)
		{
			Color classColor = Color.White;
			DamageClass itemClass = luxor.Owner.HeldItem.DamageType;
			if ((luxor.Owner.HeldItem.axe > 0 || luxor.Owner.HeldItem.hammer > 0 || luxor.Owner.HeldItem.pick > 0) && luxor.lastDamageClass != null)
			{
				itemClass = luxor.lastDamageClass;
			}
			if (itemClass == null)
			{
				return ((GlobalProjectile)this).PreAI(projectile);
			}
			if (itemClass.CountsAsClass((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance))
			{
				classColor = Color.Violet;
				luxor.classType = 6;
			}
			else
			{
				if (!itemClass.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) && !itemClass.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance))
				{
					return ((GlobalProjectile)this).PreAI(projectile);
				}
				classColor = Color.Teal;
				luxor.classType = 7;
			}
			if (luxor.time == 0f || itemClass != luxor.lastDamageClass)
			{
				projectile.netUpdate = true;
				luxor.attackTimer = 60f;
			}
			luxor.lastDamageClass = itemClass;
			float rate = Main.GlobalTimeWrappedHourly * 7f;
			List<Color> eColors = new List<Color>
			{
				Color.Lerp(classColor, Color.White, 0.15f),
				Color.Lerp(classColor, Color.Black, 0.15f)
			};
			int colorIndex = (int)(rate / 2f % (float)eColors.Count);
			Color currentColor = eColors[colorIndex];
			Color nextColor = eColors[(colorIndex + 1) % eColors.Count];
			luxor.usedColor = Color.Lerp(currentColor, nextColor, (rate % 2f > 1f) ? 1f : (rate % 1f));
			((Entity)projectile).velocity = Utils.DirectionTo(((Entity)projectile).Center, luxor.moddedOwner.mouseWorld);
			Vector2 destination = Vector2.Lerp(((Entity)luxor.Owner).Center - ((Entity)projectile).velocity * (70f + 100f * Utils.GetLerpValue(0f, 110f, luxor.attackTimer, true)), ((Entity)luxor.Owner).Center + Vector2.UnitY * -40f, Utils.GetLerpValue(280f, 300f, luxor.idleTimer, true));
			((Entity)projectile).velocity = (destination - ((Entity)projectile).Center) / luxor.followSpeed;
			projectile.rotation = Utils.ToRotation(Utils.DirectionTo(((Entity)projectile).Center, luxor.moddedOwner.mouseWorld)) + (float)Math.PI / 2f;
			luxor.fxFade = (float)Math.Pow(Utils.GetLerpValue(30f, 0f, luxor.attackTimer, true), 3.0) + luxor.postFireBoost;
			if (luxor.idleTimer >= 280f)
			{
				if (luxor.moddedOwner.luxorHit)
				{
					if (luxor.idleTimer > 320f)
					{
						luxor.idleTimer = 320f;
					}
					luxor.idleTimer -= 1f;
				}
				else
				{
					luxor.fxFade = 1f;
					luxor.attackTimer = 40f;
				}
			}
			Color val2;
			if (luxor.attackTimer == 0f && luxor.moddedOwner.luxorHit)
			{
				int attackSpeed = ((luxor.classType == 6) ? 60 : 40);
				int attackDamage = ((luxor.classType == 6) ? 16 : 12);
				float powerMult = Utils.GetLerpValue(-120f, 140f, (float)attackSpeed, true);
				for (int i = 0; i < (int)(20f * powerMult); i++)
				{
					Vector2 dustVel = Utils.RotatedByRandom(Utils.ToRotationVector2(projectile.rotation - (float)Math.PI / 2f), 0.5) * 12f * powerMult;
					Vector2 tipPosition = luxor.tipPosition;
					int num = ModContent.DustType<LightDust>();
					Vector2? val = dustVel * Utils.NextFloat(Main.rand, 0.5f, 1.2f);
					val2 = default(Color);
					Dust obj = Dust.NewDustPerfect(tipPosition, num, val, 0, val2, 1f);
					obj.noGravity = !Utils.NextBool(Main.rand, 3);
					obj.scale = Utils.NextFloat(Main.rand, 0.75f, 1.4f) * powerMult;
					obj.color = luxor.usedColor;
					obj.noLightEmittence = true;
				}
				if (luxor.classType == 6)
				{
					int direction = (Utils.NextBool(Main.rand) ? 1 : (-1));
					Projectile.NewProjectileDirect(((Entity)projectile).GetSource_FromThis((string)null), luxor.tipPosition, Utils.RotatedBy(Utils.DirectionTo(luxor.tipPosition, luxor.moddedOwner.mouseWorld), (double)((float)direction * ((float)Math.PI / 4f) * -0.4f), default(Vector2)) * 10f, ModContent.ProjectileType<LuxorBard>(), (int)((StatModifier)(ref luxor.Owner.GetDamage(itemClass))).ApplyTo((float)attackDamage), 0f, ((Entity)luxor.Owner).whoAmI, (float)direction, 0f, 0f).ArmorPenetration = 35;
				}
				else
				{
					Projectile.NewProjectileDirect(((Entity)projectile).GetSource_FromThis((string)null), luxor.tipPosition, Utils.DirectionTo(luxor.tipPosition, luxor.moddedOwner.mouseWorld) * 6f, ModContent.ProjectileType<LuxorHealer>(), (int)((StatModifier)(ref luxor.Owner.GetDamage(itemClass))).ApplyTo((float)attackDamage), 0f, ((Entity)luxor.Owner).whoAmI, 0f, 0f, 0f).ArmorPenetration = 35;
				}
				SoundStyle soundStyle = default(SoundStyle);
				((SoundStyle)(ref soundStyle))._002Ector("CalamityMod/Sounds/Item/GunShotSmall", 0, (SoundType)0);
				((SoundStyle)(ref soundStyle)).Volume = 0.35f;
				((SoundStyle)(ref soundStyle)).Pitch = Utils.NextFloat(Main.rand, 0.6f, 0.8f);
				SoundEngine.PlaySound(ref soundStyle, (Vector2?)luxor.tipPosition, (SoundUpdateCallback)null);
				soundStyle = SoundID.DD2_WitherBeastCrystalImpact;
				((SoundStyle)(ref soundStyle)).Volume = 0.7f;
				((SoundStyle)(ref soundStyle)).Pitch = 0.2f;
				SoundEngine.PlaySound(ref soundStyle, (Vector2?)luxor.tipPosition, (SoundUpdateCallback)null);
				luxor.attackTimer = attackSpeed;
				luxor.moddedOwner.luxorHit = false;
				if (!CalamityClientConfig.Instance.Photosensitivity)
				{
					luxor.postFireBoost = 1.7f;
				}
				luxor.idleTimer = 0f;
				luxor.rogueChain = true;
				projectile.netUpdate = true;
			}
			if (luxor.attackTimer > 0f)
			{
				luxor.attackTimer -= 1f;
			}
			if (luxor.postFireBoost > 0f)
			{
				luxor.postFireBoost -= 0.2f;
			}
			_ = luxor.time % 2f;
			float idleFade = Utils.GetLerpValue(280f, 300f, luxor.idleTimer, true);
			Vector2 tipPosition2 = luxor.tipPosition;
			val2 = Color.Lerp(luxor.usedColor, Color.Lerp(luxor.usedColor, Color.White, 0.5f), idleFade);
			Lighting.AddLight(tipPosition2, ((Color)(ref val2)).ToVector3() * (0.5f * MathHelper.Lerp(luxor.fxFade, 1f, 0.55f) + 0.35f * idleFade));
			if (luxor.moddedOwner.luxorsGift)
			{
				projectile.timeLeft++;
			}
			else
			{
				projectile.Kill();
			}
			if (luxor.Owner.dead)
			{
				projectile.Kill();
			}
			luxor.time += 1f;
			if (!luxor.moddedOwner.luxorHit && !luxor.moddedOwner.luxorsGiftVanity)
			{
				luxor.idleTimer += 1f;
			}
			return false;
		}
		return ((GlobalProjectile)this).PreAI(projectile);
	}
}

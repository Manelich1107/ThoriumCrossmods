using System;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using RagnarokMod.Utils;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;
using ThoriumMod;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class ExecutionerMark05ThrowPro : ModProjectile, ILocalizedModType, IModType
{
	public bool LockedIn = false;

	public Vector2 boomSpot = Vector2.Zero;

	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 150;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(50f, 50f);
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 0;
	}

	public override void AI()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModProjectile)this).Projectile).direction == 1)
		{
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + MathHelper.ToRadians(45f);
			((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		}
		else
		{
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI - MathHelper.ToRadians(45f);
			((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		}
		Dust dust = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 312, 0f, 0f, 100, default(Color), 1f);
		dust.scale = 0.1f + (float)Main.rand.Next(5);
		dust.fadeIn = 1.5f + (float)Main.rand.Next(5) * 0.1f;
		dust.noGravity = true;
		dust.position = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(new Vector2(1f, 0f), (double)(((ModProjectile)this).Projectile.rotation - 2.1f), default(Vector2)) * 10f;
		NPC npc = ((ModProjectile)this).Projectile.FindNearestNPC(500f);
		if (npc != null)
		{
			((ModProjectile)this).Projectile.HomeInOnTarget((Entity)(object)npc, 22f, 0.15f);
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<MiracleBlight>(), 300, false);
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		target.AddBuff(ModContent.BuffType<MiracleBlight>(), 300, true, false);
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		Mod calamity = ModLoader.GetMod("CalamityMod");
		ModProjectile obj = calamity.Find<ModProjectile>("SupernovaBoom");
		int supernovaBoomType = ((obj != null) ? obj.Type : (-1));
		if (supernovaBoomType != -1)
		{
			int damage = (int)((double)((ModProjectile)this).Projectile.damage * 2.25);
			int index = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_Death((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, supernovaBoomType, damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			if (index >= 0 && index < Main.maxProjectiles)
			{
				Projectile newProj = Main.projectile[index];
				newProj.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
				newProj.localAI[0] = 1337f;
				float scaleFactor = 1.5f;
				Vector2 originalSize = default(Vector2);
				((Vector2)(ref originalSize))._002Ector((float)((Entity)newProj).width, (float)((Entity)newProj).height);
				Vector2 oldCenter = ((Entity)newProj).Center;
				newProj.scale *= scaleFactor;
				((Entity)newProj).width = (int)(originalSize.X * scaleFactor);
				((Entity)newProj).height = (int)(originalSize.Y * scaleFactor);
				((Entity)newProj).Center = oldCenter;
			}
		}
		SoundStyle val = new SoundStyle("CalamityMod/Sounds/Item/SupernovaBoom", (SoundType)0);
		SoundEngine.PlaySound(ref val, (Vector2?)null, (SoundUpdateCallback)null);
	}
}

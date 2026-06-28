using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class EnchantedCanePro : ModProjectile
{
	public int timer;

	public float fadeOut = 0.75f;

	public ref float Rotation => ref ((ModProjectile)this).Projectile.ai[0];

	public ref float StateTimer => ref ((ModProjectile)this).Projectile.ai[1];

	public override void SetStaticDefaults()
	{
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionSacrificable[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.minion = true;
		((ModProjectile)this).Projectile.minionSlots = 1f;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 3600;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 30;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		return Color.Lerp(new Color(255, 255, 255, 255), new Color(200, 200, 255, 150), 0.5f) * fadeOut * ((ModProjectile)this).Projectile.Opacity;
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		((Rectangle)(ref hitbox)).Inflate(6, 6);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		Vector2 position = ((Entity)target).Center - new Vector2(5f);
		target.AddBuff(ModContent.BuffType<Paralyzed>(), 60, false);
		for (int k = 0; k < 15; k++)
		{
			int dust = Dust.NewDust(position, 10, 10, Main.rand.Next(3) switch
			{
				0 => 15, 
				1 => 57, 
				_ => 58, 
			}, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -4f, 4f), 75, default(Color), 1.35f);
			Main.dust[dust].noGravity = true;
		}
		StateTimer = 1f;
		((ModProjectile)this).Projectile.NetSync();
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((HitModifiers)(ref modifiers)).HitDirectionOverride = ((!(((Entity)target).Center.X < ((Entity)player).Center.X)) ? 1 : (-1));
	}

	public override void AI()
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		int index = 0;
		int total = player.ownedProjectileCounts[((ModProjectile)this).Type];
		if (((ModProjectile)this).Projectile.numUpdates == -1)
		{
			index = modPlayer.minionEnchantedCaneOrbitingIndex++;
		}
		Rotation += 0.065f;
		Vector2 rotVec = default(Vector2);
		((Vector2)(ref rotVec))._002Ector(0f, 65f);
		int increaseRadiusAt = 12;
		if (total > increaseRadiusAt)
		{
			rotVec.Y += (total - increaseRadiusAt) * ((Entity)((ModProjectile)this).Projectile).width / 2 / 4;
		}
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center + Utils.RotatedBy(rotVec, (double)(Rotation + (float)index * ((float)Math.PI * 2f / (float)total)), default(Vector2));
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		if (player.dead)
		{
			modPlayer.minionEnchantedCane = false;
		}
		if (modPlayer.minionEnchantedCane)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		if (StateTimer > 0f)
		{
			fadeOut = 0.15f;
			((ModProjectile)this).Projectile.friendly = false;
			timer++;
			if (timer > 45)
			{
				for (int i = 0; i < 15; i++)
				{
					int color = Main.rand.Next(3);
					int num6 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, color switch
					{
						0 => 15, 
						1 => 57, 
						_ => 58, 
					}, 0f, 0f, 100, default(Color), 1.15f);
					Main.dust[num6].noGravity = true;
					Dust obj = Main.dust[num6];
					obj.velocity *= 0.75f;
					int num7 = Main.rand.Next(-35, 36);
					int num8 = Main.rand.Next(-35, 36);
					Main.dust[num6].position.X += num7;
					Main.dust[num6].position.Y += num8;
					Main.dust[num6].velocity.X = (0f - (float)num7) * 0.075f;
					Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.075f;
				}
				StateTimer = 0f;
				timer = 0;
			}
		}
		else
		{
			fadeOut = 0.8f;
			((ModProjectile)this).Projectile.friendly = true;
		}
	}

	public override bool? CanHitNPC(NPC target)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (target.noTileCollide)
		{
			return ((ModProjectile)this).CanHitNPC(target);
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (Collision.CanHit(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, ((Entity)target).position, ((Entity)target).width, ((Entity)target).height) || Collision.CanHitLine(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, ((Entity)target).position, ((Entity)target).width, ((Entity)target).height))
		{
			return ((ModProjectile)this).CanHitNPC(target);
		}
		return false;
	}

	public override bool MinionContactDamage()
	{
		return true;
	}
}

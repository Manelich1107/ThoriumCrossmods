using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace CalamityBardHealer.Projectiles;

public class MelterAmp : BardProjectile
{
	public override string Texture => "CalamityMod/Projectiles/Magic/MelterAmp";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<BalanceConfig>().convertItems;
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 3;
	}

	public override void SetBardDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(ModLoader.GetMod("CalamityMod").Find<ModProjectile>("MelterAmp").Type);
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
	}

	public override void AI()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		bool num = ((ModProjectile)this).Projectile.type == ModContent.ProjectileType<MelterAmp>();
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (num)
		{
			if (player.dead)
			{
				((Entity)((ModProjectile)this).Projectile).active = false;
				return;
			}
			if (player.ownedProjectileCounts[ModContent.ProjectileType<MelterAmp>()] > 1)
			{
				((Entity)((ModProjectile)this).Projectile).active = false;
				return;
			}
			if (player.HeldItem.shoot != ModContent.ProjectileType<MelterNote1>())
			{
				((Entity)((ModProjectile)this).Projectile).active = false;
				return;
			}
		}
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.75f, 0.75f, 0.75f);
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			((ModProjectile)this).Projectile.ai[0] += 1f;
			if (((ModProjectile)this).Projectile.ai[0] > 6f)
			{
				((ModProjectile)this).Projectile.ai[0] = 0f;
			}
		}
		if (Main.myPlayer == ((Entity)player).whoAmI && ((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			Vector2 Velocity = Vector2.Normalize(Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center) * 16f;
			((ModProjectile)this).Projectile.ai[0] = 1f;
			int Damage = ((ModProjectile)this).Projectile.damage;
			((ModProjectile)this).Projectile.netUpdate = true;
			if (Utils.HasNaNs(Velocity))
			{
				return;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = Velocity;
			int type = -1;
			if (Utils.NextBool(Main.rand, 2))
			{
				Damage = (int)((float)((ModProjectile)this).Projectile.damage * 1.5f);
				type = ModContent.ProjectileType<MelterNote1>();
			}
			else
			{
				Velocity *= 1.5f;
				type = ModContent.ProjectileType<MelterNote2>();
			}
			int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Velocity, type, Damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter > 5)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			if (++projectile2.frame > 2)
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f)
		{
			((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = Math.Sign(((Entity)((ModProjectile)this).Projectile).velocity.X));
		}
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}

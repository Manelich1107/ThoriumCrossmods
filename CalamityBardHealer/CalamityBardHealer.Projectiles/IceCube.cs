using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;

namespace CalamityBardHealer.Projectiles;

public class IceCube : ModProjectile
{
	public override string Texture => "Terraria/Images/Item_664";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}

	public override void AI()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 255; i++)
		{
			Rectangle hitbox = ((Entity)((ModProjectile)this).Projectile).Hitbox;
			if (((Rectangle)(ref hitbox)).Intersects(((Entity)Main.player[i]).Hitbox) && ((Entity)Main.player[i]).active && !Main.player[i].dead && Main.player[i].statLife < Main.player[i].statLifeMax2 && i != ((ModProjectile)this).Projectile.owner && Main.player[i].team == Main.player[((ModProjectile)this).Projectile.owner].team && HealerHelper.HealPlayer(Main.player[((ModProjectile)this).Projectile.owner], Main.player[i], 7, 60, healEffects: true, delegate(Player p)
			{
				p.AddBuff(ModContent.BuffType<Cured>(), 30, true, false);
			}))
			{
				Main.player[i].AddBuff(ModContent.BuffType<Cured>(), 30, true, false);
				((ModProjectile)this).Projectile.Kill();
			}
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y != 0f)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += ((Entity)((ModProjectile)this).Projectile).velocity.X / 15f;
		}
		else
		{
			((ModProjectile)this).Projectile.rotation = (float)(int)(((ModProjectile)this).Projectile.rotation / ((float)Math.PI / 2f)) * ((float)Math.PI / 2f);
		}
		((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.3f;
		((Entity)((ModProjectile)this).Projectile).velocity.Y *= 0.97f;
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		fallThrough = ((Entity)((ModProjectile)this).Projectile).Center.Y <= ((ModProjectile)this).Projectile.ai[0] || ((Entity)((ModProjectile)this).Projectile).velocity.Y < 0f;
		return true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y != 0f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f;
		}
		return false;
	}
}

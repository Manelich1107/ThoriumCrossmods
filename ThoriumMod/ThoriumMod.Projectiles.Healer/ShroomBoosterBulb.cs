using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Healer;

public class ShroomBoosterBulb : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 46;
		((Entity)((ModProjectile)this).Projectile).height = 41;
		((ModProjectile)this).Projectile.netUpdate = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.timeLeft = 3600;
	}

	public override void AI()
	{
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).velocity.Y = 10f;
		int shroomType = ModContent.ProjectileType<ShroomBooster>();
		if (((ModProjectile)this).Projectile.ai[0] == 0f && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile otherProj = Main.projectile[i];
				if (i != ((Entity)((ModProjectile)this).Projectile).whoAmI && ((Entity)otherProj).active && otherProj.owner == ((ModProjectile)this).Projectile.owner && (otherProj.type == ((ModProjectile)this).Projectile.type || otherProj.type == shroomType))
				{
					otherProj.Kill();
					otherProj.netUpdate = true;
				}
			}
			((ModProjectile)this).Projectile.ai[0] += 1f;
			((ModProjectile)this).Projectile.netUpdate = true;
		}
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (((ModProjectile)this).Projectile.ai[1] >= 0f)
		{
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
				Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y + 2f, 1.15f, -4.5f, shroomType, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y + 2f, 0f, -4.5f, shroomType, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y + 2f, -1.15f, -4.5f, shroomType, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			SoundEngine.PlaySound(ref SoundID.NPCDeath9, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
			((ModProjectile)this).Projectile.frame = 1;
			((ModProjectile)this).Projectile.ai[1] = -90f;
		}
		else if (((ModProjectile)this).Projectile.ai[1] > -86f)
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.NPCDeath1, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		for (int k = 0; k < 15; k++)
		{
			int DustID = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y + 2f), ((Entity)((ModProjectile)this).Projectile).width + 5, ((Entity)((ModProjectile)this).Projectile).height + 5, 5, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 100, default(Color), 2.2f);
			Main.dust[DustID].noGravity = true;
		}
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = false;
		return true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}
}

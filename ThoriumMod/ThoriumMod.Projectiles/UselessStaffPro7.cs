using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class UselessStaffPro7 : ModProjectile
{
	public int alphaIncrease;

	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.aiStyle = 1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).AIType = 14;
	}

	public override void AI()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (!(((ModProjectile)this).Projectile.ai[1] > 0f))
		{
			return;
		}
		alphaIncrease++;
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			int ySearch = 0;
			Vector2 tileSearch = default(Vector2);
			((Vector2)(ref tileSearch))._002Ector(((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y);
			Tile tile = ((Tilemap)(ref Main.tile))[(int)tileSearch.X / 16, (int)tileSearch.Y / 16];
			while (!((Tile)(ref tile)).HasTile || !Main.tileSolid[((Tile)(ref tile)).TileType])
			{
				tile = ((Tilemap)(ref Main.tile))[(int)tileSearch.X / 16, (int)(tileSearch.Y + (float)ySearch) / 16];
				ySearch++;
			}
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y + 76f + (float)ySearch, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.01f, -7f, ModContent.ProjectileType<UselessStaffPro8>(), ((ModProjectile)this).Projectile.damage, 1f, Main.myPlayer, 0f, (float)(alphaIncrease * 8), 0f);
		}
		((ModProjectile)this).Projectile.ai[1] = -5f;
	}
}

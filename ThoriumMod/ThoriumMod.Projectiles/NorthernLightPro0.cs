using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class NorthernLightPro0 : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 40;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 900;
	}

	public override void AI()
	{
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		((ModProjectile)this).Projectile.ai[0] += 1f;
		if (((ModProjectile)this).Projectile.ai[0] > 5f)
		{
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center.X + (float)Main.rand.Next(-90, 90), ((Entity)((ModProjectile)this).Projectile).Center.Y, 0f, 1f, 645, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
			((ModProjectile)this).Projectile.ai[0] = 0f;
		}
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (((ModProjectile)this).Projectile.ai[1] >= 0f)
		{
			SoundEngine.PlaySound(ref SoundID.Item24, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				int type = ModContent.ProjectileType<NorthernLightPro1>();
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center.X + 110f, ((Entity)((ModProjectile)this).Projectile).Center.Y - 8f, -1.5f, 0f, type, 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center.X + 110f, ((Entity)((ModProjectile)this).Projectile).Center.Y, -1.5f, 0f, type, 0, 0f, ((ModProjectile)this).Projectile.owner, 1f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center.X + 110f, ((Entity)((ModProjectile)this).Projectile).Center.Y + 8f, -1.5f, 0f, type, 0, 0f, ((ModProjectile)this).Projectile.owner, 2f, 0f, 0f);
			}
			((ModProjectile)this).Projectile.ai[1] = -20f;
		}
	}
}

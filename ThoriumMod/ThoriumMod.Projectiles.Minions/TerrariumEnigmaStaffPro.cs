using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class TerrariumEnigmaStaffPro : EnigmaShooter
{
	public Color currentColor = new Color(255, 255, 255, 100);

	public int rColor = 255;

	public bool rColorAllow;

	public int gColor = 128;

	public bool gColorAllow = true;

	public int bColor;

	public bool bColorAllow = true;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 8;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionSacrificable[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionTargettingFeature[((ModProjectile)this).Projectile.type] = true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return currentColor * 1f;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.netImportant = true;
		((Entity)((ModProjectile)this).Projectile).width = 46;
		((Entity)((ModProjectile)this).Projectile).height = 46;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.minion = true;
		((ModProjectile)this).Projectile.minionSlots = 1f;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 18000;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).DrawOriginOffsetY = -6;
		inertia = 20f;
		shoot = ModContent.ProjectileType<EnigmaBeam>();
		shootSpeed = 10f;
		shootCool = 30;
	}

	public override void CheckActive()
	{
		Player obj = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = obj.GetThoriumPlayer();
		if (obj.dead)
		{
			modPlayer.minionTerrariumEnigmaStaff = false;
		}
		if (modPlayer.minionTerrariumEnigmaStaff)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
	}

	public override void CreateDust()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight((int)(((Entity)((ModProjectile)this).Projectile).Center.X / 16f), (int)(((Entity)((ModProjectile)this).Projectile).Center.Y / 16f), 0.3f, 0.3f, 0.3f);
		rColor += (rColorAllow ? 10 : (-10));
		gColor += (gColorAllow ? 10 : (-10));
		bColor += (bColorAllow ? 10 : (-10));
		if (rColor >= 255)
		{
			rColorAllow = false;
		}
		else if (rColor <= 0)
		{
			rColorAllow = true;
		}
		if (gColor >= 255)
		{
			gColorAllow = false;
		}
		else if (gColor <= 0)
		{
			gColorAllow = true;
		}
		if (bColor >= 255)
		{
			bColorAllow = false;
		}
		else if (bColor <= 0)
		{
			bColorAllow = true;
		}
		currentColor = new Color(rColor, gColor, bColor, 200);
	}

	public override void SelectFrame()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter >= 3)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
			((ModProjectile)this).Projectile.frame = (((ModProjectile)this).Projectile.frame + 1) % 8;
		}
	}
}

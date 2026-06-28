using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.LightPets;

public class Omega : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.LightPet[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(198);
		((ModProjectile)this).AIType = 198;
		((Entity)((ModProjectile)this).Projectile).width = 54;
		((ModProjectile)this).Projectile.scale = 0.8f;
	}

	public override bool PreAI()
	{
		Main.player[((ModProjectile)this).Projectile.owner].hornet = false;
		return true;
	}

	public override void AI()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			modPlayer.lightPetOmega = false;
		}
		if (modPlayer.lightPetOmega)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		if (((Entity)player).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) > 640000f)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		}
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (!(((ModProjectile)this).Projectile.ai[1] >= 60f))
		{
			return;
		}
		((ModProjectile)this).Projectile.ai[1] = 0f;
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		NPC npc = ((ModProjectile)this).Projectile.FindNearestNPC(300f, absoluteDistance: false);
		if (npc != null)
		{
			IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			Vector2 vector = ((Entity)npc).Center - ((Entity)((ModProjectile)this).Projectile).Center;
			float speed = 5f;
			float mag = ((Vector2)(ref vector)).Length();
			if (mag > speed)
			{
				mag = speed / mag;
				vector *= mag;
			}
			Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center, vector, ModContent.ProjectileType<OmegaBeam>(), 20, 1f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
	}
}

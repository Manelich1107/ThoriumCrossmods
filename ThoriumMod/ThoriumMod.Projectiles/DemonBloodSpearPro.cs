using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class DemonBloodSpearPro : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 26;
		((ModProjectile)this).Projectile.aiStyle = 19;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).AIType = 49;
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().DemonBloodEffect_ModifyHit(target, ref modifiers);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		player.GetThoriumPlayer().DemonBloodEffect_OnHit(((Entity)player).GetSource_OnHit((Entity)(object)target, (string)null), target, hit, damageDone);
	}

	public override void AI()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 3))
		{
			int DustID = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y + 2f), ((Entity)((ModProjectile)this).Projectile).width + 5, ((Entity)((ModProjectile)this).Projectile).height + 5, 5, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 100, default(Color), 2.2f);
			Main.dust[DustID].noGravity = true;
		}
	}
}

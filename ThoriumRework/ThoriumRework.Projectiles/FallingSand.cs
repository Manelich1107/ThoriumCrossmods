using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class FallingSand : ModProjectile
{
	public override string Texture => "Terraria/Images/Projectile_31";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().bird;
	}

	public override void SetDefaults()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModContent.GetInstance<CompatConfig>().defenseDamage)
		{
			calamity.Call(new object[3]
			{
				"SetDefenseDamageProjectile",
				((ModProjectile)this).Projectile,
				true
			});
		}
		((ModProjectile)this).Projectile.CloneDefaults(31);
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.trap = false;
		((ModProjectile)this).Projectile.aiStyle = -1;
	}

	public override void AI()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 2))
		{
			Main.dust[Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 32, 0f, ((Entity)((ModProjectile)this).Projectile).velocity.Y / 2f, 0, default(Color), 1f)].velocity.X *= 0.4f;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.1f;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).position.X -= 32f;
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).width = ((Entity)projectile).width + 64;
		for (int i = 0; i < 20; i++)
		{
			Dust obj = Main.dust[Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 32, 0f, 0f, 0, default(Color), 1f)];
			obj.velocity = (obj.position - ((Entity)((ModProjectile)this).Projectile).Bottom) * 0.2f - Vector2.UnitY;
		}
		((ModProjectile)this).Projectile.Damage();
	}
}

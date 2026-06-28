using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumRework.Projectiles;

public class SoulBleed : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().masterDrops;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 12;
		((Entity)((ModProjectile)this).Projectile).height = 12;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.extraUpdates = 2;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override void AI()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] < 0f)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Player player = Main.player[(int)((ModProjectile)this).Projectile.ai[0]];
		Rectangle hitbox = ((Entity)((ModProjectile)this).Projectile).Hitbox;
		if (((Rectangle)(ref hitbox)).Intersects(((Entity)player).Hitbox))
		{
			int healAmount = (int)((float)player.statLifeMax2 * 0.02f);
			PlayerHelper.HealLife(player, healAmount, player, true, true);
			PlayerHelper.GetThoriumPlayer(player).mostRecentHeal = healAmount;
			PlayerHelper.GetThoriumPlayer(player).mostRecentHealer = ((Entity)player).whoAmI;
			((ModProjectile)this).Projectile.Kill();
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(((Entity)player).Center - ((Entity)((ModProjectile)this).Projectile).Center) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			Dust obj = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, (((ModProjectile)this).Projectile.timeLeft % 2 == 0) ? 6 : 156, (Vector2?)Vector2.Zero, 0, default(Color), 1f);
			obj.noGravity = true;
			obj.scale = 1.5f * ((ModProjectile)this).Projectile.scale;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		return false;
	}
}

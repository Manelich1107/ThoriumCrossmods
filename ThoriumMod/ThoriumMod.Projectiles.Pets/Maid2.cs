using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Pets;

public class Maid2 : Maid1
{
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.spriteDirection > 0)
		{
			ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, lightColor, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value);
		}
	}
}

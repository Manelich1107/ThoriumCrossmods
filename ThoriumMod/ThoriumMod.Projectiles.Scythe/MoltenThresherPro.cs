using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Scythe;

public class MoltenThresherPro : ScythePro
{
	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(116f);
		dustOffset = new Vector2(-14f, 10f);
		dustCount = 2;
		dustType = 174;
	}

	public override void ModifyDust(Dust dust, Vector2 position, int scytheIndex)
	{
		if (Utils.NextBool(Main.rand, dustCount))
		{
			dust.noLight = false;
		}
		dust.scale = 1.15f;
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (Utils.NextBool(Main.rand, 2))
		{
			target.AddBuff(24, 120, false);
		}
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, Color.White * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Glowmask", (AssetRequestMode)2).Value);
	}
}

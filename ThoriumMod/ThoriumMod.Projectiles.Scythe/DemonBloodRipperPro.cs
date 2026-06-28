using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Scythe;

public class DemonBloodRipperPro : ScythePro
{
	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(124f);
		dustCount = 2;
		dustType = 90;
		dustOffset = new Vector2(-18f, 6f);
	}

	public override void ModifyDust(Dust dust, Vector2 position, int scytheIndex)
	{
		dust.scale = 1.2f;
		dust.noLight = false;
	}

	public override void SafeModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().DemonBloodEffect_ModifyHit(target, ref modifiers);
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		player.GetThoriumPlayer().DemonBloodEffect_OnHit(((Entity)player).GetSource_OnHit((Entity)(object)target, (string)null), target, hit, damageDone);
	}
}

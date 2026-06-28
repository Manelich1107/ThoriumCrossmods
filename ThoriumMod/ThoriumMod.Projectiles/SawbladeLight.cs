using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Donate;

namespace ThoriumMod.Projectiles;

public class SawbladeLight : Sawblade
{
	public override LocalizedText DisplayName => ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Donate.SawbladeLight>()).DisplayName;

	public override void SetDefaults()
	{
		base.SetDefaults();
		((Entity)((ModProjectile)this).Projectile).height = 34;
		((Entity)((ModProjectile)this).Projectile).width = 34;
		dustId = 86;
		shaderId = 0;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (Utils.NextBool(Main.rand, 3))
		{
			target.AddBuff(31, 90, false);
		}
	}
}

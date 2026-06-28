using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Donate;

namespace ThoriumMod.Projectiles;

public class SawbladeMolten : Sawblade
{
	public override LocalizedText DisplayName => ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Donate.SawbladeMolten>()).DisplayName;

	public override void SetDefaults()
	{
		base.SetDefaults();
		((Entity)((ModProjectile)this).Projectile).height = 34;
		((Entity)((ModProjectile)this).Projectile).width = 34;
		dustId = 174;
		shaderId = 0;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (Utils.NextBool(Main.rand, 2))
		{
			target.AddBuff(24, 300, false);
		}
	}
}

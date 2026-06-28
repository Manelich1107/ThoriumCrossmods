using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Items.Donate;

namespace ThoriumMod.Projectiles;

public class SawbladeFrozen : Sawblade
{
	public override LocalizedText DisplayName => ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Donate.SawbladeFrozen>()).DisplayName;

	public override void SetDefaults()
	{
		base.SetDefaults();
		((Entity)((ModProjectile)this).Projectile).height = 34;
		((Entity)((ModProjectile)this).Projectile).width = 34;
		dustId = 92;
		shaderId = 0;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (Utils.NextBool(Main.rand, 2))
		{
			target.AddBuff(ModContent.BuffType<Freezing>(), 90, false);
		}
	}
}

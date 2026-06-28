using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Projectiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Tracker;

[LegacyName(new string[] { "BlackBlade" })]
public class TheBlackBlade : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 50;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		shadowDamage = true;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 12;
		((ModItem)this).Item.useAnimation = 12;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<TheBlackBladePro>();
		((ModItem)this).Item.shootSpeed = 15f;
	}

	public override void OnHitNPC(Player player, NPC target, HitInfo hit, int damageDone)
	{
		if (target.IsHostile())
		{
			player.AddBuff(ModContent.BuffType<DarknessWithin>(), 600, true, false);
			player.GetThoriumPlayer().darkFocus++;
			if (player.GetThoriumPlayer().darkFocus >= 50)
			{
				target.AddBuff(ModContent.BuffType<Wither>(), 180, false);
			}
		}
	}
}

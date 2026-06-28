using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.NPCItems;

[LegacyName(new string[] { "DetachedUFOBlaster" })]
public class DetachedBlaster : ModItem
{
	public override void SetDefaults()
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 28;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.crit = 6;
		((ModItem)this).Item.mana = 10;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 28;
		((ModItem)this).Item.useAnimation = 28;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.UseSound = SoundID.Item12;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<DetachedBlast>();
		((ModItem)this).Item.shootSpeed = 10f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Vector2.Zero;
	}
}

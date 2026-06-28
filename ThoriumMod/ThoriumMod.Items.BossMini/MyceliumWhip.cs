using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.BossMini;

public class MyceliumWhip : ModItem
{
	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.value = Item.sellPrice(0, 8, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.useAnimation = 45;
		((ModItem)this).Item.useTime = 45;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.damage = 45;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<MyceliumWhipPro>();
		((ModItem)this).Item.shootSpeed = 12f;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.DamageType = DamageClass.MeleeNoSpeed;
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		velocity *= 1.2f;
	}

	public override bool CanUseItem(Player player)
	{
		return player.ownedProjectileCounts[((ModItem)this).Item.shoot] < 1;
	}
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.ArcaneArmor;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class BalanceBloom : ThoriumItem
{
	public static readonly int HealAmount = 2;

	public override void SetDefaults()
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.mana = 10;
		((ModItem)this).Item.damage = 40;
		healType = HealType.Ally;
		healAmount = HealAmount;
		healDisplay = true;
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 40, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(4);
		((ModItem)this).Item.UseSound = SoundID.Item32;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<BalanceBloomPro>();
		((ModItem)this).Item.shootSpeed = 15f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		float numberProjectiles = 5f;
		float rotation = MathHelper.ToRadians(12f);
		for (int i = 0; (float)i < numberProjectiles; i++)
		{
			Vector2 perturbedSpeed = Utils.RotatedBy(velocity, (double)MathHelper.Lerp(0f - rotation, rotation, (float)i / (numberProjectiles - 1f)), default(Vector2)) * 1f;
			type = ((i != 1 && i != 3) ? ModContent.ProjectileType<BalanceBloomPro>() : ModContent.ProjectileType<BalanceBloomPro2>());
			Projectile.NewProjectile((IEntitySource)(object)source, position, perturbedSpeed, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleBalanceBloom, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(ModContent.ItemType<Petal>(), 18);
		donatorRecipe.AddIngredient(528, 1);
		donatorRecipe.AddIngredient(527, 1);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}

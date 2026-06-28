using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.BossThePrimordials.Aqua;

[LegacyName(new string[] { "SevenSeasBreaker" })]
public class SevenSeasDevastator : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 10;
		((ModItem)this).Item.damage = 275;
		((ModItem)this).Item.rare = ModContent.RarityType<BloodOrangeRarity>();
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.useAnimation = 45;
		((ModItem)this).Item.useTime = 45;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 7f;
		((ModItem)this).Item.value = Item.sellPrice(0, 20, 0, 0);
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<SevenSeasDevastatorPro>();
		((ModItem)this).Item.shootSpeed = 18f;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.DamageType = DamageClass.MeleeNoSpeed;
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		velocity *= 1.6f;
	}

	public override bool CanUseItem(Player player)
	{
		return player.ownedProjectileCounts[((ModItem)this).Item.shoot] < 1;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<OceanEssence>(), 3);
		obj.AddTile(412);
		obj.Register();
	}
}

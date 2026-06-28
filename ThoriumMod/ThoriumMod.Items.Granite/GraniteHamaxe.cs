using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Granite;

public class GraniteHamaxe : ModItem
{
	public override void SetDefaults()
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 15;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.damage = 11;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((ModItem)this).Item.hammer = 65;
		((ModItem)this).Item.axe = 17;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.attackSpeedOnlyAffectsWeaponAnimation = true;
	}

	public override void MeleeEffects(Player player, Rectangle hitbox)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Dust.NewDust(new Vector2((float)hitbox.X, (float)hitbox.Y), hitbox.Width, hitbox.Height, 59, 0f, 0f, 0, default(Color), 1f);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<GraniteEnergyCore>(), 10);
		obj.AddTile(16);
		obj.Register();
	}
}

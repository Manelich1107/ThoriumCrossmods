using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

public class WoodenWhistle : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Wind;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<ResourceMaximum>(1);
	}

	public override void SetBardDefaults()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 7;
		base.InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 25;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.scale = 0.8f;
		((ModItem)this).Item.holdStyle = 3;
		((ModItem)this).Item.useTime = 16;
		((ModItem)this).Item.useAnimation = 16;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 20);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.UseSound = ThoriumSounds.Whistle_Sound;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<WhistlePro>();
		((ModItem)this).Item.shootSpeed = 7.5f;
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		Vector2 muzzleOffset = Vector2.Normalize(velocity) * 25f;
		if (MiscHelper.CanHitLine(position, position + muzzleOffset))
		{
			position += muzzleOffset;
		}
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(4f, -2f);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(9, 8);
		obj.AddTile(18);
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(1);
		obj2.AddIngredient(5215, 8);
		obj2.AddTile(18);
		obj2.Register();
	}
}

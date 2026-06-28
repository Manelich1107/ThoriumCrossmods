using CalamityMod.Items;
using CalamityMod.Items.Materials;
using CalamityMod.Items.Placeables.Ores;
using CalamityMod.Rarities;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles.BardPro.Electronic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Sounds;

namespace RagnarokMod.Items.BardItems.Electronic;

public class Arpeggiator : BardItem
{
	private int counter = 1;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)5;

	public override void SetStaticDefaults()
	{
		base.Empowerments.AddInfo<EmpowermentProlongation>((byte)3, 0);
		base.Empowerments.AddInfo<AttackSpeed>((byte)4, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 200;
		((BardItem)this).InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 50;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.scale = 1f;
		((ModItem)this).Item.useTime = 5;
		((ModItem)this).Item.useAnimation = 5;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 20f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityDarkBlueBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<CosmicPurple>();
		((ModItem)this).Item.UseSound = ThoriumSounds.BlackMidi;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ArpeggiatorPro1>();
		((ModItem)this).Item.shootSpeed = 20f;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		Vector2 offset = Utils.RotatedBy(velocity, 1.5707963705062866, default(Vector2));
		Vector2 offset2 = Vector2.Normalize(offset) * -30f;
		Vector2 offset3 = Vector2.Normalize(offset) * -15f;
		Vector2 offset4 = Vector2.Normalize(offset) * 0f;
		Vector2 offset5 = Vector2.Normalize(offset) * 15f;
		Vector2 offset6 = Vector2.Normalize(offset) * 30f;
		if (counter == 1)
		{
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position + offset6, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position + offset2, velocity, ModContent.ProjectileType<ArpeggiatorPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		if (counter == 2)
		{
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position + offset5, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position + offset3, velocity, ModContent.ProjectileType<ArpeggiatorPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		if (counter == 3)
		{
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position + offset4, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position + offset4, velocity, ModContent.ProjectileType<ArpeggiatorPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		if (counter == 4)
		{
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position + offset3, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position + offset5, velocity, ModContent.ProjectileType<ArpeggiatorPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		if (counter == 5)
		{
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position + offset2, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position + offset6, velocity, ModContent.ProjectileType<ArpeggiatorPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		if (counter == 6)
		{
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position + offset3, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position + offset5, velocity, ModContent.ProjectileType<ArpeggiatorPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		if (counter == 7)
		{
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position + offset4, velocity, ModContent.ProjectileType<ArpeggiatorPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position + offset4, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		if (counter == 8)
		{
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position + offset5, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position + offset3, velocity, ModContent.ProjectileType<ArpeggiatorPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			counter = 0;
		}
		counter++;
		return false;
	}

	public override void AddRecipes()
	{
		Recipe recipe = Recipe.Create(((ModItem)this).Item.type, 1);
		recipe.AddIngredient(ModContent.ItemType<CosmiliteBar>(), 12);
		recipe.AddIngredient(ModContent.ItemType<GrandPiano>(), 1);
		recipe.AddIngredient(ModContent.ItemType<BloodstoneCore>(), 8);
		recipe.AddIngredient(ModContent.ItemType<ExodiumCluster>(), 30);
		recipe.AddTile<CosmicAnvil>();
		recipe.Register();
	}
}

using System;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.ArcaneArmor;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class FlightMask : ThoriumItem
{
	public static int wingsSlot = -1;

	public static Lazy<Asset<Texture2D>> wingAsset;

	public override void Load()
	{
		wingsSlot = EquipLoader.AddEquipTexture(((ModType)this).Mod, ((ModItem)this).Texture + "_WingsFake", (EquipType)9, (ModItem)null, ((ModType)this).Name + "_Wings", (EquipTexture)(object)new FlightWingsTexture());
		if (!Main.dedServ)
		{
			wingAsset = new Lazy<Asset<Texture2D>>(() => ModContent.Request<Texture2D>(((ModItem)this).Texture + "_Wings", (AssetRequestMode)2));
		}
	}

	public override void SetStaticDefaults()
	{
		ThoriumEquipTextureSystem.MapEquipTextureToDyeSlot(wingsSlot, (EquipType)9, (EquipType)9);
	}

	public override void SetDefaults()
	{
		isThrower = true;
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 60, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.defense = 4;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Throwing);
		damage += 0.05f;
		player.GetCritChance(DamageClass.Throwing) += 6f;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<FlightMail>())
		{
			return legs.type == ModContent.ItemType<FlightBoots>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.setBonus = "You can now briefly fly";
		player.GetThoriumPlayer().setFlight = true;
		player.jumpBoost = true;
		player.noFallDmg = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(320, 6);
		obj.AddTile(ModContent.TileType<global::ThoriumMod.Tiles.ArcaneArmorFabricator>());
		obj.Register();
	}
}

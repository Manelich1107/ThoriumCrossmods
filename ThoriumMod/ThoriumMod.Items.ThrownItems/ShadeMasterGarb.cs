using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.ThrownItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class ShadeMasterGarb : ThoriumItem
{
	private int backSlot = -1;

	public override void Load()
	{
		if (!Main.dedServ)
		{
			backSlot = EquipLoader.AddEquipTexture(((ModType)this).Mod, ((ModItem)this).Texture + "_Back", (EquipType)5, (ModItem)null, ((ModType)this).Name + "_Back", (EquipTexture)null);
		}
	}

	public override void SetStaticDefaults()
	{
		Sets.IncludedCapeBack[((ModItem)this).Item.bodySlot] = backSlot;
		Sets.IncludedCapeBackFemale[((ModItem)this).Item.bodySlot] = backSlot;
	}

	public override void SetDefaults()
	{
		isThrower = true;
		((Entity)((ModItem)this).Item).width = 42;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 70, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.defense = 20;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Throwing);
		damage += 0.15f;
		player.GetAttackSpeed(DamageClass.Throwing) += 0.1f;
		player.ThrownVelocity += 0.3f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<DarkMatter>(), 16);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
	}

	public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.BasicInWorldDraw(spriteBatch, ((ModType)this).Mod.Assets.Request<Texture2D>("Glow/ShadeMasterGarb_Glow", (AssetRequestMode)2).Value, Color.White, rotation, scale);
	}
}

using CalamityMod.Items;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Projectiles.BardPro.Electronic;
using RagnarokMod.Riffs;
using RagnarokMod.Riffs.RiffTypes;
using RagnarokMod.Sounds;
using RagnarokMod.Utils;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;

namespace RagnarokMod.Items.BardItems.Electronic;

public class DevourerOfSines : RiffInstrumentBase
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)5;

	public override SoundStyle RiffSound => RagnarokModSounds.devourerriff;

	public override SoundStyle NormalSound => RagnarokModSounds.devourersine;

	public override byte RiffType => RiffLoader.RiffType<DevourerRiff>();

	public override void SetStaticDefaults()
	{
		((BardItem)this).Empowerments.AddInfo<FlightTime>((byte)5, 0);
		((BardItem)this).Empowerments.AddInfo<EmpowermentProlongation>((byte)4, 0);
	}

	public override void SetBardDefaults()
	{
		((ModItem)this).Item.damage = 811;
		((BardItem)this).InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 88;
		((Entity)((ModItem)this).Item).height = 88;
		((ModItem)this).Item.useTime = 23;
		((ModItem)this).Item.useAnimation = 23;
		((ModItem)this).Item.useStyle = 12;
		((ModItem)this).Item.holdStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityDarkBlueBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<CosmicPurple>();
		((ModItem)this).Item.shoot = ModContent.ProjectileType<DevourerSineBeam>();
		((ModItem)this).Item.shootSpeed = 11f;
		((ModItem)this).Item.crit = 24;
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.channel = false;
		}
		else
		{
			((ModItem)this).Item.channel = true;
		}
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-18f, 20f);
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += new Vector2(-2f, 10f) * -player.Directions;
		player.HeldItem.scale = 0.5f;
	}

	public override void UseStyle(Player player, Rectangle heldItemFrame)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += new Vector2(-2f, 10f) * -player.Directions;
	}

	public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return DrawHelper.DrawItemInWorldScaled(((ModItem)this).Item, spriteBatch, lightColor, ref rotation, ref scale, 0.5f);
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient<CosmiliteBar>(12).AddTile<CosmicAnvil>()
			.Register();
	}
}

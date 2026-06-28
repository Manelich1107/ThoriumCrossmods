using CalamityMod.Items;
using CalamityMod.Items.Materials;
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
using ThoriumMod.Sounds;

namespace RagnarokMod.Items.BardItems.Electronic;

public class Korobeiniki : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)5;

	public override void SetStaticDefaults()
	{
		base.Empowerments.AddInfo<EmpowermentProlongation>((byte)4, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 250;
		((BardItem)this).InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 31;
		((Entity)((ModItem)this).Item).height = 16;
		((ModItem)this).Item.scale = 1.5f;
		((ModItem)this).Item.useTime = 7;
		((ModItem)this).Item.useAnimation = 7;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 20f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityVioletBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<BurnishedAuric>();
		((ModItem)this).Item.UseSound = ThoriumSounds.Didgeridoo;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<KorobeinikiPro1>();
		((ModItem)this).Item.shootSpeed = 0.1f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-2f, 0f);
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		Vector2 vector = default(Vector2);
		for (int i = 0; i < 3; i++)
		{
			float num = ((Vector2)(ref velocity)).Length();
			float fallspeedmult = 300f;
			float projSpeed = num;
			float x = Main.MouseWorld.X + Utils.NextFloat(Main.rand, -50f, 50f);
			float y = Main.MouseWorld.Y - 850f + (float)i * 20f;
			((Vector2)(ref vector))._002Ector(x, y);
			Vector2 vel = Main.MouseWorld - vector;
			vel.X += Utils.NextFloat(Main.rand, -130f, 130f);
			vel.Y += Utils.NextFloat(Main.rand, -260f, 260f);
			float n = ((Vector2)(ref vel)).Length();
			n = projSpeed / n;
			vel.X *= n;
			vel.Y *= n * fallspeedmult;
			int type2 = Utils.Next<int>(Main.rand, new int[7]
			{
				type,
				ModContent.ProjectileType<KorobeinikiPro2>(),
				ModContent.ProjectileType<KorobeinikiPro3>(),
				ModContent.ProjectileType<KorobeinikiPro4>(),
				ModContent.ProjectileType<KorobeinikiPro5>(),
				ModContent.ProjectileType<KorobeinikiPro6>(),
				ModContent.ProjectileType<KorobeinikiPro7>()
			});
			Projectile.NewProjectileDirect((IEntitySource)(object)source, vector, vel, type2, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe recipe = Recipe.Create(((ModItem)this).Item.type, 1);
		recipe.AddIngredient(ModContent.ItemType<AuricBar>(), 12);
		recipe.AddIngredient(ModContent.ItemType<MysteriousCircuitry>(), 12);
		recipe.AddIngredient(ModContent.ItemType<DubiousPlating>(), 12);
		recipe.AddIngredient(ModContent.ItemType<AscendantSpiritEssence>(), 12);
		recipe.AddTile<CosmicAnvil>();
		recipe.Register();
	}
}

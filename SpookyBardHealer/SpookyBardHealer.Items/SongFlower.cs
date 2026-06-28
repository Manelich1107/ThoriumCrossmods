using Microsoft.Xna.Framework;
using SpookyBardHealer.Projectiles;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Sounds;

namespace SpookyBardHealer.Items;

public class SongFlower : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<Defense>((byte)2, 0);
		base.Empowerments.AddInfo<DamageReduction>((byte)2, 0);
		base.Empowerments.AddInfo<LifeRegeneration>((byte)2, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 76;
		((Entity)((ModItem)this).Item).height = 80;
		((ModItem)this).Item.holdStyle = 5;
		((ModItem)this).Item.useStyle = 12;
		((ModItem)this).Item.useTime = 16;
		((ModItem)this).Item.useAnimation = 16;
		((ModItem)this).Item.damage = 36;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 1.5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 15, 0, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 14f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<SongFlowerPetal>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = ThoriumSounds.SunflareString_Sound;
		((BardItem)this).InspirationCost = 1;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
	}

	public override void AddRecipes()
	{
		Mod spooky = default(Mod);
		if (ModLoader.TryGetMod("Spooky", ref spooky))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(spooky.Find<ModItem>("PlantChunk").Type, 18).AddIngredient(313, 3)
				.AddTile(134)
				.Register();
		}
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += new Vector2(-18f, 16f) * player.Directions;
	}

	public override void UseItemFrame(Player player)
	{
		((ModItem)this).HoldItemFrame(player);
	}
}

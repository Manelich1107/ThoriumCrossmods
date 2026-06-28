using Microsoft.Xna.Framework;
using SOTSBardHealer.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;

namespace SOTSBardHealer.Items;

public class AncientHarp : BardItem
{
	private int counter;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Type] = true;
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<LifeRegeneration>((byte)1, 0);
		base.Empowerments.AddInfo<Defense>((byte)2, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 32;
		((Entity)((ModItem)this).Item).height = 58;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.useTime = 8;
		((ModItem)this).Item.useAnimation = 24;
		((ModItem)this).Item.reuseDelay = 16;
		((ModItem)this).Item.damage = 18;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 1.5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 25, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 4f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SOTSBardHealer.Projectiles.AncientHarp>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((BardItem)this).InspirationCost = 1;
		((ModItem)this).Item.UseSound = SoundID.Item26;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		counter++;
		int modN = counter % 5 - 2;
		float scaleOff = 0.25f * (float)modN;
		if (Main.myPlayer == Main.myPlayer)
		{
			position += Vector2.Normalize(velocity) * 18f;
			float xOff = Utils.NextFloat(Main.rand, -1f, 1f);
			float yOff = Utils.NextFloat(Main.rand, -1f, 1f);
			int p = Projectile.NewProjectile((IEntitySource)(object)source, position.X + xOff * 5f, position.Y + yOff * 5f, velocity.X + xOff, velocity.Y + yOff, type, damage, knockback, ((Entity)player).whoAmI, 0f, scaleOff + Utils.NextFloat(Main.rand, -0.15f, 0.15f), 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Mod sots = default(Mod);
		if (ModLoader.TryGetMod("SOTS", ref sots))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(sots.Find<ModItem>("CursedMatter").Type, 7).AddIngredient(sots.Find<ModItem>("RoyalRubyShard").Type, 10)
				.AddTile(16)
				.Register();
		}
	}

	public override void HoldStyle(Player player, Rectangle itemFrame)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation -= Utils.ToRotationVector2(player.itemRotation) * 18f * (float)((Entity)player).direction;
	}

	public override void UseStyle(Player player, Rectangle itemFrame)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).HoldStyle(player, itemFrame);
	}
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Items.Darksteel;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Sounds;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

public class Bassoon : BardItem
{
	public static readonly int RightClickCost = 4;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { RightClickCost });

	public override BardInstrumentType InstrumentType => BardInstrumentType.Wind;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<ResourceGrabRange>(3);
		Empowerments.AddInfo<ResourceConsumptionChance>(3);
	}

	public override void SetBardDefaults()
	{
		((ModItem)this).Item.damage = 74;
		base.InspirationCost = 2;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.scale = 1f;
		((ModItem)this).Item.useTime = 18;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.holdStyle = 3;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<BassoonPro>();
		((ModItem)this).Item.shootSpeed = 10f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-16f, -6f);
	}

	public override void ModifyInspirationCost(Player player, ref int cost)
	{
		if (player.altFunctionUse == 2)
		{
			cost = RightClickCost;
		}
	}

	public override bool CanPlayInstrument(Player player)
	{
		if (player.altFunctionUse == 2 && player.ownedProjectileCounts[((ModItem)this).Item.shoot] == 0)
		{
			return false;
		}
		return true;
	}

	public override void BardUseAnimation(Player player)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.UseSound = SoundID.Item88;
		}
		else
		{
			((ModItem)this).Item.UseSound = ThoriumSounds.Bassoon_Sound;
		}
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse != 2)
		{
			Vector2 muzzleOffset = Vector2.Normalize(velocity) * 35f;
			if (MiscHelper.CanHitLine(position, position + muzzleOffset))
			{
				position += muzzleOffset;
			}
		}
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		if (player.altFunctionUse == 2)
		{
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile projectile = Main.projectile[i];
				if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.type == type && projectile.ModProjectile is BassoonPro bomb)
				{
					bomb.AIMode = BassoonPro.AIModes.Exploding;
					projectile.netUpdate = true;
				}
			}
			return false;
		}
		return true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<DarkMatter>(), 6);
		obj.AddIngredient(ModContent.ItemType<aDarksteelAlloy>(), 8);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
	}
}

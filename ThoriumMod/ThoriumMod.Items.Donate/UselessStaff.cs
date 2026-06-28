using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Depths;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class UselessStaff : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 40;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.mana = 15;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(4);
		((ModItem)this).Item.UseSound = SoundID.Item34;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<UselessStaffPro>();
		((ModItem)this).Item.shootSpeed = 3f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-6f, -2f);
	}

	public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
	{
		if (Main.HoverItem == ((ModItem)this).Item)
		{
			return;
		}
		if (player.altFunctionUse == 2)
		{
			mult = 0f;
			return;
		}
		float newMult = player.GetThoriumPlayer().itemUselessStaffStage switch
		{
			UselessStaffStage.Exorcise => 1f, 
			UselessStaffStage.Reflect => 2f, 
			UselessStaffStage.Drown => 2f, 
			_ => -1f, 
		};
		if (newMult >= 0f)
		{
			mult = newMult;
		}
	}

	public override void UseAnimation(Player player)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.UseSound = SoundID.Item9;
			return;
		}
		Item item = ((ModItem)this).Item;
		item.UseSound = (SoundStyle)(player.GetThoriumPlayer().itemUselessStaffStage switch
		{
			UselessStaffStage.Exorcise => SoundID.Item43, 
			UselessStaffStage.Reflect => SoundID.Item9, 
			UselessStaffStage.Drown => SoundID.Item43, 
			_ => SoundID.Item34, 
		});
	}

	public override float UseSpeedMultiplier(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			return 2f;
		}
		return player.GetThoriumPlayer().itemUselessStaffStage switch
		{
			UselessStaffStage.Exorcise => 1f, 
			UselessStaffStage.Reflect => 1f, 
			UselessStaffStage.Drown => 1f, 
			_ => 1f, 
		};
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		Vector2 muzzleOffset = Vector2.Normalize(velocity) * 20f;
		if (Collision.CanHit(position, 0, 0, position + muzzleOffset, 0, 0))
		{
			position += muzzleOffset;
		}
		if (player.altFunctionUse == 2)
		{
			ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
			thoriumPlayer.itemUselessStaffFade = 1.8f;
			MiscHelper.CycleEnum(ref thoriumPlayer.itemUselessStaffStage);
		}
		else
		{
			ThoriumPlayer thoriumPlayer2 = player.GetThoriumPlayer();
			if (thoriumPlayer2.itemUselessStaffStage == UselessStaffStage.Exorcise)
			{
				Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, Main.myPlayer, Main.MouseWorld.X, Main.MouseWorld.Y, 0f);
			}
			else if (thoriumPlayer2.itemUselessStaffStage == UselessStaffStage.Reflect)
			{
				Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, ModContent.ProjectileType<UselessStaffPro3>(), (int)((float)damage * 0.5f), knockback * 8f, Main.myPlayer, 0f, 0f, 0f);
			}
			else if (thoriumPlayer2.itemUselessStaffStage == UselessStaffStage.Drown)
			{
				Projectile.NewProjectile((IEntitySource)(object)source, position, Vector2.Zero, ModContent.ProjectileType<UselessStaffPro5>(), (int)((float)damage * 1.5f), knockback, Main.myPlayer, 0f, 0f, 0f);
			}
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleUselessStaff, ((ModItem)this).Type);
		donatorRecipe.AddRecipeGroup(ThoriumRecipes.AnyMythrilBarGroup, 14);
		donatorRecipe.AddIngredient(520, 12);
		donatorRecipe.AddIngredient(ModContent.ItemType<AquaiteBar>(), 12);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}

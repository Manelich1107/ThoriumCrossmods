using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Icy;
using ThoriumMod.Items.Mechs;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class SnowWhite : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 38;
		((ModItem)this).Item.mana = 10;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 12;
		((ModItem)this).Item.useAnimation = 12;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 6, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(6);
		((ModItem)this).Item.UseSound = SoundID.Item34;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<SnowWhitePro1>();
		((ModItem)this).Item.shootSpeed = 8.5f;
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
		float newMult = player.GetThoriumPlayer().itemSnowWhiteStage switch
		{
			SnowWhiteStage.Normal => 0f, 
			SnowWhiteStage.Fire => 1.5f, 
			SnowWhiteStage.Ice => 1f, 
			SnowWhiteStage.Electricity => 1.5f, 
			_ => -1f, 
		};
		if (newMult >= 0f)
		{
			mult = newMult;
		}
	}

	public override float UseSpeedMultiplier(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			return 1.5f;
		}
		return player.GetThoriumPlayer().itemSnowWhiteStage switch
		{
			SnowWhiteStage.Normal => 1f, 
			SnowWhiteStage.Fire => 0.5f, 
			SnowWhiteStage.Ice => 0.75f, 
			SnowWhiteStage.Electricity => 1f / 3f, 
			_ => 1f, 
		};
	}

	public override bool CanUseItem(Player player)
	{
		if (player.altFunctionUse != 2 && player.GetThoriumPlayer().itemSnowWhiteStage == SnowWhiteStage.Normal)
		{
			return player.ownedProjectileCounts[((ModItem)this).Item.shoot] < 1;
		}
		return base.CanUseItem(player);
	}

	public override void UseAnimation(Player player)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.useStyle = 4;
			((ModItem)this).Item.UseSound = SoundID.Item9;
			return;
		}
		((ModItem)this).Item.useStyle = 5;
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		Item item = ((ModItem)this).Item;
		item.UseSound = (SoundStyle)(thoriumPlayer.itemSnowWhiteStage switch
		{
			SnowWhiteStage.Normal => SoundID.Item71, 
			SnowWhiteStage.Fire => SoundID.Item74, 
			SnowWhiteStage.Ice => SoundID.Item30, 
			SnowWhiteStage.Electricity => SoundID.Item93, 
			_ => SoundID.Item34, 
		});
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (player.altFunctionUse == 2)
		{
			thoriumPlayer.itemSnowWhiteFade = 1.8f;
			MiscHelper.CycleEnum(ref thoriumPlayer.itemSnowWhiteStage);
		}
		else if (thoriumPlayer.itemSnowWhiteStage == SnowWhiteStage.Normal)
		{
			velocity = Utils.RotatedByRandom(velocity, (double)MathHelper.ToRadians(10f));
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X, velocity.Y, ModContent.ProjectileType<SnowWhitePro1>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		else if (thoriumPlayer.itemSnowWhiteStage == SnowWhiteStage.Fire)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X * 1.25f, velocity.Y * 1.25f, ModContent.ProjectileType<SnowWhitePro2>(), (int)((float)damage * 1.5f), knockback * 1.5f, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		else if (thoriumPlayer.itemSnowWhiteStage == SnowWhiteStage.Ice)
		{
			for (int i = 0; i < 4; i++)
			{
				int shot = Main.rand.Next(3);
				Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center.X + (float)(-40 * ((Entity)player).direction) + (float)Main.rand.Next(-25, 25), ((Entity)player).Center.Y - (float)Main.rand.Next(-10, 30), velocity.X, velocity.Y, ModContent.ProjectileType<SnowWhitePro3>(), (int)((float)damage * 0.75f), knockback * 0.5f, ((Entity)player).whoAmI, (float)shot, 0f, 0f);
			}
		}
		else if (thoriumPlayer.itemSnowWhiteStage == SnowWhiteStage.Electricity)
		{
			Vector2 vector = Main.MouseWorld - ((Entity)player).Center;
			float speed = 20f;
			float mag = ((Vector2)(ref vector)).Length();
			if (mag > speed)
			{
				mag = speed / mag;
				vector *= mag;
			}
			((Entity)player).velocity = vector;
			NetMessage.SendData(13, -1, -1, (NetworkText)null, ((Entity)player).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			thoriumPlayer.snowWhiteLightDash = true;
			thoriumPlayer.snowWhiteLightDashTimer = 15;
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleSnowWhite, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(ModContent.ItemType<StrangePlating>(), 12);
		donatorRecipe.AddIngredient(ModContent.ItemType<SteamBattery>(), 10);
		donatorRecipe.AddIngredient(391, 8);
		donatorRecipe.AddIngredient(ModContent.ItemType<IcyShard>(), 8);
		donatorRecipe.AddTile(ModContent.TileType<SoulForgeNew>());
		donatorRecipe.Register();
		Recipe donatorRecipe2 = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleSnowWhite, ((ModItem)this).Type);
		donatorRecipe2.AddIngredient(ModContent.ItemType<StrangePlating>(), 12);
		donatorRecipe2.AddIngredient(ModContent.ItemType<SteamBattery>(), 10);
		donatorRecipe2.AddIngredient(1198, 8);
		donatorRecipe2.AddIngredient(ModContent.ItemType<IcyShard>(), 8);
		donatorRecipe2.AddTile(ModContent.TileType<SoulForgeNew>());
		donatorRecipe2.Register();
	}
}

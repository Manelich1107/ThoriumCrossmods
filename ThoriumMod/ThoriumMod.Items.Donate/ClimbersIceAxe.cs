using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Mechs;
using ThoriumMod.ModSupport.ModSupportModules;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "IceAxe" })]
public class ClimbersIceAxe : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		BangarangSupport.RegisterBoomerang(((ModItem)this).Type, new BoomerangInfo(new int[2]
		{
			((ModItem)this).Item.shoot,
			ModContent.ProjectileType<ClimbersIceAxePro2>()
		}, -1));
	}

	public override void SetDefaults()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 70;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 18;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 6, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(6);
		((ModItem)this).Item.UseSound = SoundID.Item19;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ClimbersIceAxePro>();
		((ModItem)this).Item.shootSpeed = 15f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (thoriumPlayer.climbersIceAxeCount < 5)
		{
			thoriumPlayer.climbersIceAxeCount++;
			Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center.X, ((Entity)player).Center.Y, velocity.X, velocity.Y, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		else
		{
			thoriumPlayer.climbersIceAxeCount = 0;
			Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center.X, ((Entity)player).Center.Y, velocity.X * 1.15f, velocity.Y * 1.15f, ModContent.ProjectileType<ClimbersIceAxePro2>(), (int)((float)damage * 1.15f), knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleClimbersIceAxe, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(ModContent.ItemType<StrangePlating>(), 12);
		donatorRecipe.AddIngredient(2161, 1);
		donatorRecipe.AddTile(ModContent.TileType<SoulForgeNew>());
		donatorRecipe.Register();
	}

	public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.BasicInWorldDraw(spriteBatch, ((ModType)this).Mod.Assets.Request<Texture2D>("Glow/ClimbersIceAxe_Glow", (AssetRequestMode)2).Value, Color.White * 0.65f, rotation, scale);
	}
}

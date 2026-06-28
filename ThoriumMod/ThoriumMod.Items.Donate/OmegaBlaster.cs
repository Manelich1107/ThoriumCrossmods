using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class OmegaBlaster : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 118;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.mana = 25;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 60;
		((ModItem)this).Item.useAnimation = 60;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(5);
		((ModItem)this).Item.UseSound = SoundID.Item24;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<OmegaBlasterPro>();
		((ModItem)this).Item.shootSpeed = 10f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-8f, 0f);
	}

	public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (Main.HoverItem != ((ModItem)this).Item && player.altFunctionUse == 2 && !thoriumPlayer.itemOmegaBlasterActive)
		{
			mult = 0f;
		}
	}

	public override float UseTimeMultiplier(Player player)
	{
		return 0.166f;
	}

	public override bool AltFunctionUse(Player player)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (thoriumPlayer.itemOmegaBlasterCharge >= 600 && !thoriumPlayer.itemOmegaBlasterActive)
		{
			return true;
		}
		return false;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (player.altFunctionUse == 2)
		{
			if (thoriumPlayer.itemOmegaBlasterCharge >= 600 && !thoriumPlayer.itemOmegaBlasterActive)
			{
				SoundEngine.PlaySound(ref SoundID.Item93, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
				thoriumPlayer.itemOmegaBlasterActive = true;
				for (int i = 0; i < 25; i++)
				{
					int num6 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 15, 0f, 0f, 200, default(Color), 1.5f);
					Main.dust[num6].noGravity = true;
					Dust obj = Main.dust[num6];
					obj.velocity *= 0.75f;
					int num7 = Main.rand.Next(-50, 51);
					int num8 = Main.rand.Next(-50, 51);
					Main.dust[num6].position.X += num7;
					Main.dust[num6].position.Y += num8;
					Main.dust[num6].velocity.X = (0f - (float)num7) * 0.075f;
					Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.075f;
				}
			}
		}
		else
		{
			Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, ModContent.ProjectileType<OmegaBlasterPro>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		return false;
	}

	public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.BasicInWorldDraw(spriteBatch, ((ModType)this).Mod.Assets.Request<Texture2D>("Glow/OmegaBlaster_Glow", (AssetRequestMode)2).Value, new Color(255, 255, 255, 100) * 0.75f, rotation, scale);
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleOmegaBlaster, ((ModItem)this).Type);
		donatorRecipe.AddRecipeGroup(ThoriumRecipes.AnyAdamantiteBarGroup, 8);
		donatorRecipe.AddIngredient(117, 14);
		donatorRecipe.AddIngredient(ModContent.ItemType<StrangeAlienTech>(), 1);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}

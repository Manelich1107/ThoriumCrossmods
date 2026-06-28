using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class Saba : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 34;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 52;
		((ModItem)this).Item.useAnimation = 26;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 50, 0);
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.rare = DonatorRarity.Get(4);
		((ModItem)this).Item.UseSound = SoundID.Item15;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<SabaBlast>();
		((ModItem)this).Item.shootSpeed = 15f;
	}

	public override void HoldItem(Player player)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		if (player.itemTime == 1 && ((Entity)player).whoAmI == Main.myPlayer)
		{
			SoundEngine.PlaySound(ref SoundID.MaxMana, (Vector2?)null, (SoundUpdateCallback)null);
			for (int i = 0; i < 5; i++)
			{
				Dust obj = Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 45, 0f, 0f, 255, default(Color), (float)Main.rand.Next(20, 26) * 0.1f);
				obj.noLight = true;
				obj.noGravity = true;
				obj.velocity *= 0.5f;
			}
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X, velocity.Y, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleSaba, ((ModItem)this).Type);
		donatorRecipe.AddRecipeGroup(ThoriumRecipes.AnyGoldBarGroup, 16);
		donatorRecipe.AddIngredient(521, 3);
		donatorRecipe.AddIngredient(520, 3);
		donatorRecipe.AddTile(16);
		donatorRecipe.Register();
	}
}

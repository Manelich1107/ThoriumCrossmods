using Microsoft.Xna.Framework;
using SOTS.Void;
using SOTSBardHealer.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SOTSBardHealer.Items;

public class PromiseofDemise : VoidItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Sets.SkipsInitialUseSound[((ModItem)this).Item.type] = true;
	}

	public override void SafeSetDefaults()
	{
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 94;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.useTime = 2;
		((ModItem)this).Item.useAnimation = 2;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		Mod thorium = default(Mod);
		((ModItem)this).Item.damage = ((ModLoader.TryGetMod("ThoriumRework", ref thorium) && (bool)thorium.Call(new object[1] { "ArePrimordialsRetiered" })) ? 152 : 76);
		((ModItem)this).Item.knockBack = 10f;
		((ModItem)this).Item.value = Item.sellPrice(0, 20, 0, 0);
		((ModItem)this).Item.rare = ModLoader.GetMod("ThoriumMod").Find<ModRarity>("BloodOrangeRarity").Type;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.crit = 36;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SOTSBardHealer.Projectiles.PromiseofDemise>();
		((ModItem)this).Item.shootSpeed = 1f;
		((ModItem)this).Item.UseSound = SoundID.Item8;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((Entity)player).whoAmI || player.ownedProjectileCounts[type] > 0)
		{
			return false;
		}
		int z = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		return false;
	}

	public override void AddRecipes()
	{
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("DeathEssence").Type, 3).AddTile(412)
				.Register();
		}
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	public override int GetVoid(Player player)
	{
		return 2;
	}

	public override bool BeforeDrainVoid(Player player)
	{
		return true;
	}
}

using Microsoft.Xna.Framework;
using SOTSBardHealer.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items;

namespace SOTSBardHealer.Items;

public class DeathThroesThrows : ThoriumItem, VoidHybrid
{
	public int VoidCost => 3;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		base.isThrower = true;
		base.isThrowerNon = true;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 52;
		((ModItem)this).Item.useStyle = 13;
		((ModItem)this).Item.useTime = 3;
		((ModItem)this).Item.useAnimation = 6;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		Mod thorium = default(Mod);
		((ModItem)this).Item.damage = ((ModLoader.TryGetMod("ThoriumRework", ref thorium) && (bool)thorium.Call(new object[1] { "ArePrimordialsRetiered" })) ? 428 : 214);
		((ModItem)this).Item.knockBack = 7.7f;
		((ModItem)this).Item.value = Item.sellPrice(0, 20, 0, 0);
		((ModItem)this).Item.rare = ModLoader.GetMod("ThoriumMod").Find<ModRarity>("BloodOrangeRarity").Type;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.crit = 16;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<DeathThroesThrow>();
		((ModItem)this).Item.shootSpeed = 16f;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		if (ModContent.GetInstance<BalanceConfig>().thrower != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().thrower * (float)((ModItem)this).Item.damage, 1f);
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((Entity)player).whoAmI)
		{
			return false;
		}
		int z = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, (float)((player.itemAnimation <= player.itemTime) ? 1 : 0), (float)(player.itemTimeMax * 2), 0f);
		NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		float random = Main.rand.Next(10, 60);
		if (player.itemAnimation <= player.itemTime)
		{
			random = 0f - random;
		}
		random = MathHelper.ToRadians(random);
		z = Projectile.NewProjectile((IEntitySource)(object)source, position - Utils.RotatedBy(velocity, (double)random, default(Vector2)) * 6f, Utils.RotatedBy(velocity, (double)(random * -0.6f), default(Vector2)) / 6f, ModContent.ProjectileType<global::SOTSBardHealer.Projectiles.DeathThroesThrows>(), damage, knockback, ((Entity)player).whoAmI, random * 0.01f, 0f, 0f);
		NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		return false;
	}

	public override void AddRecipes()
	{
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("OceanEssence").Type, 3).AddTile(412)
				.Register();
		}
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}
}

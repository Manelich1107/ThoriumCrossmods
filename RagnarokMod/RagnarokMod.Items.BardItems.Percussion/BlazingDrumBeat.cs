using CalamityMod.Items;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using RagnarokMod.Common.Configs;
using RagnarokMod.Projectiles;
using RagnarokMod.Projectiles.BardPro.Percussion;
using RagnarokMod.Sounds;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Utilities;

namespace RagnarokMod.Items.BardItems.Percussion;

public class BlazingDrumBeat : BigInstrumentItemBase
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)4;

	public override float DamageDecreaseOnFail => ClassBalancerConfig.Instance.MistimedDamagePen;

	public override void SafeSetStaticDefaults()
	{
		((BardItem)this).Empowerments.AddInfo<MovementSpeed>((byte)4, 0);
	}

	public override void SafeSetBardDefaults()
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 300;
		((BardItem)this).InspirationCost = 0;
		((Entity)((ModItem)this).Item).width = 25;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = false;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityTurquoiseBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<Turquoise>();
		((ModItem)this).Item.UseSound = RagnarokModSounds.bonk;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<BlazingDrumBeatFireSlash>();
		((ModItem)this).Item.shootSpeed = 10f;
	}

	public override void SafeBardShoot(int success, int level, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumplayer = PlayerHelper.GetThoriumPlayer(player);
		float bardHit = 1f + (float)success * 0.02f;
		if (success != 0)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, position, velocity * bardHit, type, (int)((float)damage * 1.3f), knockback, ((Entity)player).whoAmI, (float)(level - 1), 0f, 0f);
			thoriumplayer.bardResource += 4;
		}
		else
		{
			Projectile.NewProjectile((IEntitySource)(object)source, position, velocity * bardHit, ModContent.ProjectileType<NoProj>(), damage, knockback, ((Entity)player).whoAmI, (float)(level - 1), 0f, 0f);
			thoriumplayer.bardResource -= 4;
		}
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient<DrumStick>(1).AddIngredient<UelibloomBar>(8)
			.AddTile(412)
			.Register();
	}
}

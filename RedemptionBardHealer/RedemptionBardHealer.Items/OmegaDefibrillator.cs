using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Globals.Players;
using RedemptionBardHealer.Projectiles;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;

namespace RedemptionBardHealer.Items;

public class OmegaDefibrillator : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
		ElementID.ItemThunder[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.damage = 175;
		((ModItem)this).Item.mana = 5;
		base.radiantLifeCost = 2;
		base.isHealer = true;
		base.healAmount = 10;
		base.healType = (HealType)1;
		base.healDisplay = true;
		((Entity)((ModItem)this).Item).width = 60;
		((Entity)((ModItem)this).Item).height = 60;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 11, 0, 0);
		((ModItem)this).Item.rare = 10;
		((ModItem)this).Item.UseSound = SoundID.Item93;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<OmegaDefibrillation>();
		((ModItem)this).Item.shootSpeed = 8f;
		if (!Main.dedServ)
		{
			((ModItem)this).Item.GetGlobalItem<ItemUseGlow>().glowTexture = (Texture2D)ModContent.Request<Texture2D>(((ModItem)this).Texture + "_Glow", (AssetRequestMode)2);
		}
		if (ModContent.GetInstance<BalanceConfig>().radiant != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().radiant * (float)((ModItem)this).Item.damage, 1f);
		}
		if (ModContent.GetInstance<BalanceConfig>().healing != 1f)
		{
			base.healAmount = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().healing * (float)base.healAmount, 1f);
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			Vector2 val = Vector2.Normalize(velocity);
			Vector2 size = ((Entity)((ModItem)this).Item).Size;
			int p = Projectile.NewProjectile((IEntitySource)(object)source, position + val * ((Vector2)(ref size)).Length(), velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		EnergyPlayer modPlayer = player.GetModPlayer<EnergyPlayer>();
		modPlayer.statEnergy -= 2;
		return false;
	}

	public override void AddRecipes()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(mor.Find<ModItem>("RoboBrain").Type, 1).AddIngredient(mor.Find<ModItem>("OmegaPowerCell").Type, 2)
				.AddIngredient(mor.Find<ModItem>("CorruptedXenomite").Type, 8)
				.AddIngredient(mor.Find<ModItem>("CarbonMyofibre").Type, 6)
				.AddIngredient(mor.Find<ModItem>("Plating").Type, 4)
				.AddTile(134)
				.Register();
		}
	}

	public override bool CanUseItem(Player player)
	{
		return player.GetModPlayer<EnergyPlayer>().statEnergy >= 2;
	}
}

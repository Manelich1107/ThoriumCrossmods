using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Globals.Players;
using RedemptionBardHealer.Projectiles;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Sounds;

namespace RedemptionBardHealer.Items;

public class Oboeterator : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<ResourceMaximum>((byte)3, 0);
		base.Empowerments.AddInfo<ResourceRegen>((byte)3, 0);
		base.Empowerments.AddInfo<ResourceConsumptionChance>((byte)2, 0);
		base.Empowerments.AddInfo<ResourceGrabRange>((byte)2, 0);
		base.Empowerments.AddInfo<EmpowermentProlongation>((byte)1, 0);
		ElementID.ItemFire[((ModItem)this).Item.type] = true;
		ElementID.ItemThunder[((ModItem)this).Item.type] = true;
	}

	public override void SetBardDefaults()
	{
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 68;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.useStyle = 5;
		if (!ModLoader.HasMod("Look"))
		{
			((ModItem)this).Item.holdStyle = 3;
		}
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.damage = 176;
		((ModItem)this).Item.crit = 16;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 11, 0, 0);
		((ModItem)this).Item.rare = 10;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 10f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::RedemptionBardHealer.Projectiles.Oboeterator>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = ThoriumSounds.Clarinet_Sound;
		((BardItem)this).InspirationCost = 2;
		if (!Main.dedServ)
		{
			((ModItem)this).Item.GetGlobalItem<ItemUseGlow>().glowTexture = (Texture2D)ModContent.Request<Texture2D>(((ModItem)this).Texture + "_Glow", (AssetRequestMode)2);
		}
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			if (player.GetModPlayer<EnergyPlayer>().statEnergy > player.GetModPlayer<EnergyPlayer>().energyMax / 2)
			{
				type = ModContent.ProjectileType<OboeteratorLightning>();
				int p = Projectile.NewProjectile((IEntitySource)(object)source, position + Vector2.Normalize(velocity) * (float)((Entity)((ModItem)this).Item).width, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
			else
			{
				int p2 = Projectile.NewProjectile((IEntitySource)(object)source, position + Vector2.Normalize(velocity) * (float)((Entity)((ModItem)this).Item).width, velocity, type, damage / 2, knockback, ((Entity)player).whoAmI, -1f, 0f, 1f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p2, 0f, 0f, 0f, 0, 0, 0);
				p2 = Projectile.NewProjectile((IEntitySource)(object)source, position + Vector2.Normalize(velocity) * (float)((Entity)((ModItem)this).Item).width, velocity, type, damage / 2, knockback, ((Entity)player).whoAmI, 1f, 0f, 1f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p2, 0f, 0f, 0f, 0, 0, 0);
				p2 = Projectile.NewProjectile((IEntitySource)(object)source, position + Vector2.Normalize(velocity) * (float)((Entity)((ModItem)this).Item).width, velocity, type, damage / 2, knockback, ((Entity)player).whoAmI, -1f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p2, 0f, 0f, 0f, 0, 0, 0);
				p2 = Projectile.NewProjectile((IEntitySource)(object)source, position + Vector2.Normalize(velocity) * (float)((Entity)((ModItem)this).Item).width, velocity, type, damage / 2, knockback, ((Entity)player).whoAmI, 1f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p2, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		EnergyPlayer modPlayer = player.GetModPlayer<EnergyPlayer>();
		modPlayer.statEnergy -= ((BardItem)this).InspirationCost;
		return false;
	}

	public override void AddRecipes()
	{
		Mod thorium = default(Mod);
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium) && ModLoader.TryGetMod("Redemption", ref mor))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("Roboboe").Type, 1).AddIngredient(mor.Find<ModItem>("RoboBrain").Type, 1)
				.AddIngredient(mor.Find<ModItem>("OmegaPowerCell").Type, 2)
				.AddIngredient(mor.Find<ModItem>("CorruptedXenomite").Type, 8)
				.AddIngredient(mor.Find<ModItem>("CarbonMyofibre").Type, 6)
				.AddIngredient(mor.Find<ModItem>("Plating").Type, 4)
				.AddTile(134)
				.Register();
		}
	}

	public override bool CanPlayInstrument(Player player)
	{
		return player.GetModPlayer<EnergyPlayer>().statEnergy >= ((BardItem)this).InspirationCost;
	}

	public override void UseItemFrame(Player player)
	{
		((ModItem)this).HoldItemFrame(player);
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation -= Utils.RotatedBy(new Vector2((float)(ModLoader.HasMod("Look") ? 4 : 6)) * player.Directions, (double)player.itemRotation, default(Vector2));
	}
}

using CalamityMod.Items;
using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles.BardPro.Wind;
using RagnarokMod.Sounds;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;

namespace RagnarokMod.Items.BardItems.Wind;

public class CrimslimeOboe : BardItem, ILocalizedModType, IModType
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { 2 });

	public override void SetStaticDefaults()
	{
		base.Empowerments.AddInfo<ResourceMaximum>((byte)2, 0);
		base.Empowerments.AddInfo<ResourceConsumptionChance>((byte)1, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 50;
		((BardItem)this).InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 72;
		((Entity)((ModItem)this).Item).height = 16;
		((ModItem)this).Item.scale = 1f;
		((ModItem)this).Item.useTime = 23;
		((ModItem)this).Item.useAnimation = 23;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityLightRedBuyPrice;
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.UseSound = RagnarokModSounds.crimslimeoboe;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<CrimslimeOboePro>();
		((ModItem)this).Item.shootSpeed = 17f;
		((ModItem)this).Item.holdStyle = 3;
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		Vector2 forward = Vector2.Normalize(velocity);
		Vector2 perpendicular = Utils.RotatedBy(forward, 1.5707963705062866, default(Vector2));
		position += forward * 75f;
		position += perpendicular * -7f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(7f, -4f);
	}
}

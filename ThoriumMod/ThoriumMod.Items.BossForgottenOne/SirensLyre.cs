using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossForgottenOne;

[LegacyName(new string[] { "SirensAllure" })]
public class SirensLyre : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.String;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<InvincibilityFrames>(3);
		Empowerments.AddInfo<DamageReduction>(3);
	}

	public override void SetBardDefaults()
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 94;
		((ModItem)this).Item.crit = 6;
		base.InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 15;
		((ModItem)this).Item.useAnimation = 15;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.UseSound = ThoriumSounds.String_Sound;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<SirenWail>();
		((ModItem)this).Item.shootSpeed = 12f;
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Vector2 muzzleOffset = Vector2.Normalize(velocity) * 25f;
		if (MiscHelper.CanHitLine(position, position + muzzleOffset * 1.5f))
		{
			position += muzzleOffset;
		}
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-6f, 0f);
	}
}

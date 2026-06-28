using CalamityMod.Items;
using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles.BardPro.Wind;
using RagnarokMod.Riffs;
using RagnarokMod.Riffs.RiffTypes;
using RagnarokMod.Sounds;
using RagnarokMod.Utils;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;

namespace RagnarokMod.Items.BardItems.Wind;

public class InfectedOcarina : RiffInstrumentBase
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public override SoundStyle RiffSound => RagnarokModSounds.HiveMindRiff;

	public override SoundStyle NormalSound => SoundID.Item42;

	public override byte RiffType => RiffLoader.RiffType<HiveMindRiff>();

	public override void SetStaticDefaults()
	{
		((BardItem)this).Empowerments.AddInfo<ResourceRegen>((byte)2, 0);
		((BardItem)this).Empowerments.AddInfo<ResourceMaximum>((byte)1, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 40;
		((BardItem)this).InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 36;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.scale = 0.9f;
		((ModItem)this).Item.useTime = 16;
		((ModItem)this).Item.useAnimation = 16;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.holdStyle = 3;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.UseSound = SoundID.Item42;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<InfectedOcarinaPro>();
		((ModItem)this).Item.shootSpeed = 12f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityOrangeBuyPrice;
		((ModItem)this).Item.rare = 3;
	}

	public override bool SafeRiffBardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 6))
		{
			Vector2 velocityOffset = Utils.RotatedByRandom(velocity, (double)MathHelper.ToRadians(5f));
			Projectile.NewProjectile((IEntitySource)(object)source, position, velocityOffset, ModContent.ProjectileType<VileSpitFriendly>(), damage / 2, knockback, ((Entity)player).whoAmI, 1f, 0f, 0f);
		}
		return true;
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Vector2 vector = Vector2.Normalize(velocity) * 25f;
		if (MiscHelper.CanHitLine(position, position + vector))
		{
			position += vector;
		}
		if (player.GetRagnarokModPlayer().activeRiffType == RiffLoader.RiffType<HiveMindRiff>())
		{
			((ModItem)this).Item.useTime = 12;
			((ModItem)this).Item.useAnimation = 12;
		}
		else
		{
			((ModItem)this).Item.useTime = 16;
			((ModItem)this).Item.useAnimation = 16;
		}
	}
}

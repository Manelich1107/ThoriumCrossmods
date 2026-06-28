using CalamityMod.Items;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles.BardPro.Riff;
using RagnarokMod.Projectiles.BardPro.String;
using RagnarokMod.Riffs;
using RagnarokMod.Riffs.RiffTypes;
using RagnarokMod.Sounds;
using RagnarokMod.Utils;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;

namespace RagnarokMod.Items.BardItems.String;

public class DragonForce : RiffInstrumentBase
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override SoundStyle NormalSound => RagnarokModSounds.dragonforce;

	public override SoundStyle RiffSound => RagnarokModSounds.rotjdriff;

	public override byte RiffType => RiffLoader.RiffType<DragonRiff>();

	public override void SetStaticDefaults()
	{
		((BardItem)this).Empowerments.AddInfo<Damage>((byte)6, 0);
		((BardItem)this).Empowerments.AddInfo<AttackSpeed>((byte)5, 0);
	}

	public override void SetBardDefaults()
	{
		((ModItem)this).Item.damage = 333;
		((BardItem)this).InspirationCost = 0;
		((Entity)((ModItem)this).Item).width = 86;
		((Entity)((ModItem)this).Item).height = 92;
		((ModItem)this).Item.scale = 1f;
		((ModItem)this).Item.useTime = 6;
		((ModItem)this).Item.useAnimation = 6;
		((ModItem)this).Item.useStyle = 12;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = false;
		((ModItem)this).Item.reuseDelay = 40;
		((ModItem)this).Item.knockBack = 20f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityVioletBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<BurnishedAuric>();
		((ModItem)this).Item.shoot = ModContent.ProjectileType<DragonForcePro1>();
		((ModItem)this).Item.shootSpeed = 1f;
		((ModItem)this).Item.holdStyle = 5;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-18f, 20f);
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += new Vector2(-18f, 20f) * player.Directions;
	}

	public override void UseStyle(Player player, Rectangle heldItemFrame)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Vector2 offset = new Vector2(-18f, 20f) * player.Directions;
		player.itemLocation += offset;
	}

	public override bool SafeCanPlayInstrument(Player player)
	{
		return player.ownedProjectileCounts[ModContent.ProjectileType<DragonForcePro1>()] <= 0;
	}

	public override bool SafeRiffBardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (player.GetRagnarokModPlayer().activeRiffType == RiffLoader.RiffType<DragonRiff>())
		{
			type = ModContent.ProjectileType<DragonForceRiffBeam>();
		}
		Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return true;
	}
}

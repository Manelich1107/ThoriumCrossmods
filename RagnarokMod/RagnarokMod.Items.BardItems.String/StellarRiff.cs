using CalamityMod.Items;
using Microsoft.Xna.Framework;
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

public class StellarRiff : BigRiffInstrumentBase
{
	public Player myPlayer = Main.LocalPlayer;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override SoundStyle RiffSound => RagnarokModSounds.aureusriff;

	public override SoundStyle NormalSound => RagnarokModSounds.stellarriff;

	public override byte RiffType => RiffLoader.RiffType<AureusRiff>();

	public RagnarokModPlayer myRagnaPlayer => (Main.LocalPlayer != null) ? Main.LocalPlayer.GetRagnarokModPlayer() : null;

	public bool riffin => myRagnaPlayer != null && ((myRagnaPlayer.activeRiffType == RiffType) ? true : false);

	public override int SuccessDecreaseOnFail => riffin ? 0 : 0;

	public override float DamageIncreasePerSuccess => riffin ? 0.025f : 0f;

	public override void SafeSetStaticDefaults()
	{
		((BardItem)this).Empowerments.AddInfo<Defense>((byte)1, 0);
		((BardItem)this).Empowerments.AddInfo<JumpHeight>((byte)3, 0);
	}

	public override void SafeSetBardDefaults()
	{
		((ModItem)this).Item.damage = 65;
		((BardItem)this).InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 58;
		((Entity)((ModItem)this).Item).height = 66;
		((ModItem)this).Item.useTime = 24;
		((ModItem)this).Item.useAnimation = 24;
		((ModItem)this).Item.useStyle = 12;
		((ModItem)this).Item.holdStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityLimeBuyPrice;
		((ModItem)this).Item.rare = 11;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<StellarRiffPro>();
		((ModItem)this).Item.shootSpeed = 17f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-10f, 12f);
	}

	public override void SafeRiffBardShoot(int success, int level, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		int starchildprojectiles = 1;
		if (success >= 25)
		{
			starchildprojectiles = 3;
		}
		else if (success >= 15)
		{
			starchildprojectiles = 2;
		}
		int proj = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		if (Main.projectile[proj].ModProjectile is StellarRiffPro modProj)
		{
			modProj.StarchildCount = starchildprojectiles;
		}
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += new Vector2(-10f, 12f) * player.Directions;
	}

	public override void UseStyle(Player player, Rectangle heldItemFrame)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += new Vector2(-10f, 12f) * player.Directions;
	}
}

using CalamityMod.Items;
using Microsoft.Xna.Framework;
using RagnarokMod.Common.Configs;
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

public class Shredder : BigRiffInstrumentBase
{
	public Player myPlayer = Main.LocalPlayer;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override SoundStyle RiffSound => RagnarokModSounds.shredderriff;

	public override SoundStyle NormalSound => RagnarokModSounds.shredder;

	public override byte RiffType => RiffLoader.RiffType<ShredderRiff>();

	public RagnarokModPlayer myRagnaPlayer => (Main.LocalPlayer != null) ? Main.LocalPlayer.GetRagnarokModPlayer() : null;

	public bool riffin => myRagnaPlayer != null && ((myRagnaPlayer.activeRiffType == RiffType) ? true : false);

	public override float FailDamagePen => riffin ? 0f : ((ClassBalancerConfig.Instance.MistimedDamagePen > 0.4f) ? 0.4f : ClassBalancerConfig.Instance.MistimedDamagePen);

	public override int SuccessDecreaseOnFail => (!riffin) ? 3 : 0;

	public override float DamageIncreasePerSuccess => 0.025f;

	public override void SafeSetStaticDefaults()
	{
		((BardItem)this).Empowerments.AddInfo<Defense>((byte)2, 0);
		((BardItem)this).Empowerments.AddInfo<FlatDamage>((byte)2, 0);
	}

	public override void SafeSetBardDefaults()
	{
		((ModItem)this).Item.damage = 58;
		((BardItem)this).InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 88;
		((Entity)((ModItem)this).Item).height = 88;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.useStyle = 12;
		((ModItem)this).Item.holdStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityGreenBuyPrice;
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ShredderPro>();
		((ModItem)this).Item.shootSpeed = 16f;
	}

	public override void SafeRiffBardShoot(int success, int level, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		Projectile newProj = Projectile.NewProjectileDirect((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		newProj.ai[0] = Main.MouseWorld.X;
		newProj.ai[1] = Main.MouseWorld.Y;
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		if (riffin)
		{
			((ModItem)this).Item.useTime = 15;
			((ModItem)this).Item.useAnimation = 15;
		}
		else
		{
			((ModItem)this).Item.useTime = 22;
			((ModItem)this).Item.useAnimation = 22;
		}
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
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
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += new Vector2(-18f, 20f) * player.Directions;
	}
}

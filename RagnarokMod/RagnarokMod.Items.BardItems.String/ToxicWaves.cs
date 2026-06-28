using CalamityMod.Items;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Projectiles.BardPro.String;
using RagnarokMod.Riffs;
using RagnarokMod.Riffs.RiffTypes;
using RagnarokMod.Sounds;
using RagnarokMod.Utils;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;

namespace RagnarokMod.Items.BardItems.String;

public class ToxicWaves : BigRiffInstrumentBase
{
	public Player myPlayer = Main.LocalPlayer;

	public string TextureBase => "RagnarokMod/Items/BardItems/String/ToxicWaves";

	public string TextureAlt => "RagnarokMod/Items/BardItems/String/ToxicWavesAlt";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override SoundStyle RiffSound => RagnarokModSounds.ToxicWisdomRiff;

	public override SoundStyle NormalSound => RagnarokModSounds.toxicwaves;

	public override byte RiffType => RiffLoader.RiffType<ToxicWavesRiff>();

	public RagnarokModPlayer myRagnaPlayer => (Main.LocalPlayer != null) ? Main.LocalPlayer.GetRagnarokModPlayer() : null;

	public bool riffin => myRagnaPlayer != null && ((myRagnaPlayer.activeRiffType == RiffType) ? true : false);

	public override int SuccessDecreaseOnFail => riffin ? 0 : 0;

	public override float DamageIncreasePerSuccess => riffin ? 0.025f : 0f;

	public override void SafeSetStaticDefaults()
	{
		((BardItem)this).Empowerments.AddInfo<Defense>((byte)2, 0);
		((BardItem)this).Empowerments.AddInfo<LifeRegeneration>((byte)2, 0);
		((BardItem)this).Empowerments.AddInfo<AquaticAbility>((byte)2, 0);
	}

	public override void SafeSetBardDefaults()
	{
		((ModItem)this).Item.damage = 150;
		((BardItem)this).InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 92;
		((Entity)((ModItem)this).Item).height = 90;
		((ModItem)this).Item.useTime = 26;
		((ModItem)this).Item.useAnimation = 26;
		((ModItem)this).Item.useStyle = 12;
		((ModItem)this).Item.holdStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityPureGreenBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<PureGreen>();
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ToxicWavesPro>();
		((ModItem)this).Item.shootSpeed = 32f;
	}

	public override void ModifyRiffInstDamage(ThoriumPlayer bard, ref StatModifier damage)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Player player = ((ModPlayer)bard).Player;
		if (player.GetRagnarokModPlayer().activeRiffType == RiffType)
		{
			damage -= 0.1f;
		}
	}

	public override void SafeRiffBardShoot(int success, int level, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (player.GetRagnarokModPlayer().activeRiffType == RiffType)
		{
			float spread = MathHelper.ToRadians(8f);
			for (int i = -2; i <= 2; i++)
			{
				Vector2 dir = Utils.RotatedBy(velocity, (double)(spread * (float)i), default(Vector2));
				Projectile.NewProjectile((IEntitySource)(object)source, position, dir, type, (int)((float)damage * 0.8f), knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
		}
		else
		{
			float spread2 = MathHelper.ToRadians(15f);
			for (int j = -1; j <= 1; j++)
			{
				Vector2 dir2 = Utils.RotatedBy(velocity, (double)(spread2 * (float)j), default(Vector2));
				Projectile.NewProjectile((IEntitySource)(object)source, position, dir2, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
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

	public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		Texture2D tex = ModContent.Request<Texture2D>(riffin ? TextureAlt : TextureBase, (AssetRequestMode)2).Value;
		Rectangle texFrame = tex.Bounds;
		Vector2 texOrigin = Utils.Size(texFrame) / 2f;
		spriteBatch.Draw(tex, position, (Rectangle?)texFrame, drawColor, 0f, texOrigin, scale, (SpriteEffects)0, 0f);
		return false;
	}

	public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		Texture2D tex = ModContent.Request<Texture2D>(riffin ? TextureAlt : TextureBase, (AssetRequestMode)2).Value;
		spriteBatch.Draw(tex, ((Entity)((ModItem)this).Item).Center - Main.screenPosition, (Rectangle?)null, lightColor, rotation, Utils.Size(tex) / 2f, scale, (SpriteEffects)0, 0f);
		return false;
	}
}

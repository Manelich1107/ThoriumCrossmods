using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SOTS;
using SOTSBardHealer.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Sounds;

namespace SOTSBardHealer.Items;

public class UltrasonicBassBooster : BardItem
{
	public Texture2D glowTexture => ((ModType)this).Mod.Assets.Request<Texture2D>("Items/UltrasonicBassBooster_Glow", (AssetRequestMode)2).Value;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)5;

	public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)TextureAssets.Item[((ModItem)this).Item.type].Value.Width * 0.5f, (float)((Entity)((ModItem)this).Item).height * 0.5f);
		Main.spriteBatch.Draw(glowTexture, new Vector2(((Entity)((ModItem)this).Item).Center.X - (float)(int)Main.screenPosition.X, ((Entity)((ModItem)this).Item).Center.Y - (float)(int)Main.screenPosition.Y), (Rectangle?)null, Color.White, rotation, drawOrigin, scale, (SpriteEffects)0, 0f);
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<ResourceMaximum>((byte)3, 0);
		base.Empowerments.AddInfo<ResourceConsumptionChance>((byte)2, 0);
		base.Empowerments.AddInfo<CriticalStrikeChance>((byte)2, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 78;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.useTime = 8;
		((ModItem)this).Item.useAnimation = 24;
		((ModItem)this).Item.damage = 66;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 0.5f;
		((ModItem)this).Item.value = Item.buyPrice(0, 20, 0, 0);
		((ModItem)this).Item.rare = 9;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 16f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SOTSBardHealer.Projectiles.UltrasonicBassBooster>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((BardItem)this).InspirationCost = 1;
		((ModItem)this).Item.UseSound = ThoriumSounds.DubstepWub;
		if (!Main.dedServ)
		{
			((ModItem)this).Item.GetGlobalItem<ItemUseGlow>().glowTexture = glowTexture;
		}
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			int p = Projectile.NewProjectile((IEntitySource)(object)source, position + Vector2.Normalize(velocity) * 68f + Utils.NextVector2Circular(Main.rand, 6f, 6f), velocity, type, damage, knockback, ((Entity)player).whoAmI, ((Vector2)(ref velocity)).Length(), (float)(player.itemAnimation / player.itemTime), 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Mod sots = default(Mod);
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("SOTS", ref sots) && ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("MidnightBassBooster").Type, 1).AddIngredient(thorium.Find<ModItem>("SonarCannon").Type, 1)
				.AddIngredient(sots.Find<ModItem>("PhaseBar").Type, 32)
				.AddIngredient(sots.Find<ModItem>("DissolvingBrilliance").Type, 1)
				.AddTile(134)
				.Register();
		}
	}

	public override void HoldStyle(Player player, Rectangle itemFrame)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation -= Utils.ToRotationVector2(player.itemRotation) * 18f * (float)((Entity)player).direction;
	}

	public override void UseStyle(Player player, Rectangle itemFrame)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).HoldStyle(player, itemFrame);
	}
}

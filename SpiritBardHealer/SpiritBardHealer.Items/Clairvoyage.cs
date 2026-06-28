using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SpiritBardHealer.Projectiles;
using SpiritMod;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Sounds;

namespace SpiritBardHealer.Items;

public class Clairvoyage : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetStaticDefaults()
	{
		SpiritGlowmask.AddGlowMask(((ModItem)this).Item.type, ((ModItem)this).Texture + "_Glow");
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<Defense>((byte)1, 0);
		base.Empowerments.AddInfo<DamageReduction>((byte)1, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 62;
		((Entity)((ModItem)this).Item).height = 68;
		((ModItem)this).Item.holdStyle = 5;
		((ModItem)this).Item.useStyle = 12;
		((ModItem)this).Item.useTime = 16;
		((ModItem)this).Item.useAnimation = 16;
		((ModItem)this).Item.damage = 44;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 1.5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 14f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SpiritBardHealer.Projectiles.Clairvoyage>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = ThoriumSounds.SunflareString_Sound;
		((BardItem)this).InspirationCost = 1;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
	}

	public override void AddRecipes()
	{
		Mod thorium = default(Mod);
		Mod spirit = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium) && ModLoader.TryGetMod("SpiritMod", ref spirit))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("SkywareLute").Type, 1).AddIngredient(spirit.Find<ModItem>("CosmiliteShard").Type, 12)
				.AddTile(16)
				.Register();
		}
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += new Vector2(-12f, 10f) * player.Directions;
	}

	public override void UseItemFrame(Player player)
	{
		((ModItem)this).HoldItemFrame(player);
	}

	public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
	{
		GlowmaskUtils.DrawItemGlowMaskWorld(spriteBatch, ((ModItem)this).Item, ModContent.Request<Texture2D>(((ModItem)this).Texture + "_Glow", (AssetRequestMode)2).Value, rotation, scale);
	}
}

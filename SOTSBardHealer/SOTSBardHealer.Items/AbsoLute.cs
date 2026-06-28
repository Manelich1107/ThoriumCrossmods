using System;
using Microsoft.Xna.Framework;
using SOTSBardHealer.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Sounds;

namespace SOTSBardHealer.Items;

public class AbsoLute : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<Defense>((byte)3, 0);
		base.Empowerments.AddInfo<DamageReduction>((byte)2, 0);
		base.Empowerments.AddInfo<LifeRegeneration>((byte)2, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 60;
		((Entity)((ModItem)this).Item).height = 60;
		((ModItem)this).Item.holdStyle = 5;
		((ModItem)this).Item.useStyle = 12;
		((ModItem)this).Item.useTime = 4;
		((ModItem)this).Item.useAnimation = 12;
		((ModItem)this).Item.reuseDelay = 20;
		((ModItem)this).Item.damage = 92;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 1.5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 7, 25, 0);
		((ModItem)this).Item.rare = 7;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 14f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SOTSBardHealer.Projectiles.AbsoLute>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = ThoriumSounds.SunflareString_Sound;
		((BardItem)this).InspirationCost = 1;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == Main.myPlayer)
		{
			int p = player.itemAnimation / player.itemTime - 1;
			velocity = Utils.RotatedBy(velocity, (double)((float)p * ((float)Math.PI * 2f) / (float)((BardItem)this).GetInspirationCost(player) * (float)((Entity)player).direction), default(Vector2)) * -0.5f;
			p = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, ((Vector2)(ref velocity)).Length(), 0f, -1f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Mod sots = default(Mod);
		if (ModLoader.TryGetMod("SOTS", ref sots))
		{
			Mod sbh = default(Mod);
			Mod thorium = default(Mod);
			if (ModLoader.TryGetMod("SpiritBardHealer", ref sbh))
			{
				((ModItem)this).CreateRecipe(1).AddIngredient(sots.Find<ModItem>("AbsoluteBar").Type, 11).AddIngredient(sbh.Find<ModItem>("Clairvoyage").Type, 1)
					.AddTile(134)
					.Register();
			}
			else if (ModLoader.TryGetMod("ThoriumMod", ref thorium))
			{
				((ModItem)this).CreateRecipe(1).AddIngredient(sots.Find<ModItem>("AbsoluteBar").Type, 11).AddIngredient(thorium.Find<ModItem>("SkywareLute").Type, 1)
					.AddTile(134)
					.Register();
			}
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
}

using System;
using CalamityBardHealer.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Utilities;

namespace CalamityBardHealer.Items;

public class Vivapollum : BardItem
{
	private int bubbleTorrent = -1;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)2;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("CalamityEntropy");
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<Damage>((byte)4, 0);
		base.Empowerments.AddInfo<FlatDamage>((byte)4, 0);
		base.Empowerments.AddInfo<CriticalStrikeChance>((byte)4, 0);
		base.Empowerments.AddInfo<Defense>((byte)4, 0);
		base.Empowerments.AddInfo<AquaticAbility>((byte)4, 0);
		base.Empowerments.AddInfo<FlightTime>((byte)4, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 78;
		((Entity)((ModItem)this).Item).height = 42;
		((ModItem)this).Item.useStyle = 5;
		if (!ModLoader.HasMod("Look"))
		{
			((ModItem)this).Item.holdStyle = 3;
		}
		((ModItem)this).Item.useTime = 5;
		((ModItem)this).Item.useAnimation = 25;
		((ModItem)this).Item.reuseDelay = 30;
		((ModItem)this).Item.damage = 3355;
		((ModItem)this).Item.crit = 16;
		((ModItem)this).Item.value = 12000;
		Mod entropy = default(Mod);
		if (ModLoader.TryGetMod("CalamityEntropy", ref entropy))
		{
			((ModItem)this).Item.rare = entropy.Find<ModRarity>("AbyssalBlue").Type;
		}
		else
		{
			((ModItem)this).Item.rare = 11;
		}
		((ModItem)this).Item.knockBack = 6.5f;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 8f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.Vivapollum>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		Item item = ((ModItem)this).Item;
		SoundStyle value = default(SoundStyle);
		((SoundStyle)(ref value))._002Ector("CalamityBardHealer/Sounds/DoomsdayCatharsis", (SoundType)0);
		((SoundStyle)(ref value)).SoundLimitBehavior = (SoundLimitBehavior)1;
		((SoundStyle)(ref value)).MaxInstances = 5;
		item.UseSound = value;
		((BardItem)this).InspirationCost = 1;
	}

	public override void UpdateInventory(Player player)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (bubbleTorrent > 0)
		{
			if (Main.myPlayer == ((Entity)player).whoAmI)
			{
				NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(player.GetSource_ItemUse(((ModItem)this).Item, (string)null), ((Entity)player).Center + new Vector2((float)Main.rand.Next(-1000, 1000), (float)Main.rand.Next(560, 640)), -Vector2.UnitY, ((ModItem)this).Item.shoot, ((ModItem)this).Item.damage, ((ModItem)this).Item.knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
			}
			bubbleTorrent--;
		}
		if (bubbleTorrent == 0 && PlayerHelper.GetThoriumPlayer(player).bardResource >= PlayerHelper.GetThoriumPlayer(player).bardResourceMax2)
		{
			bubbleTorrent = -1;
		}
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		Mod entropy = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModLoader.TryGetMod("CalamityEntropy", ref entropy))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<OldDukesWisdom>(), 1).AddIngredient(entropy.Find<ModItem>("WyrmTooth").Type, 10)
				.AddIngredient(calamity.Find<ModItem>("ShadowspecBar").Type, 5)
				.AddTile((int)((ModBlockType)entropy.Find<ModTile>("AbyssalAltarTile")).Type)
				.Register();
		}
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		Vector2 muzzleOffset = Vector2.Normalize(velocity);
		muzzleOffset = muzzleOffset * 48f + Utils.RotatedBy(muzzleOffset, (double)((float)Math.PI / 2f * (float)((Entity)player).direction), default(Vector2)) * 12f;
		if (Collision.CanHitLine(position, 0, 0, position + muzzleOffset, 0, 0))
		{
			position += muzzleOffset;
		}
		if (PlayerHelper.GetThoriumPlayer(player).bardResource < ((BardItem)this).GetInspirationCost(player) && bubbleTorrent == -1)
		{
			bubbleTorrent = ((ModItem)this).Item.reuseDelay;
		}
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			for (int i = 0; i < 2; i++)
			{
				NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile((IEntitySource)(object)source, position, Utils.RotatedByRandom(velocity, (double)MathHelper.ToRadians(12f)) * (1f - Utils.NextFloat(Main.rand, 0.3f)), type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
			}
		}
		return false;
	}

	public override void UseItemFrame(Player player)
	{
		((ModItem)this).HoldItemFrame(player);
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation -= Utils.RotatedBy(new Vector2((float)(ModLoader.HasMod("Look") ? 4 : 6), (float)(ModLoader.HasMod("Look") ? (-6) : (-8))) * player.Directions, (double)player.itemRotation, default(Vector2)) - Utils.RotatedBy(new Vector2(0f, 2f) * player.Directions, (double)player.fullRotation, default(Vector2));
	}
}

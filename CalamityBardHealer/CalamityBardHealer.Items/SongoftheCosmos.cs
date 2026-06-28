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

namespace CalamityBardHealer.Items;

public class SongoftheCosmos : BardItem
{
	internal int charge;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<ResourceMaximum>((byte)4, 0);
		base.Empowerments.AddInfo<ResourceRegen>((byte)4, 0);
		base.Empowerments.AddInfo<AttackSpeed>((byte)4, 0);
		base.Empowerments.AddInfo<CriticalStrikeChance>((byte)4, 0);
		base.Empowerments.AddInfo<Defense>((byte)4, 0);
		base.Empowerments.AddInfo<LifeRegeneration>((byte)4, 0);
		base.Empowerments.AddInfo<MovementSpeed>((byte)4, 0);
		base.Empowerments.AddInfo<FlightTime>((byte)4, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 74;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useStyle = 5;
		if (!ModLoader.HasMod("Look"))
		{
			((ModItem)this).Item.holdStyle = 3;
		}
		((ModItem)this).Item.useTime = 36;
		((ModItem)this).Item.useAnimation = 36;
		((ModItem)this).Item.damage = 200;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.crit = 16;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 30, 0, 0);
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).Item.rare = calamity.Find<ModRarity>("BurnishedAuric").Type;
		}
		else
		{
			((ModItem)this).Item.rare = 11;
		}
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 5f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<CosmicSong>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		Item item = ((ModItem)this).Item;
		SoundStyle value = default(SoundStyle);
		((SoundStyle)(ref value))._002Ector("CalamityBardHealer/Sounds/FilthyFlute", (SoundType)0);
		((SoundStyle)(ref value)).SoundLimitBehavior = (SoundLimitBehavior)1;
		((SoundStyle)(ref value)).MaxInstances = 5;
		item.UseSound = value;
		((BardItem)this).InspirationCost = 2;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2 && charge >= 1000)
		{
			int p = Projectile.NewProjectile((IEntitySource)(object)source, Main.MouseWorld, Vector2.Zero, ModContent.ProjectileType<CosmicEncore>(), damage * 2, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			charge = 0;
			return false;
		}
		int random = Main.rand.Next(91);
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			for (int i = 0; i < 5; i++)
			{
				int p2 = Projectile.NewProjectile((IEntitySource)(object)source, position + Vector2.Normalize(velocity) * 84f, velocity, type, damage, knockback, ((Entity)player).whoAmI, ((Vector2)(ref velocity)).Length(), (float)i * 18f + (float)random, (float)((Entity)player).direction * player.gravDir);
				if (Main.projectile[p2].ai[1] > 90f)
				{
					Main.projectile[p2].ai[1] -= 90f;
				}
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p2, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		return false;
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<SongoftheElements>(), 1).AddIngredient(thorium.Find<ModItem>("Holophonor").Type, 1)
				.AddIngredient(calamity.Find<ModItem>("AuricBar").Type, 5)
				.AddTile((int)((ModBlockType)calamity.Find<ModTile>("CosmicAnvil")).Type)
				.Register();
		}
	}

	public override void ModifyInspirationCost(Player player, ref int cost)
	{
		if (player.altFunctionUse == 2)
		{
			cost = 0;
		}
		else if (player.ownedProjectileCounts[ModContent.ProjectileType<CosmicEncore>()] > 0)
		{
			cost /= 2;
		}
	}

	public override bool AltFunctionUse(Player player)
	{
		return charge >= 1000;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	public override void UseItemFrame(Player player)
	{
		((ModItem)this).HoldItemFrame(player);
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation -= Utils.RotatedBy(new Vector2((float)((!ModLoader.HasMod("Look")) ? 2 : 0), (float)(ModLoader.HasMod("Look") ? 4 : 6)) * player.Directions, (double)player.itemRotation, default(Vector2));
	}
}

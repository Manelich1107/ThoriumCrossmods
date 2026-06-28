using Microsoft.Xna.Framework;
using Spooky.Core;
using SpookyBardHealer.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Sounds;

namespace SpookyBardHealer.Items;

public class VerbalFire : BigInstrumentItemBase, ICauldronOutput
{
	private int level = 1;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)2;

	public override void SafeSetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		((BardItem)this).Empowerments.AddInfo<AttackSpeed>((byte)1, 0);
		((BardItem)this).Empowerments.AddInfo<FlatDamage>((byte)1, 0);
		((BardItem)this).Empowerments.AddInfo<Damage>((byte)1, 0);
	}

	public override void SafeSetBardDefaults()
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 58;
		((Entity)((ModItem)this).Item).height = 54;
		((ModItem)this).Item.useStyle = 100;
		((ModItem)this).Item.holdStyle = 3;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.damage = 18;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.value = Item.buyPrice(0, 20, 0, 0);
		((ModItem)this).Item.rare = ModLoader.GetMod("Spooky").Find<ModRarity>("SentientRarity").Type;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 15f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SpookyBardHealer.Projectiles.VerbalFire>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = ThoriumSounds.BikeHorn_Sound;
	}

	public override void SafeBardShoot(int success, int level, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI && player.ownedProjectileCounts[type] <= 0)
		{
			int p = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Main.projectile[p].spriteDirection = (((Entity)Main.projectile[p]).direction = ((Entity)player).direction);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			player.heldProj = p;
		}
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			for (int i = 0; i <= level; i++)
			{
				int p2 = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity + Utils.NextVector2Circular(Main.rand, (float)i, (float)i), ModContent.ProjectileType<VerbalFireSwearWords>(), damage, knockback, ((Entity)player).whoAmI, (float)Main.rand.Next(4), (float)Main.rand.Next(2), Utils.NextFloat(Main.rand));
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p2, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		this.level = level;
	}

	public override void AddRecipes()
	{
		Mod thorium = default(Mod);
		Mod spooky = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium) && ModLoader.TryGetMod("Spooky", ref spooky))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("ViciousMockery").Type, 1).AddIngredient(spooky.Find<ModItem>("SentientHeart").Type, 1)
				.AddTile((int)((ModBlockType)spooky.Find<ModTile>("Cauldron")).Type)
				.Register();
		}
	}

	public override float PlayingSpeedMultiplier(Player player)
	{
		return ((BardItem)this).PlayingSpeedMultiplier(player) * (MathHelper.Max((float)level, 1f) * 0.25f + 0.75f);
	}

	public override void HoldStyle(Player player, Rectangle itemFrame)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += ((player.ownedProjectileCounts[((ModItem)this).Item.shoot] > 0) ? (-player.itemLocation) : (new Vector2(3f, 43f) * player.Directions));
	}

	public override void UseStyle(Player player, Rectangle itemFrame)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation = Vector2.Zero;
	}
}

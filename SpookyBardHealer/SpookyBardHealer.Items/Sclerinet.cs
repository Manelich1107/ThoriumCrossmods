using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SpookyBardHealer.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Sounds;

namespace SpookyBardHealer.Items;

public class Sclerinet : BardItem
{
	internal bool empowered;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<ResourceRegen>((byte)3, 0);
		base.Empowerments.AddInfo<ResourceMaximum>((byte)2, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 76;
		((Entity)((ModItem)this).Item).height = 34;
		((ModItem)this).Item.useStyle = 5;
		if (!ModLoader.HasMod("Look"))
		{
			((ModItem)this).Item.holdStyle = 3;
		}
		((ModItem)this).Item.useTime = 12;
		((ModItem)this).Item.useAnimation = 12;
		((ModItem)this).Item.damage = 42;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 0.5f;
		((ModItem)this).Item.value = Item.buyPrice(0, 20, 0, 0);
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 10f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SpookyBardHealer.Projectiles.Sclerinet>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = ThoriumSounds.Clarinet_Sound;
		((BardItem)this).InspirationCost = 2;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (empowered)
		{
			damage += damage / 2;
		}
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			for (int i = 1; i <= 3; i++)
			{
				int p = Projectile.NewProjectile((IEntitySource)(object)source, position + Vector2.Normalize(velocity) * 56f, velocity + Utils.NextVector2Circular(Main.rand, (float)(i * 2), (float)(i * 2)), type, damage, knockback, ((Entity)player).whoAmI, 0f, empowered ? 1f : 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		empowered = false;
		return false;
	}

	public override void ModifyInspirationCost(Player player, ref int cost)
	{
		if (empowered)
		{
			cost = 0;
		}
	}

	public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		double s = Math.Sin(Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f));
		if (s < 0.0)
		{
			s = 0.0 - s;
		}
		if (empowered)
		{
			for (int i = 0; i < 4; i++)
			{
				spriteBatch.Draw((Texture2D)ModContent.Request<Texture2D>(((ModItem)this).Texture, (AssetRequestMode)2), position + Utils.RotatedBy(Vector2.UnitY, 1.5707963705062866, default(Vector2)) * 3f * (float)s, (Rectangle?)frame, new Color(0, 0, 255, 0) * (float)s, 0f, origin, scale, (SpriteEffects)0, 0f);
			}
		}
		return true;
	}

	public override void AddRecipes()
	{
		Mod thorium = default(Mod);
		Mod spooky = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium) && ModLoader.TryGetMod("Spooky", ref spooky))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(spooky.Find<ModItem>("ArteryPiece").Type, 10).AddIngredient(spooky.Find<ModItem>("CreepyChunk").Type, 15)
				.AddTile(134)
				.Register();
		}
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
		player.itemLocation -= Utils.RotatedBy(new Vector2((float)(ModLoader.HasMod("Look") ? 1 : 3), (float)(ModLoader.HasMod("Look") ? 4 : 6)) * player.Directions, (double)player.itemRotation, default(Vector2));
	}
}

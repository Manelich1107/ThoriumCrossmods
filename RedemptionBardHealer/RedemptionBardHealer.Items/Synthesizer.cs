using Microsoft.Xna.Framework;
using Redemption;
using Redemption.Base;
using Redemption.Globals;
using RedemptionBardHealer.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;

namespace RedemptionBardHealer.Items;

public class Synthesizer : BardItem
{
	public override string Texture => "Redemption/Items/Weapons/HM/Magic/Synthesizer";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)5;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<EmpowermentProlongation>((byte)2, 0);
		ElementID.ItemArcane[((ModItem)this).Item.type] = true;
	}

	public override void SetBardDefaults()
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 36;
		((Entity)((ModItem)this).Item).height = 34;
		((ModItem)this).Item.value = Item.sellPrice(0, 4, 50, 0);
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.holdStyle = 5;
		((ModItem)this).Item.useStyle = 12;
		((ModItem)this).Item.useAnimation = 32;
		((ModItem)this).Item.useTime = 32;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.damage = 48;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::RedemptionBardHealer.Projectiles.Synthesizer>();
		((ModItem)this).Item.shootSpeed = 0f;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.UseSound = CustomSounds.Synth;
		((BardItem)this).InspirationCost = 1;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		int floor = BaseWorldGen.GetFirstTileFloor((int)((Entity)player).Center.X / 16, (int)((Entity)player).Center.Y / 16, true, false, false);
		position = new Vector2(((Entity)player).Center.X, (float)(floor * 16 - 10));
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			float cursorPosFromPlayer = ((Entity)player).Distance(Main.MouseWorld) / (float)(Main.screenHeight / 2 / 24);
			cursorPosFromPlayer = ((!(cursorPosFromPlayer > 24f)) ? (cursorPosFromPlayer / 12f - 1f) : 1f);
			int p = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, Main.myPlayer, cursorPosFromPlayer, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(4f, 0f);
	}
}

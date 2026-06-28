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
using ThoriumMod.Items.BardItems;

namespace CalamityBardHealer.Items;

public class DoomsdayCatharsis : BigInstrumentItemBase
{
	internal int trumpetTimer;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)2;

	public override void SafeSetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		((BardItem)this).Empowerments.AddInfo<AttackSpeed>((byte)2, 0);
		((BardItem)this).Empowerments.AddInfo<CriticalStrikeChance>((byte)2, 0);
		((BardItem)this).Empowerments.AddInfo<Damage>((byte)2, 0);
		((BardItem)this).Empowerments.AddInfo<FlatDamage>((byte)2, 0);
		((BardItem)this).Empowerments.AddInfo<FlightTime>((byte)2, 0);
		((BardItem)this).Empowerments.AddInfo<MovementSpeed>((byte)2, 0);
	}

	public override void SafeSetBardDefaults()
	{
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 76;
		((Entity)((ModItem)this).Item).height = 46;
		((ModItem)this).Item.useStyle = 5;
		if (!ModLoader.HasMod("Look"))
		{
			((ModItem)this).Item.holdStyle = 3;
		}
		((ModItem)this).Item.useTime = 12;
		((ModItem)this).Item.useAnimation = 12;
		((ModItem)this).Item.damage = 215;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.crit = 56;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 2.5f;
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
		((ModItem)this).Item.shootSpeed = 10f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<DoomsdayToot>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		Item item = ((ModItem)this).Item;
		SoundStyle value = default(SoundStyle);
		((SoundStyle)(ref value))._002Ector("CalamityBardHealer/Sounds/DoomsdayCatharsis", (SoundType)0);
		((SoundStyle)(ref value)).SoundLimitBehavior = (SoundLimitBehavior)1;
		((SoundStyle)(ref value)).MaxInstances = 5;
		item.UseSound = value;
	}

	public override void SafeBardShoot(int success, int level, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((Entity)player).whoAmI)
		{
			return;
		}
		int p = Projectile.NewProjectile((IEntitySource)(object)source, position + Vector2.Normalize(velocity) * 76f, velocity, type, (int)((float)damage * (1f + MathHelper.Min(10f, (float)success) * 0.1f)), knockback, ((Entity)player).whoAmI, MathHelper.Lerp(160f, 800f, MathHelper.Min(10f, (float)success) / 10f), 0f, 0f);
		NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		if (trumpetTimer <= 25)
		{
			return;
		}
		trumpetTimer = 0;
		p = Projectile.NewProjectile((IEntitySource)(object)source, position, -Utils.ToRotationVector2(MathHelper.ToRadians(30f)) * ((Vector2)(ref velocity)).Length(), ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.DoomsdayCatharsis>(), (int)((float)damage * (1f + MathHelper.Min(10f, (float)success) * 0.1f)), knockback, ((Entity)player).whoAmI, MathHelper.Lerp(160f, 800f, MathHelper.Min(10f, (float)success) / 10f), 640f, 340f);
		NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		p = Projectile.NewProjectile((IEntitySource)(object)source, position, -Utils.ToRotationVector2(MathHelper.ToRadians(150f)) * ((Vector2)(ref velocity)).Length(), ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.DoomsdayCatharsis>(), (int)((float)damage * (1f + MathHelper.Min(10f, (float)success) * 0.1f)), knockback, ((Entity)player).whoAmI, MathHelper.Lerp(160f, 800f, MathHelper.Min(10f, (float)success) / 10f), -640f, 340f);
		NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		if (success >= 20)
		{
			p = Projectile.NewProjectile((IEntitySource)(object)source, position, -Utils.ToRotationVector2(MathHelper.ToRadians(40f)) * ((Vector2)(ref velocity)).Length(), ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.DoomsdayCatharsis>(), (int)((float)damage * (1f + MathHelper.Min(10f, (float)success) * 0.1f)), knockback, ((Entity)player).whoAmI, MathHelper.Lerp(160f, 800f, MathHelper.Min(10f, (float)success) / 10f), 672f, 300f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			p = Projectile.NewProjectile((IEntitySource)(object)source, position, -Utils.ToRotationVector2(MathHelper.ToRadians(140f)) * ((Vector2)(ref velocity)).Length(), ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.DoomsdayCatharsis>(), (int)((float)damage * (1f + MathHelper.Min(10f, (float)success) * 0.1f)), knockback, ((Entity)player).whoAmI, MathHelper.Lerp(160f, 800f, MathHelper.Min(10f, (float)success) / 10f), -672f, 300f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			if (success >= 30)
			{
				p = Projectile.NewProjectile((IEntitySource)(object)source, position, -Utils.ToRotationVector2(MathHelper.ToRadians(50f)) * ((Vector2)(ref velocity)).Length(), ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.DoomsdayCatharsis>(), (int)((float)damage * (1f + MathHelper.Min(10f, (float)success) * 0.1f)), knockback, ((Entity)player).whoAmI, MathHelper.Lerp(160f, 800f, MathHelper.Min(10f, (float)success) / 10f), 702f, 260f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
				p = Projectile.NewProjectile((IEntitySource)(object)source, position, -Utils.ToRotationVector2(MathHelper.ToRadians(130f)) * ((Vector2)(ref velocity)).Length(), ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.DoomsdayCatharsis>(), (int)((float)damage * (1f + MathHelper.Min(10f, (float)success) * 0.1f)), knockback, ((Entity)player).whoAmI, MathHelper.Lerp(160f, 800f, MathHelper.Min(10f, (float)success) / 10f), -702f, 260f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
		}
	}

	public override void Shoot_OnSuccess(Player player)
	{
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			trumpetTimer++;
		}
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
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += Utils.RotatedBy(new Vector2((float)(ModLoader.HasMod("Look") ? (-4) : (-6)), (float)(ModLoader.HasMod("Look") ? 4 : 2)) * player.Directions, (double)player.itemRotation, default(Vector2));
	}
}

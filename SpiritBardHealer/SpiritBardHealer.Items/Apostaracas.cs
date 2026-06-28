using System;
using Microsoft.Xna.Framework;
using SpiritBardHealer.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Sounds;

namespace SpiritBardHealer.Items;

public class Apostaracas : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)4;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<JumpHeight>((byte)1, 0);
		base.Empowerments.AddInfo<FlightTime>((byte)1, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 44;
		((Entity)((ModItem)this).Item).height = 44;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.useTime = 14;
		((ModItem)this).Item.useAnimation = 14;
		((ModItem)this).Item.damage = 21;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 2.5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 30, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 8f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SpiritBardHealer.Projectiles.Apostaracas>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = ThoriumSounds.Maraca_Sound;
		((BardItem)this).InspirationCost = 1;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			position = Main.MouseWorld;
			float maxRange = 160f;
			Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
			while (enumerator.MoveNext())
			{
				NPC npc = enumerator.Current;
				if (npc.CanBeChasedBy((object)player, false) && ((Entity)npc).Distance(Main.MouseWorld) < maxRange)
				{
					maxRange = ((Entity)npc).Distance(Main.MouseWorld);
					position = ((Entity)npc).Center + (((Entity)npc).position - ((Entity)npc).oldPosition);
				}
			}
			position.X -= (float)((Entity)player).direction * 80f;
			position.Y -= 32f;
			Vector2 shootDir = Utils.RotatedBy(Vector2.UnitY, (double)((float)Math.PI / 4f * (float)(-((Entity)player).direction)), default(Vector2));
			int p = Projectile.NewProjectile((IEntitySource)(object)source, position - shootDir * 160f, shootDir * ((Vector2)(ref velocity)).Length(), type, damage, knockback, ((Entity)player).whoAmI, ((Vector2)(ref shootDir)).Length() * 160f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}
}

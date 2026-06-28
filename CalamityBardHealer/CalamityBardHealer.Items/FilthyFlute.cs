using CalamityBardHealer.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Items.BardItems;

namespace CalamityBardHealer.Items;

public class FilthyFlute : BigInstrumentItemBase
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public override void SafeSetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		((BardItem)this).Empowerments.AddInfo<ResourceMaximum>((byte)1, 0);
		((BardItem)this).Empowerments.AddInfo<ResourceRegen>((byte)1, 0);
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Item.type] = true;
	}

	public override void SafeSetBardDefaults()
	{
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 62;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.useStyle = 5;
		if (!ModLoader.HasMod("Look"))
		{
			((ModItem)this).Item.holdStyle = 3;
		}
		((ModItem)this).Item.useTime = 18;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.damage = 26;
		((ModItem)this).Item.crit = 6;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 80, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 4f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.FilthyFlute>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		Item item = ((ModItem)this).Item;
		SoundStyle value = default(SoundStyle);
		((SoundStyle)(ref value))._002Ector("CalamityBardHealer/Sounds/FilthyFlute", (SoundType)0);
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
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((Entity)player).whoAmI)
		{
			return;
		}
		position += Vector2.Normalize(velocity) * 58f;
		int index = -1;
		float maxDistSQ = 1000000f;
		Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
		while (enumerator.MoveNext())
		{
			NPC npc = enumerator.Current;
			if (npc.CanBeChasedBy((object)null, false))
			{
				float distSQ = ((Entity)player).DistanceSQ(((Entity)npc).Center);
				if (distSQ < maxDistSQ && Collision.CanHit(((Entity)player).Center, 1, 1, ((Entity)npc).Center, 1, 1))
				{
					maxDistSQ = distSQ;
					index = ((Entity)npc).whoAmI;
				}
			}
		}
		if (index > -1)
		{
			velocity = Vector2.Normalize(((Entity)Main.npc[index]).Center - position) * ((Vector2)(ref velocity)).Length();
		}
		int p = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity * (1f + (float)success * 0.05f), type, damage, knockback, ((Entity)player).whoAmI, (float)level * 2.5f, 0f, 0f);
		NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		type = ModContent.ProjectileType<FilthyCreeper>();
		if (success > 4 && player.ownedProjectileCounts[type] < 1)
		{
			p = Projectile.NewProjectile((IEntitySource)(object)source, position, Utils.NextVector2CircularEdge(Main.rand, ((ModItem)this).Item.shootSpeed, ((ModItem)this).Item.shootSpeed) * 3f, type, damage, knockback, ((Entity)player).whoAmI, ((Vector2)(ref velocity)).Length() * (1f + (float)success * 0.05f), (float)level * 2.5f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override void BardHoldItem(Player player)
	{
		ThoriumPlayer t = player.GetModPlayer<ThoriumPlayer>();
		if (t.bardBigInstrumentRotationShift)
		{
			t.bardBigInstrumentRotation += t.bardBigInstrumentRotationSpeed / 2f;
		}
		else
		{
			t.bardBigInstrumentRotation -= t.bardBigInstrumentRotationSpeed / 2f;
		}
	}

	public override void UseItemFrame(Player player)
	{
		((ModItem)this).HoldItemFrame(player);
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += Utils.RotatedBy(new Vector2((float)(ModLoader.HasMod("Look") ? (-1) : (-3))) * player.Directions, (double)player.itemRotation, default(Vector2));
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}
}

using System;
using CalamityBardHealer.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Sounds;

namespace CalamityBardHealer.Items;

public class SongoftheAncients : BigInstrumentItemBase
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public override void SafeSetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		((BardItem)this).Empowerments.AddInfo<ResourceMaximum>((byte)1, 0);
		((BardItem)this).Empowerments.AddInfo<ResourceRegen>((byte)1, 0);
		((BardItem)this).Empowerments.AddInfo<CriticalStrikeChance>((byte)1, 0);
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Item.type] = true;
	}

	public override void SafeSetBardDefaults()
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 70;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.useStyle = 5;
		if (!ModLoader.HasMod("Look"))
		{
			((ModItem)this).Item.holdStyle = 3;
		}
		((ModItem)this).Item.useTime = 28;
		((ModItem)this).Item.useAnimation = 28;
		((ModItem)this).Item.damage = 66;
		((ModItem)this).Item.crit = 6;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 1.25f;
		((ModItem)this).Item.value = Item.sellPrice(0, 12, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 6f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<AncientSong>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = ThoriumSounds.Flute_Sound;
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
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((Entity)player).whoAmI)
		{
			return;
		}
		position += Vector2.Normalize(velocity) * 66f;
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
		for (int i = -1; i <= 1; i++)
		{
			if (i != 0)
			{
				int p = Projectile.NewProjectile((IEntitySource)(object)source, position, Utils.RotatedBy(velocity, (double)((float)i * ((float)Math.PI / 4f)), default(Vector2)), type, damage, knockback, ((Entity)player).whoAmI, (float)(-i), 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
		}
	}

	public override void BardHoldItem(Player player)
	{
		ThoriumPlayer t = player.GetModPlayer<ThoriumPlayer>();
		if (t.bardBigInstrumentRotationShift)
		{
			t.bardBigInstrumentRotation += t.bardBigInstrumentRotationSpeed / 3f;
		}
		else
		{
			t.bardBigInstrumentRotation -= t.bardBigInstrumentRotationSpeed / 3f;
		}
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient(ModLoader.GetMod("ThoriumMod").Find<ModItem>("SongofIceAndFire").Type, 1).AddIngredient(ModLoader.GetMod("ThoriumMod").Find<ModItem>("MeteoriteOboe").Type, 1)
			.AddIngredient(ModLoader.GetMod("ThoriumMod").Find<ModItem>("BrokenHeroFragment").Type, 5)
			.AddTile(134)
			.Register();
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
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation -= Utils.RotatedBy(new Vector2((float)(ModLoader.HasMod("Look") ? 4 : 6)) * player.Directions, (double)player.itemRotation, default(Vector2));
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}
}

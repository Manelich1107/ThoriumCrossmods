using CalamityBardHealer.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Sounds;

namespace CalamityBardHealer.Items;

public class ChristmasCarol : BigInstrumentItemBase
{
	private int trumpetTimer;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)4;

	public override void SafeSetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		((BardItem)this).Empowerments.AddInfo<LifeRegeneration>((byte)2, 0);
		((BardItem)this).Empowerments.AddInfo<Defense>((byte)2, 0);
		((BardItem)this).Empowerments.AddInfo<DamageReduction>((byte)2, 0);
		((BardItem)this).Empowerments.AddInfo<FlightTime>((byte)2, 0);
		((BardItem)this).Empowerments.AddInfo<JumpHeight>((byte)2, 0);
		((BardItem)this).Empowerments.AddInfo<MovementSpeed>((byte)2, 0);
	}

	public override void SafeSetBardDefaults()
	{
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 46;
		((Entity)((ModItem)this).Item).height = 46;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.useTime = 32;
		((ModItem)this).Item.useAnimation = 32;
		((ModItem)this).Item.damage = 567;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f && (object)((ModItem)this).Item.DamageType == ThoriumDamageBase<BardDamage>.Instance)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.crit = 16;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 28, 0, 0);
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).Item.rare = calamity.Find<ModRarity>("CosmicPurple").Type;
		}
		else
		{
			((ModItem)this).Item.rare = 11;
		}
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.shootSpeed = 12f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.ChristmasCarol>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = ThoriumSounds.TambourineSound;
	}

	public override void SafeBardShoot(int success, int level, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((Entity)player).whoAmI)
		{
			return;
		}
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
		int p = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, (float)level, (float)(index + 1), 0f);
		NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("JingleBells").Type, 1).AddIngredient(thorium.Find<ModItem>("Tambourine").Type, 1)
				.AddIngredient(calamity.Find<ModItem>("CosmiliteBar").Type, 8)
				.AddIngredient(calamity.Find<ModItem>("EndothermicEnergy").Type, 20)
				.AddTile((int)((ModBlockType)calamity.Find<ModTile>("CosmicAnvil")).Type)
				.Register();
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
}

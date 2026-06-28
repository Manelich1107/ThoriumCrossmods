using System.Collections.Generic;
using System.Linq;
using CalamityBardHealer.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;

namespace CalamityBardHealer.Items;

public class PledgeofSelflessness : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		base.healType = (HealType)1;
		base.healAmount = 40;
		if (ModContent.GetInstance<BalanceConfig>().healing != 1f)
		{
			base.healAmount = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().healing * (float)base.healAmount, 1f);
		}
		base.healDisplay = true;
		base.isHealer = true;
		base.radiantLifeCost = 5;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance;
		((ModItem)this).Item.mana = 15;
		((Entity)((ModItem)this).Item).width = 36;
		((Entity)((ModItem)this).Item).height = 21;
		((ModItem)this).Item.useTime = 9;
		((ModItem)this).Item.useAnimation = 9;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 30, 0, 0);
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).Item.rare = calamity.Find<ModRarity>("CalamityRed").Type;
		}
		else
		{
			((ModItem)this).Item.rare = 10;
		}
		((ModItem)this).Item.UseSound = SoundID.Item20;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.PledgeofSelflessness>();
		((ModItem)this).Item.shootSpeed = 6f;
	}

	public override void HoldItem(Player player)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (player.lifeRegen > 0)
		{
			player.lifeRegen = 0;
		}
		player.statDefense *= 0f;
		player.endurance *= 0f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			List<int> closest = new List<int>();
			Dictionary<int, float> players = new Dictionary<int, float>();
			for (int i = 0; i < 255; i++)
			{
				if (((Entity)Main.player[i]).active && !Main.player[i].dead && Main.player[i].statLife < Main.player[i].statLifeMax2 && Main.player[i].team == player.team && i != ((Entity)player).whoAmI)
				{
					players.TryAdd(i, ((Entity)Main.player[i]).Distance(Main.MouseWorld));
				}
			}
			for (int j = 0; j < 3; j++)
			{
				if (players.Count > 0 && players != null)
				{
					int who = players.MinBy((KeyValuePair<int, float> kvp) => kvp.Value).Key;
					closest.Add(who);
					int a = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, 0, 0f, ((Entity)player).whoAmI, (float)(who + 1), 0f, 0f);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, a, 0f, 0f, 0f, 0, 0, 0);
					players.Remove(who);
				}
				else if (closest.Count > 0)
				{
					int a2 = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, 0, 0f, ((Entity)player).whoAmI, (float)(Utils.Next<int>(Main.rand, closest.ToArray()) + 1), 0f, 0f);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, a2, 0f, 0f, 0f, 0, 0, 0);
					players.Clear();
				}
			}
			closest.Clear();
		}
		return false;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}
}

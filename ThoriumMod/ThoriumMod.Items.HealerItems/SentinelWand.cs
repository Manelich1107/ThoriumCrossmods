using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

public class SentinelWand : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		isHealer = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance;
		((ModItem)this).Item.mana = 25;
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.useTime = 24;
		((ModItem)this).Item.useAnimation = 24;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.UseSound = SoundID.Item8;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-2f, 0f);
	}

	public override bool? UseItem(Player player)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 15; i++)
		{
			Dust.NewDustDirect(((Entity)player).position, 20, 20, 91, (float)Main.rand.Next(-5, 6), (float)Main.rand.Next(-5, 6), 100, default(Color), 1.25f).noGravity = true;
		}
		int totalHeal = 25 + player.GetThoriumPlayer().healBonus;
		for (int j = 0; j < Main.maxNPCs; j++)
		{
			NPC target = Main.npc[j];
			if (((Entity)target).active && target.townNPC && target.life < target.lifeMax && ((Entity)target).DistanceSQ(((Entity)player).Center) < 360000f)
			{
				int heal = totalHeal;
				bool overHeal = target.life + heal > target.lifeMax;
				if (Main.netMode != 1)
				{
					target.HealLife(heal, requestOrBroadcast: true);
				}
				for (int k = 0; k < (overHeal ? 25 : 10); k++)
				{
					Dust.NewDustDirect(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 91, (float)Main.rand.Next(-3, 4), (float)Main.rand.Next(-3, 4), 100, default(Color), 1.25f).noGravity = true;
				}
			}
		}
		return true;
	}
}

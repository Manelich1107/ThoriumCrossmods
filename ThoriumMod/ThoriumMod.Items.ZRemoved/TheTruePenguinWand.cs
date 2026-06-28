using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.ZRemoved;

[LegacyName(new string[] { "PenguinWandTrue" })]
public class TheTruePenguinWand : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = 1;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 1);
		((ModItem)this).Item.rare = ModContent.RarityType<BloodOrangeRarity>();
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 4;
		((ModItem)this).Item.expert = true;
		isCheat = true;
	}

	public override bool? UseItem(Player player)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Zombie12, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC target = Main.npc[u];
			if (((Entity)target).active && target.type != 148 && target.type != 149 && !target.immortal)
			{
				for (int k = 0; k < 10; k++)
				{
					int dust = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 132, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 150, default(Color), 1f);
					Main.dust[dust].noGravity = true;
				}
				if (Main.netMode != 1)
				{
					target.Despawn();
					NPC.NewNPC(((Entity)target).GetSource_Misc("TheTruePenguinWand"), (int)((Entity)target).Center.X, (int)((Entity)target).Center.Y, Utils.NextBool(Main.rand) ? 148 : 149, 0, 0f, 0f, 0f, 0f, 255);
				}
			}
		}
		return true;
	}
}

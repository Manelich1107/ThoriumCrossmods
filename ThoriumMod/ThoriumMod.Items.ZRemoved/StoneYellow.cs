using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.ZRemoved;

public class StoneYellow : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.useStyle = 4;
		((ModItem)this).Item.rare = ModContent.RarityType<BloodOrangeRarity>();
		isCheat = true;
	}

	public override void HoldItem(Player player)
	{
		player.discountAvailable = true;
	}

	public override bool? UseItem(Player player)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref ThoriumSounds.WineGlass_Sound, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
		for (int k = 0; k < 25; k++)
		{
			int dust = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height - 14, 87, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 100, default(Color), 1.5f);
			Main.dust[dust].noGravity = true;
		}
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC target = Main.npc[u];
			if (!((Entity)target).active || target.immortal)
			{
				continue;
			}
			bool affected = false;
			if (!target.CanBeChasedBy((object)null, false))
			{
				affected = true;
				target.AddBuff(31, 3600, false);
			}
			if (target.townNPC)
			{
				affected = true;
				if (Main.myPlayer == ((Entity)player).whoAmI)
				{
					int value = ((Utils.NextFloat(Main.rand) < 0.75f) ? Main.rand.Next(10, 51) : ((!(Utils.NextFloat(Main.rand) < 0.75f)) ? (10000 * Main.rand.Next(1, 3)) : (100 * Main.rand.Next(2, 21))));
					player.GetThoriumPlayer().DropCoins(((Entity)target).Center, value, skipCache: true);
				}
			}
			if (affected)
			{
				float num102 = 25f;
				for (int i = 0; (float)i < num102; i++)
				{
					Vector2 vector12 = Vector2.UnitX * 0f;
					vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(50f, 50f);
					vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)target).velocity), default(Vector2));
					int num104 = Dust.NewDust(((Entity)target).Center, 0, 0, 87, 0f, 0f, 0, default(Color), 1.35f);
					Main.dust[num104].noGravity = true;
					Main.dust[num104].position = ((Entity)target).Center + vector12;
					Main.dust[num104].velocity = -1f * (((Entity)target).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 4.5f);
				}
			}
		}
		return true;
	}
}

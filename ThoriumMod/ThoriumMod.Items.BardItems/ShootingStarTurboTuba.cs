using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BardItems;

[LegacyName(new string[] { "BalladeersTurboTuba" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class ShootingStarTurboTuba : ModItem
{
	public override void SetStaticDefaults()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Sets.Stats[((ModItem)this).Item.wingSlot] = new WingStats(180, 9f, 2.5f, false, -1f, 1f);
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 22;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 8, 0, 0);
		((ModItem)this).Item.rare = 10;
		((ModItem)this).Item.accessory = true;
	}

	public override bool WingUpdate(Player player, bool inUse)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		if (inUse)
		{
			player.flapSound = true;
			int rate = 6;
			if (player.wings == player.wingsLogic)
			{
				if (player.controlUp)
				{
					rate = 3;
				}
				else if (player.controlDown)
				{
					rate = 10;
				}
			}
			if (player.miscCounter % (rate * 2) == 0)
			{
				SoundEngine.PlaySound(ref SoundID.Item24, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
			}
			if (player.miscCounter % rate == 0)
			{
				int numDusts = 20;
				Vector2 playerVelocity = ((Entity)player).velocity * 0.4f + Vector2.UnitY * player.gravDir * 6f;
				Vector2 playerOffset = ((Entity)player).Center + new Vector2((float)(16 * -((Entity)player).direction), 12f * player.gravDir);
				for (int i = 0; i < numDusts; i++)
				{
					Vector2 position = -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f) / (float)numDusts), default(Vector2)) * new Vector2(1f, 0.25f);
					Vector2 velocity = playerVelocity + position * 1.25f;
					position = position * 8f + playerOffset;
					Dust obj = Dust.NewDustPerfect(position, 90, (Vector2?)velocity, 0, default(Color), 1f);
					obj.noGravity = true;
					obj.scale = 0.8f + (float)rate * 0.04f;
					obj.shader = GameShaders.Armor.GetSecondaryShader(player.cWings, player);
				}
			}
		}
		else if (!inUse && player.controlJump && !player.controlDown && ((Entity)player).velocity.Y * player.gravDir > 0f && player.miscCounter % 20 == 0)
		{
			int numDusts2 = 25;
			Vector2 playerVelocity2 = ((Entity)player).velocity * 0.4f + Vector2.UnitY * player.gravDir * 6f;
			Vector2 playerOffset2 = ((Entity)player).Center + new Vector2(15.25f * (float)(-((Entity)player).direction), 14f * player.gravDir);
			for (int j = 0; j < numDusts2; j++)
			{
				Vector2 position2 = -Utils.RotatedBy(Vector2.UnitY, (double)((float)j * ((float)Math.PI * 2f) / (float)numDusts2), default(Vector2)) * new Vector2(1f, 0.25f);
				Vector2 velocity2 = playerVelocity2 + position2 * 2f;
				position2 = position2 * 8f + playerOffset2;
				Dust obj2 = Dust.NewDustPerfect(position2, 90, (Vector2?)velocity2, 0, default(Color), 1f);
				obj2.noGravity = true;
				obj2.fadeIn = 1f;
				obj2.scale = 0.8f;
				obj2.shader = GameShaders.Armor.GetSecondaryShader(player.cWings, player);
			}
		}
		return ((ModItem)this).WingUpdate(player, inUse);
	}

	public override void VerticalWingSpeeds(Player player, ref float ascentWhenFalling, ref float ascentWhenRising, ref float maxCanAscendMultiplier, ref float maxAscentMultiplier, ref float constantAscend)
	{
		float ascentMult = (player.controlUp ? 1.5f : (player.controlDown ? 0.5f : 1f));
		ascentWhenFalling = 0.75f * ascentMult;
		ascentWhenRising = 0.15f * ascentMult;
		maxCanAscendMultiplier = 1f * ascentMult;
		maxAscentMultiplier = 2.5f * ascentMult;
		constantAscend = 0.125f * ascentMult;
		player.wingTime -= ascentMult - 1f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<ShootingStarFragment>(), 14);
		obj.AddIngredient(3467, 10);
		obj.AddTile(412);
		obj.Register();
	}
}

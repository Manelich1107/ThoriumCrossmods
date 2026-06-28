using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Misc;

public class EnchantedPickaxe : ModItem
{
	internal static int mineEffectDelay;

	internal static int dustEffectDelay;

	internal static int oldTileX;

	internal static int oldTileY;

	public override void SetDefaults()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 14;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.damage = 9;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((ModItem)this).Item.pick = 64;
		((ModItem)this).Item.tileBoost = 1;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.attackSpeedOnlyAffectsWeaponAnimation = true;
	}

	public override void MeleeEffects(Player player, Rectangle hitbox)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 5))
		{
			int dustType = Main.rand.Next(3);
			Dust obj = Dust.NewDustDirect(new Vector2((float)hitbox.X, (float)hitbox.Y), hitbox.Width, hitbox.Height, dustType switch
			{
				0 => 15, 
				1 => 57, 
				_ => 58, 
			}, (float)(((Entity)player).direction * 2), 0f, 150, default(Color), 1f);
			obj.velocity *= 0.2f;
		}
	}

	public override void HoldItem(Player player)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((Entity)player).whoAmI)
		{
			return;
		}
		if (mineEffectDelay <= 0)
		{
			Tile tile = ((Tilemap)(ref Main.tile))[Player.tileTargetX, Player.tileTargetY];
			if ((!((Tile)(ref tile)).HasTile || (!Main.tileHammer[((Tile)(ref tile)).TileType] && !Main.tileAxe[((Tile)(ref tile)).TileType])) && player.ItemAnimationJustStarted)
			{
				mineEffectDelay = player.itemTime * 4;
				dustEffectDelay = player.itemTime;
				player.itemTime = 0;
				oldTileX = Player.tileTargetX;
				oldTileY = Player.tileTargetY;
			}
			return;
		}
		if (dustEffectDelay > 0 && player.ItemAnimationJustStarted)
		{
			Vector2 position = new Vector2((float)oldTileX, (float)oldTileY) * 16f + new Vector2(6f);
			for (int i = 0; i < 10; i++)
			{
				Dust obj = Dust.NewDustPerfect(position, Main.rand.Next(3) switch
				{
					0 => 15, 
					1 => 57, 
					_ => 58, 
				}, (Vector2?)null, 0, default(Color), 1.3f);
				obj.velocity *= 0.2f;
			}
			dustEffectDelay = 0;
		}
		else
		{
			oldTileX = Player.tileTargetX;
			oldTileY = Player.tileTargetY;
		}
		if (mineEffectDelay <= 1)
		{
			for (int j = 0; j < 5; j++)
			{
				Dust obj2 = Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 45, 0f, 0f, 255, default(Color), (float)Main.rand.Next(20, 26) * 0.1f);
				obj2.noLight = true;
				obj2.noGravity = true;
				obj2.velocity *= 0.5f;
			}
		}
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using CalamityMod;
using CalamityMod.Items;
using CalamityMod.Projectiles.Magic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;

namespace RagnarokMod.Items;

[LegacyName(new string[] { "SirensSong" })]
public class AnahitasArpeggioOverride : BardItem, ILocalizedModType, IModType
{
	public float RotationOffset;

	public static readonly SoundStyle CapSound = new SoundStyle("CalamityMod/Sounds/Item/HarpLV6", (SoundType)0);

	public static readonly SoundStyle EndSound = new SoundStyle("CalamityMod/Sounds/Item/HarpEnd", (SoundType)0);

	public static readonly SoundStyle HitSound = new SoundStyle("CalamityMod/Sounds/Item/HarpNoteHit", (SoundType)0);

	public override string Texture => "CalamityMod/Items/Weapons/Magic/AnahitasArpeggio";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetStaticDefaults()
	{
		base.Empowerments.AddInfo<AquaticAbility>((byte)3, 0);
		base.Empowerments.AddInfo<MovementSpeed>((byte)2, 0);
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 56;
		((Entity)((ModItem)this).Item).height = 50;
		((ModItem)this).Item.damage = 60;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.mana = 7;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.attackSpeedOnlyAffectsWeaponAnimation = true;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 6.5f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityLimeBuyPrice;
		((ModItem)this).Item.rare = 7;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<AnahitasArpeggioNote>();
		((ModItem)this).Item.shootSpeed = 13f;
		((ModItem)this).Item.useStyle = 5;
		if (!ModLoader.HasMod("Look"))
		{
			((ModItem)this).Item.holdStyle = 3;
		}
	}

	public override bool CanPlayInstrument(Player player)
	{
		return CalamityUtils.Calamity(player).arpeggioCooldown <= 0;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		int musicNoteCap = (Main.zenithWorld ? 7 : 6);
		int nonReleasedMusicNotes = 0;
		Enumerator<Projectile> enumerator = Main.ActiveProjectiles.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Projectile proj = enumerator.Current;
			if (proj.type == ((ModItem)this).Item.shoot && proj.owner == ((Entity)player).whoAmI && proj.ai[1] != 2f)
			{
				nonReleasedMusicNotes++;
			}
		}
		if (nonReleasedMusicNotes >= musicNoteCap)
		{
			if (!Main.zenithWorld)
			{
				SoundStyle capSound = CapSound;
				((SoundStyle)(ref capSound)).Volume = 0.8f;
				SoundEngine.PlaySound(ref capSound, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			}
			return false;
		}
		if (nonReleasedMusicNotes <= 0)
		{
			RotationOffset = Utils.NextFloat(Main.rand, 0f, (float)Math.PI * 2f);
		}
		Projectile note = Projectile.NewProjectileDirect((IEntitySource)(object)source, position, Vector2.Zero, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, (float)nonReleasedMusicNotes);
		CalamityUtils.ModProjectile<AnahitasArpeggioNote>(note)._randomReleaseRotationOffset = RotationOffset;
		return false;
	}

	public override void BardHoldItem(Player player)
	{
		CalamityUtils.Calamity(player).mouseWorldListener = true;
	}

	public override void UseStyle(Player player, Rectangle heldItemFrame)
	{
		player.itemLocation.X -= 15f * (float)((Entity)player).direction;
		player.itemLocation.Y += 15f * player.gravDir;
	}

	public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
	{
		int nonReleasedMusicNotes = Enumerable.Count(Main.projectile, (Projectile proj) => proj.type == ((ModItem)this).Item.shoot && Main.myPlayer == proj.owner && ((Entity)proj).active && proj.ai[1] != 2f);
		if (nonReleasedMusicNotes >= 6)
		{
			mult *= 0.25f;
		}
	}

	public override void BardModifyTooltips(List<TooltipLine> tooltips)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		TooltipLine line = tooltips.FirstOrDefault((TooltipLine x) => x.Text.Contains("[GFB]") && x.Mod == "Terraria");
		if (line != null)
		{
			line.Text = Lang.SupportGlyphs(ILocalizedModTypeExtensions.GetLocalizedValue((ILocalizedModType)(object)this, Main.zenithWorld ? "TooltipGFB" : "TooltipNormal"));
			if (Main.zenithWorld)
			{
				line.OverrideColor = Main.DiscoColor;
			}
		}
	}
}

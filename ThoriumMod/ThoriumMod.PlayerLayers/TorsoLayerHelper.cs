using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Core.DataClasses;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.BossThePrimordials.Slag;
using ThoriumMod.Items.Geode;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.Misc;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Items.Vanity;
using ThoriumMod.Items.Vanity.Contest;
using ThoriumMod.Utilities;

namespace ThoriumMod.PlayerLayers;

[Autoload(/*Could not decode attribute arguments.*/)]
public sealed class TorsoLayerHelper : ModPlayer
{
	/// <summary>
	/// Data indexed by body equip slot
	/// </summary>
	public static Dictionary<int, PlayerLayerData> DataBySlot { get; private set; }

	/// <summary>
	/// Data which is not determined by equip visibility, can be any condition.
	/// Will be prioritized over <see cref="P:ThoriumMod.PlayerLayers.TorsoLayerHelper.DataBySlot" />
	/// </summary>
	public static List<(Func<PlayerDrawSet, bool>, PlayerLayerData)> DataByCondition { get; private set; }

	private void RegisterData()
	{
		AddDataBySlot<CyberPunkSuit>(new PlayerLayerData(null, delegate(PlayerDrawSet drawInfo)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			int cyberPunkValue = drawInfo.drawPlayer.GetThoriumPlayer().GetCyberPunkValue();
			return (cyberPunkValue >= 0 && cyberPunkValue <= 3) ? ((ModType)this).Mod.Assets.Request<Texture2D>("Glow/CyberSetBody_Glow" + cyberPunkValue, (AssetRequestMode)2) : null;
		}));
		AddDataBySlot<Sundress>(new PlayerLayerData((Color color, PlayerDrawSet drawInfo) => drawInfo.colorArmorBody, (PlayerDrawSet drawInfo) => ((ModType)this).Mod.Assets.Request<Texture2D>("Items/Vanity/Contest/Sundress_Body_Dyed", (AssetRequestMode)2), null, (PlayerDrawSet drawInfo) => drawInfo.drawPlayer.GetThoriumPlayer().cBodyCached));
		AddDataBySlot<GeodeChestplate>(new PlayerLayerData((Color color, PlayerDrawSet drawInfo) => drawInfo.drawPlayer.GetImmuneAlphaPure(new Color(255, 255, 255, 0) * 0.75f, drawInfo.shadow), null));
		AddDataBySlot<SnarbolaxCoat>();
		AddDataBySlot<ConduitSuit>();
		AddDataBySlot<PyromancerTabard>();
		AddDataBySlot<ShadeMasterGarb>();
		AddDataBySlot<BioTechGarment>();
		DataByCondition.Add(((PlayerDrawSet drawInfo) => drawInfo.drawPlayer.GetThoriumPlayer().setVanityFolv, new PlayerLayerData((Color color, PlayerDrawSet drawInfo) => color * drawInfo.drawPlayer.GetThoriumPlayer().setVanityFolvTimer, (PlayerDrawSet drawInfo) => ((ModType)this).Mod.Assets.Request<Texture2D>("Glow/FolvsAncientRobe_Glow" + (drawInfo.drawPlayer.GetThoriumPlayer().setVanityFolvStage + 1), (AssetRequestMode)2))));
		DataByCondition.Add(((PlayerDrawSet drawInfo) => drawInfo.drawPlayer.GetThoriumPlayer().setVanityDarkNexus, new PlayerLayerData((Color color, PlayerDrawSet drawInfo) => color * drawInfo.drawPlayer.GetThoriumPlayer().setVanityDarkNexusTimer, (PlayerDrawSet drawInfo) => ((ModType)this).Mod.Assets.Request<Texture2D>("Glow/DarkNexusRobe_Glow", (AssetRequestMode)2))));
		DataByCondition.Add(((PlayerDrawSet drawInfo) => drawInfo.drawPlayer.GetThoriumPlayer().setVanityCephalopod, new PlayerLayerData((Color color, PlayerDrawSet drawInfo) => color * drawInfo.drawPlayer.GetThoriumPlayer().setVanityCephalopodTimer, (PlayerDrawSet drawInfo) => ((ModType)this).Mod.Assets.Request<Texture2D>("Glow/CephalopodSuit_Glow", (AssetRequestMode)2))));
	}

	/// <inheritdoc cref="M:ThoriumMod.PlayerLayers.TorsoLayerHelper.AddDataBySlot(System.String,ThoriumMod.Core.DataClasses.PlayerLayerData)" />
	private void AddDataBySlot<T>(PlayerLayerData data = null) where T : class
	{
		AddDataBySlot(typeof(T).Name, data);
	}

	/// <summary>
	/// Assigns <paramref name="data" /> to the given body equip
	/// </summary>
	/// <param name="bodyEquipName">The name of the body equip texture, usually the item name</param>
	/// <param name="data">The data. Leave as null to initialize action-less data which will simply draw a glowmask (basic behavior)</param>
	private void AddDataBySlot(string bodyEquipName, PlayerLayerData data = null)
	{
		DataBySlot[EquipLoader.GetEquipSlot(((ModType)this).Mod, bodyEquipName, (EquipType)1)] = data ?? new PlayerLayerData(null, null);
	}

	/// <summary>
	/// Gets a texture that can be drawn
	/// </summary>
	public static Texture2D GetTexture(PlayerDrawSet drawInfo, ref Color color, ref Vector2 offset, ref int shader)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = null;
		foreach (var item in DataByCondition)
		{
			if (item.Item1(drawInfo) && item.Item2.Extract(drawInfo, out var condTexture, ref color, ref offset, ref shader) && condTexture != null)
			{
				texture = condTexture;
				break;
			}
		}
		if (texture == null && DataBySlot.TryGetValue(drawInfo.drawPlayer.body, out var slotData) && !slotData.Extract(drawInfo, out texture, ref color, ref offset, ref shader))
		{
			return null;
		}
		return texture;
	}

	public override void Load()
	{
		DataBySlot = new Dictionary<int, PlayerLayerData>();
		DataByCondition = new List<(Func<PlayerDrawSet, bool>, PlayerLayerData)>();
	}

	public override void SetStaticDefaults()
	{
		RegisterData();
	}

	public override void Unload()
	{
		DataBySlot = null;
		DataByCondition = null;
	}

	public override void ModifyDrawInfo(ref PlayerDrawSet drawInfo)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (DataBySlot.TryGetValue(((ModPlayer)this).Player.body, out var data) && data.HandledByVanilla)
		{
			Color color = Color.White;
			if (data.HasCustomColor)
			{
				color = data.Color(color, drawInfo);
			}
			if (drawInfo.hideEntirePlayer)
			{
				color = Color.Transparent;
			}
			drawInfo.bodyGlowColor = color;
			drawInfo.armGlowColor = color;
		}
	}
}

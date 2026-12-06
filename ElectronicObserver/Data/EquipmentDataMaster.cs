using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ElectronicObserver.Data
{


	/// <summary>
	/// 装備のマスターデータを保持します。
	/// </summary>
	public class EquipmentDataMaster : ResponseWrapper, IIdentifiable
	{

		/// <summary>
		/// 装備ID
		/// </summary>
		public int EquipmentID => (int)RawData.api_id;

		/// <summary>
		/// 図鑑番号
		/// </summary>
		public int AlbumNo => (int)RawData.api_sortno;

		/// <summary>
		/// 名前
		/// </summary>
		public string Name => RawData.api_name;


		/// <summary>
		/// 装備種別
		/// </summary>
		public ReadOnlyCollection<int> EquipmentType => Array.AsReadOnly((int[])RawData.api_type);



		#region Parameters

		/// <summary>
		/// 装甲
		/// </summary>
		public int Armor => (int)RawData.api_souk;

		/// <summary>
		/// 火力
		/// </summary>
		public int Firepower => (int)RawData.api_houg;

		/// <summary>
		/// 雷装
		/// </summary>
		public int Torpedo => (int)RawData.api_raig;

		/// <summary>
		/// 爆装
		/// </summary>
		public int Bomber => (int)RawData.api_baku;

		/// <summary>
		/// 対空
		/// </summary>
		public int AA => (int)RawData.api_tyku;

		/// <summary>
		/// 対潜
		/// </summary>
		public int ASW => (int)RawData.api_tais;

		/// <summary>
		/// 命中 / 対爆
		/// </summary>
		public int Accuracy => (int)RawData.api_houm;

		/// <summary>
		/// 回避 / 迎撃
		/// </summary>
		public int Evasion => (int)RawData.api_houk;

		/// <summary>
		/// 索敵
		/// </summary>
		public int LOS => (int)RawData.api_saku;

		/// <summary>
		/// 運
		/// </summary>
		public int Luck => (int)RawData.api_luck;

		/// <summary>
		/// 射程
		/// </summary>
		public int Range => (int)RawData.api_leng;

		#endregion


		/// <summary>
		/// レアリティ
		/// </summary>
		public int Rarity => (int)RawData.api_rare;

		/// <summary>
		/// 廃棄資材
		/// </summary>
		public ReadOnlyCollection<int> Material => Array.AsReadOnly((int[])RawData.api_broken);

		/// <summary>
		/// 図鑑説明
		/// </summary>
		public string Message => RawData.api_info() ? ((string)RawData.api_info).Replace("<br>", "\r\n") : "";


		/// <summary>
		/// 基地航空隊：配置コスト
		/// </summary>
		public int AircraftCost => RawData.api_cost() ? (int)RawData.api_cost : 0;


		/// <summary>
		/// 基地航空隊：戦闘行動半径
		/// </summary>
		public int AircraftDistance => RawData.api_distance() ? (int)RawData.api_distance : 0;



		/// <summary>
		/// 深海棲艦専用装備かどうか
		/// </summary>
		public bool IsAbyssalEquipment => EquipmentID > 1500;


		/// <summary>
		/// 図鑑に載っているか
		/// </summary>
		public bool IsListedInAlbum => AlbumNo > 0;


		/// <summary>
		/// 装備種別：小分類
		/// </summary>
		public int CardType => (int)RawData.api_type[1];

		/// <summary>
		/// 装備種別：カテゴリ
		/// </summary>
		public EquipmentTypes CategoryType => (EquipmentTypes)(int)RawData.api_type[2];

		public EquipmentTypes CategoryType2
		{
			get
			{
				switch (EquipmentID)
				{
					case 128:
					case 281:
					case 465:
						return (EquipmentTypes)38; // 大口径主砲(II)
					case 142:
					case 460:
						return (EquipmentTypes)93; // 大型電探(II)
					case 151:
						return (EquipmentTypes)94; // 艦上偵察機(II)
					case 467:
						return (EquipmentTypes)95; // 副砲（II）
					case 561:
						return (EquipmentTypes)91; // 噴式戦闘爆撃機(II)
					default:
						return CategoryType;
				}
			}
		}

		/// <summary>
		/// 装備種別：カテゴリ
		/// </summary>
		public EquipmentType CategoryTypeInstance => KCDatabase.Instance.EquipmentTypes[(int)CategoryType];
		public EquipmentType CategoryTypeInstance2 => KCDatabase.Instance.EquipmentTypes[(int)CategoryType2];
		
		/// <summary>
		/// 装備種別：アイコン
		/// </summary>
		public int IconType => (int)RawData.api_type[3];


		/// <summary>
		/// 増設スロットに装備可能な艦船ID、艦種ID、艦型ID、装備可能改修LVのリスト
		/// </summary>
		public int[] equippableShipsAtExpansion = new int[0];
		public int[] equippableStypeAtExpansion = new int[0];
		public int[] equippableCtypeAtExpansion = new int[0];
		public int equippableRequestLevel = 0;
		public IEnumerable<int> EquippableShipsAtExpansion => equippableShipsAtExpansion;
		public IEnumerable<int> EquippableStypeAtExpansion => equippableStypeAtExpansion;
		public IEnumerable<int> EquippableCtypeAtExpansion => equippableCtypeAtExpansion;


		/// <summary>
		/// 改修可能かどうか
		/// </summary>
		public bool Improvable { get; set; }
		public List<Improvement> Improvements { get; set; } = new();

		/// <summary>
		/// 改修可能な最大改修値が+4かどうか
		/// </summary>
		public bool improvementCap4 { get; set; }

		/// <summary>
		/// 改修情報
		/// </summary>
		public class Improvement
		{
			/// <summary>
			/// 改修後の派生装備情報。
			/// [ (string)x, y ] または ["false",-1]
			/// </summary>
			public List<string> Upgrade { get; set; } = new();

			/// <summary>
			/// 曜日ごとの担当艦娘
			/// </summary>
			public ReqCondition Req { get; set; } = new();

			/// <summary>
			/// 改修資源情報。
			/// 1つ目は 開発資源、2つ目以降は 改修資源とアイテム
			/// </summary>
			public ResourceBlock Resource { get; set; } = new();
		}

		/// <summary>
		/// この装備を素材として使用する改修先装備IDの一覧
		/// </summary>
		public int[] improvementFeed = new int[0];
		public IEnumerable<int> ImprovementFeed => improvementFeed;

		public class ReqCondition
		{
			public List<List<int>> WeekConditions { get; set; } = new();
		}

		public class ResourceBlock
		{
			public ResourceEntry BaseResource { get; set; }
			public List<ResourceEntry> ExtraResources { get; set; } = new();
		}

		public class ResourceEntry
		{
			public int Mat1 { get; set; }
			public int Mat2 { get; set; }
			public int Mat3 { get; set; }
			public int Mat4 { get; set; }
			public List<ResourceItem> Items { get; set; } = new();
		}

		public class ResourceItem
		{
			public string Id { get; set; } = "-1";
			public int NeedCount { get; set; }
		}

		/// <summary>
		/// 改修可能な曜日。
		/// 日曜日を0、土曜日を6とする。
		/// </summary>
		public IEnumerable<int> ImprovableDays =>
			Improvements?
				.Where(improvement => improvement?.Req?.WeekConditions != null)
				.SelectMany(improvement => improvement.Req.WeekConditions
					.SelectMany((shipIds, day) =>
						shipIds != null && shipIds.Any(id => id >= 0)
							? new[] { day }
							: Enumerable.Empty<int>()))
				.Distinct()
				.OrderBy(day => day)
			?? Enumerable.Empty<int>();






		// 以降自作判定
		// note: icontype の扱いについては再考の余地あり

		/// <summary> 砲系かどうか </summary>
		public bool IsGun =>
			CategoryType == EquipmentTypes.MainGunSmall ||
			CategoryType == EquipmentTypes.MainGunMedium ||
			CategoryType == EquipmentTypes.MainGunLarge ||
			CategoryType == EquipmentTypes.MainGunLarge2 ||
			CategoryType == EquipmentTypes.SecondaryGun ||
			CategoryType == EquipmentTypes.SecondaryGun2;

		/// <summary> 主砲系かどうか </summary>
		public bool IsMainGun =>
			CategoryType == EquipmentTypes.MainGunSmall ||
			CategoryType == EquipmentTypes.MainGunMedium ||
			CategoryType == EquipmentTypes.MainGunLarge ||
			CategoryType == EquipmentTypes.MainGunLarge2;

		/// <summary> 副砲系かどうか </summary>
		public bool IsSecondaryGun => 
			CategoryType == EquipmentTypes.SecondaryGun ||
			CategoryType == EquipmentTypes.SecondaryGun2;

		/// <summary> 魚雷系かどうか </summary>
		public bool IsTorpedo => CategoryType == EquipmentTypes.Torpedo || CategoryType == EquipmentTypes.SubmarineTorpedo;

		/// <summary> 後期型魚雷かどうか </summary>
		public bool IsLateModelTorpedo =>
			EquipmentID == 213 ||   // 後期型艦首魚雷(6門)
			EquipmentID == 214 ||   // 熟練聴音員+後期型艦首魚雷(6門)
			EquipmentID == 383 ||   // 後期型53cm艦首魚雷(8門)
			EquipmentID == 441 ||   // 21inch艦首魚雷発射管6門(後期型)
			EquipmentID == 443 ||   // 潜水艦後部魚雷発射管4門(後期型)
			EquipmentID == 457 ||   // 後期型艦首魚雷(4門)
			EquipmentID == 461 ||   // 熟練聴音員+後期型艦首魚雷(4門)
			EquipmentID == 512;     // 21inch艦首魚雷発射管4門(後期型)

		/// <summary> 高角砲かどうか </summary>
		public bool IsHighAngleGun => IconType == 16;

		/// <summary> 特殊高角砲（素対空8以上）かどうか 高角砲+高射装置</summary>
		public bool IsSpecialHighAngleGun => IsHighAngleGun && AA >= 8;

		/// <summary> 特殊機銃（素対空9以上）かどうか 集中配備機銃</summary>
		public bool IsSpecialAAGun => CategoryType == EquipmentTypes.AAGun && AA >= 9;


		/// <summary> 航空機かどうか </summary>
		public bool IsAircraft
		{
			get
			{
				switch (CategoryType)
				{
					case EquipmentTypes.CarrierBasedFighter:
					case EquipmentTypes.CarrierBasedBomber:
					case EquipmentTypes.CarrierBasedTorpedo:
					case EquipmentTypes.SeaplaneBomber:
					case EquipmentTypes.Autogyro:
					case EquipmentTypes.ASPatrol:
					case EquipmentTypes.SeaplaneFighter:
					case EquipmentTypes.LandBasedAttacker:
					case EquipmentTypes.Interceptor:
					case EquipmentTypes.HeavyBomber:
					case EquipmentTypes.JetFighter:
					case EquipmentTypes.JetBomber:
					case EquipmentTypes.JetTorpedo:
					
					case EquipmentTypes.CarrierBasedRecon:
					case EquipmentTypes.SeaplaneRecon:
					case EquipmentTypes.FlyingBoat:
					case EquipmentTypes.LandBasedRecon:
					case EquipmentTypes.JetRecon:
						return true;

					default:
						return false;
				}
			}
		}

		/// <summary> 戦闘に参加する航空機かどうか </summary>
		public bool IsCombatAircraft
		{
			get
			{
				switch (CategoryType)
				{
					case EquipmentTypes.CarrierBasedFighter:
					case EquipmentTypes.CarrierBasedBomber:
					case EquipmentTypes.CarrierBasedTorpedo:
					case EquipmentTypes.SeaplaneBomber:
					case EquipmentTypes.Autogyro:
					case EquipmentTypes.ASPatrol:
					case EquipmentTypes.SeaplaneFighter:
					case EquipmentTypes.LandBasedAttacker:
					case EquipmentTypes.Interceptor:
					case EquipmentTypes.HeavyBomber:
					case EquipmentTypes.JetFighter:
					case EquipmentTypes.JetBomber:
					case EquipmentTypes.JetTorpedo:
						return true;

					default:
						return false;
				}
			}
		}

		/// <summary> 偵察機かどうか </summary>
		public bool IsReconAircraft
		{
			get
			{
				switch (CategoryType)
				{
					case EquipmentTypes.CarrierBasedRecon:
					case EquipmentTypes.SeaplaneRecon:
					case EquipmentTypes.FlyingBoat:
					case EquipmentTypes.LandBasedRecon:
					case EquipmentTypes.JetRecon:
						return true;

					default:
						return false;
				}
			}
		}

		/// <summary> 対潜攻撃可能な航空機かどうか </summary>
		public bool IsAntiSubmarineAircraft
		{
			get
			{
				switch (CategoryType)
				{
					case EquipmentTypes.CarrierBasedBomber:
					case EquipmentTypes.CarrierBasedTorpedo:
					case EquipmentTypes.SeaplaneBomber:
					case EquipmentTypes.Autogyro:
					case EquipmentTypes.ASPatrol:
					case EquipmentTypes.FlyingBoat:
					case EquipmentTypes.LandBasedAttacker:
					case EquipmentTypes.HeavyBomber:
					case EquipmentTypes.JetBomber:
					case EquipmentTypes.JetTorpedo:
						return ASW > 0;

					default:
						return false;
				}
			}
		}

		/// <summary> 夜間行動可能な航空機かどうか Aタイプ(夜戦/夜攻/夜爆) </summary>
		public bool IsNightAircraftTypeA => IsNightFighter || IsNightAttacker || IsNightBomber;

		/// <summary> 夜間行動可能な航空機かどうか Bタイプ (Swordfish/光電管彗星/爆戦岩井)</summary>
		public bool IsNightAircraftTypeB => IsNightPhotocellBomber || IsSwordfish || EquipmentID == 154;

		/// <summary> 夜間戦闘機かどうか </summary>
		public bool IsNightFighter => IconType == 45;

		/// <summary> 夜間爆撃機かどうか </summary>
		public bool IsNightBomber => IconType == 58;

		/// <summary> 光電管彗星かどうか </summary>
		public bool IsNightPhotocellBomber => EquipmentID == 320;

		/// <summary> 夜間攻撃機かどうか </summary>
		public bool IsNightAttacker => IconType == 46;

		/// <summary> 夜間瑞雲かどうか </summary>
		public bool IsNightZuiun => IconType == 51;

		/// <summary> Swordfish 系艦上攻撃機かどうか </summary>
		public bool IsSwordfish => CategoryType == EquipmentTypes.CarrierBasedTorpedo && Name.Contains("Swordfish");

		/// <summary> 電探かどうか </summary>
		public bool IsRadar => CategoryType == EquipmentTypes.RadarSmall || CategoryType == EquipmentTypes.RadarLarge || CategoryType == EquipmentTypes.RadarLarge2;

		/// <summary> 対空電探かどうか </summary>
		public bool IsAirRadar => IsRadar && AA >= 2;

		/// <summary> 対水上電探かどうか </summary>
		public bool IsSurfaceRadar => IsRadar && LOS >= 5;

		/// <summary> 測距儀付き電探(大和型電探)かどうか </summary>
		public bool IsRadarWithRangeFinder =>
			EquipmentID == 142 ||       //15m二重測距儀+21号電探改二
			EquipmentID == 460;			//15m二重測距儀改+21号電探改二+熟練射撃指揮所


		/// <summary> ソナーかどうか </summary>
		public bool IsSonar => CategoryType == EquipmentTypes.Sonar || CategoryType == EquipmentTypes.SonarLarge;

		/// <summary> 爆雷かどうか(投射機/対潜迫撃砲は含まない) </summary>
		public bool IsDepthCharge =>
			EquipmentID == 226 ||       // 九五式爆雷 
			EquipmentID == 227 ||       // 二式爆雷
			EquipmentID == 378 ||       // 対潜短魚雷(試作初期型)
			EquipmentID == 439 ||       // Hedgehog(初期型)
			EquipmentID == 488;         // 二式爆雷改二

		/// <summary> 爆雷投射機かどうか(爆雷/対潜迫撃砲は含まない) </summary>
		public bool IsDepthChargeProjector =>
			EquipmentID == 44  ||       // 九四式爆雷投射機
			EquipmentID == 45  ||       // 三式爆雷投射機
			EquipmentID == 288 ||       // 試製15cm9連装対潜噴進砲
			EquipmentID == 287 ||       // 三式爆雷投射機 集中配備
			EquipmentID == 377 ||       // RUR-4A Weapon Alpha改
			EquipmentID == 472 ||       // Mk.32 対潜魚雷(Mk.2落射機)
			EquipmentID == 569;         // 三式爆雷投射機改

		/// <summary> 対潜迫撃砲かどうか(爆雷/爆雷投射機は含まない) </summary>
		public bool IsAntiSubmarineMortar =>
			EquipmentID == 346 ||       // 二式12cm迫撃砲
			EquipmentID == 347;         // 二式12cm迫撃砲改

		/// <summary> 夜間作戦航空要員かどうか </summary>
		public bool IsNightAviationPersonnel =>
			EquipmentID == 258 ||       // 夜間作戦航空要員
			EquipmentID == 259;         // 夜間作戦航空要員+熟練甲板員

		/// <summary> 高高度局戦かどうか </summary>
		public bool IsHightAltitudeFighter =>
			EquipmentID == 350 ||   // Me163B
			EquipmentID == 351 ||   // 試製 秋水
			EquipmentID == 352;     // 秋水

		/// <summary> 対空噴進弾幕が発動可能なロケットランチャーかどうか </summary>
		public bool IsAARocketLauncher =>
			EquipmentID == 274;

		/// <summary> 装備運用枠のカウント対象外かどうか </summary>
		public bool IsNotCountEquipmentType =>
			CategoryType == EquipmentTypes.Ration ||
			CategoryType == EquipmentTypes.DamageControl ||
			CategoryType == EquipmentTypes.Supplies;

		/// <summary> 対地艦爆かどうか</summary>
		public bool IsAntiGroundBomber =>
			EquipmentID == 319 ||       // 彗星一二型(六三四空/三号爆弾搭載機)
			EquipmentID == 320 ||       // 彗星一二型(三一号光電管爆弾搭載機)
			EquipmentID == 391 ||       // 九九式艦爆二二型
			EquipmentID == 392 ||       // 九九式艦爆二二型(熟練)
			EquipmentID == 148 ||       // 試製南山
			EquipmentID == 277 ||       // FM-2
			EquipmentID == 233 ||       // F4U-1D
			EquipmentID == 474 ||       // F4U-4
			EquipmentID == 420 ||       // SB2C-3
			EquipmentID == 421 ||       // SB2C-5
			EquipmentID == 64 ||       // Ju87C改
			EquipmentID == 305 ||       // Ju87C改二(KMX搭載機)
			EquipmentID == 306 ||       // Ju87C改二(KMX搭載機/熟練)
			EquipmentID == 541 ||       // SBD(Yellow Wings)
			EquipmentID == 544 ||       // SBD VB-2(爆撃飛行隊)
			EquipmentID == 550 ||       // 試製 明星(増加試作機)
			EquipmentID == 551 ||       // 明星改
			EquipmentID == 552 ||       // 九九式練爆二二型改(夜間装備実験機)
			EquipmentID == 578 ||       // SB2U-2
			EquipmentID == 587;         // V-156F(SB2U輸出型)

		/// <summary> 改修値が制空に影響する艦爆かどうか(要は爆戦)</summary>
		public bool IsAirLevelBonusedGroundBomber =>
			EquipmentID == 60 ||       // 零式艦戦62型(爆戦)
			EquipmentID == 154 ||       // 零戦62型(爆戦/岩井隊)
			EquipmentID == 219 ||       // 零式艦戦63型(爆戦)
			EquipmentID == 447 ||       // 零式艦戦64型(複座KMX搭載機)
			EquipmentID == 487;         // 零式艦戦64型(熟練爆戦)

		/// <summary> デフォルトで増設スロットに載るかどうか</summary>
		public bool IsExslotEquipped =>
			CategoryType == EquipmentTypes.ExtraArmor ||
			CategoryType == EquipmentTypes.AAGun ||
			CategoryType == EquipmentTypes.DamageControl ||
			CategoryType == EquipmentTypes.ExtraArmorMedium ||
			CategoryType == EquipmentTypes.ExtraArmorLarge ||
			CategoryType == EquipmentTypes.AADirector ||
			CategoryType == EquipmentTypes.SurfaceShipPersonnel ||
			CategoryType == EquipmentTypes.Ration ||
			CategoryType == EquipmentTypes.Supplies;

		/// <summary> 基地航空隊のみの航空機かどうか </summary>
		public bool IsAircraftOnlyAirbase
		{
			get
			{
				switch (CategoryType2)
				{
					case EquipmentTypes.LandBasedAttacker:
					case EquipmentTypes.Interceptor:
					case EquipmentTypes.HeavyBomber:
					case EquipmentTypes.LandBasedRecon:
					case EquipmentTypes.JetBomber2:
						return true;

					default:
						return false;
				}
			}
		}

		/// <summary> 秋刀魚漁支援装備かどうか </summary>
		public bool IsSanmaEquip
		{
			get
			{
				switch (CategoryType2)
				{
					case EquipmentTypes.Searchlight:
					case EquipmentTypes.SearchlightLarge:
					case EquipmentTypes.SurfaceShipPersonnel:
					case EquipmentTypes.Autogyro:
					case EquipmentTypes.ASPatrol:
					case EquipmentTypes.FlyingBoat:
					case EquipmentTypes.SeaplaneRecon:
					case EquipmentTypes.SeaplaneBomber:
					case EquipmentTypes.Ration:
						return true;
					case EquipmentTypes.CarrierBasedTorpedo:
						switch(EquipmentID)
						{
							case 242:       // Swordfish
							case 243:       // Swordfish Mk.II(熟練)
							case 244:       // Swordfish Mk.III(熟練)
								return true;
							default:
								return false;
						}
					case EquipmentTypes.AviationPersonnel:
						switch (EquipmentID)
						{
							case 258:       // 夜間作戦航空要員
							case 259:       // 夜間作戦航空要員+熟練甲板員
								return true;
							default:
								return false;
						}
					case EquipmentTypes.Sonar:
						switch (EquipmentID)
						{
							case 47:        // 三式水中探信儀
							case 438:       // 三式水中探信儀改
							case 260:       // Type124 ASDIC
							case 261:       // Type144/147 ASDIC
							case 262:       // HF/DF + Type144/147 ASDIC
								return true;
							default:
								return false;
						}
					case EquipmentTypes.DepthCharge:
						switch (EquipmentID)
						{
							case 346:       // 二式12cm迫撃砲改
							case 347:       // 二式12cm迫撃砲改 集中配備
								return false;
							default:
								return true;
						}
					default:
						return false;
				}
			}
		}

		public int ID => EquipmentID;

		public override string ToString() => $"[{EquipmentID}] {Name}";

	}

}

using ElectronicObserver.Utility.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectronicObserver.Data
{

	public static class Constants
	{

		#region 艦船・装備

		/// <summary>
		/// 艦船の速力を表す文字列を取得します。
		/// </summary>
		public static string GetSpeed(int value)
		{
			switch (value)
			{
				case 0:
					return "陸上";
				case 5:
					return "低速";
				case 10:
					return "高速";
				case 15:
					return "高速+";
				case 20:
					return "最速";
				default:
					return "不明";
			}
		}

		/// <summary>
		/// 射程を表す文字列を取得します。
		/// </summary>
		public static string GetRange(int value)
		{
			switch (value)
			{
				case 0:
					return "無";
				case 1:
					return "短";
				case 2:
					return "中";
				case 3:
					return "長";
				case 4:
					return "超長";
				case 5:
					return "超長+";
				default:
					return "不明";
			}
		}

		/// <summary>
		/// 艦船のレアリティを表す文字列を取得します。
		/// </summary>
		public static string GetShipRarity(int value)
		{
			switch (value)
			{
				case 0:
					return "赤";
				case 1:
					return "藍";
				case 2:
					return "青";
				case 3:
					return "水";
				case 4:
					return "銀";
				case 5:
					return "金";
				case 6:
					return "虹";
				case 7:
					return "輝虹";
				case 8:
					return "桜虹";
				default:
					return "不明";
			}
		}

		/// <summary>
		/// 装備のレアリティを表す文字列を取得します。
		/// </summary>
		public static string GetEquipmentRarity(int value)
		{
			switch (value)
			{
				case 0:
					return "コモン";
				case 1:
					return "レア";
				case 2:
					return "ホロ";
				case 3:
					return "Sホロ";
				case 4:
					return "SSホロ";
				case 5:
					return "SSホロ'";
				case 6:
					return "SSホロ+";
				case 7:
					return "SS++";
				default:
					return "不明";
			}
		}

		/// <summary>
		/// 装備のレアリティの画像インデックスを取得します。
		/// </summary>
		public static int GetEquipmentRarityID(int value)
		{
			switch (value)
			{
				case 0:
					return 1;
				case 1:
					return 2;
				case 2:
					return 3;
				case 3:
					return 4;
				case 4:
					return 5;
				case 5:
					return 6;
				case 6:
					return 7;
				case 7:
					return 8;
				default:
					return 0;
			}
		}


		/// <summary>
		/// 艦船のボイス設定フラグを表す文字列を取得します。
		/// </summary>
		public static string GetVoiceFlag(int value)
		{

			switch (value)
			{
				case 0:
					return "-";
				case 1:
					return "放置";
				case 2:
					return "時報";
				case 3:
					return "放置+時報";
				case 4:
					return "特殊放置";
				case 5:
					return "放置+特殊放置";
				case 6:
					return "時報+特殊放置";
				case 7:
					return "放置+時報+特殊放置";
				default:
					return "不明";
			}
		}


		/// <summary>
		/// 艦船の損傷度合いを表す文字列を取得します。
		/// </summary>
		/// <param name="hprate">現在HP/最大HPで表される割合。</param>
		/// <param name="isPractice">演習かどうか。</param>
		/// <param name="isLandBase">陸上基地かどうか。</param>
		/// <param name="isEscaped">退避中かどうか。</param>
		/// <returns></returns>
		public static string GetDamageState(double hprate, bool isPractice = false, bool isLandBase = false, bool isEscaped = false)
		{

			if (isEscaped)
				return "退避";
			else if (hprate <= 0.0)
				return isPractice ? "離脱" : (!isLandBase ? "撃沈" : "破壊");
			else if (hprate <= 0.25)
				return !isLandBase ? "大破" : "損壊";
			else if (hprate <= 0.5)
				return !isLandBase ? "中破" : "損害";
			else if (hprate <= 0.75)
				return !isLandBase ? "小破" : "混乱";
			else if (hprate < 1.0)
				return "健在";
			else
				return "無傷";

		}


		/// <summary>
		/// 基地航空隊の行動指示を表す文字列を取得します。
		/// </summary>
		public static string GetBaseAirCorpsActionKind(int value)
		{
			switch (value)
			{
				case 0:
					return "待機";
				case 1:
					return "出撃";
				case 2:
					return "防空";
				case 3:
					return "退避";
				case 4:
					return "休息";
				default:
					return "不明";
			}
		}


		/// <summary>
		/// 艦種略号を取得します。
		/// </summary>
		public static string GetShipClassClassification(ShipTypes shiptype)
		{
			switch (shiptype)
			{
				case ShipTypes.Escort:
					return "DE";
				case ShipTypes.Destroyer:
					return "DD";
				case ShipTypes.LightCruiser:
					return "CL";
				case ShipTypes.TorpedoCruiser:
					return "CLT";
				case ShipTypes.HeavyCruiser:
					return "CA";
				case ShipTypes.AviationCruiser:
					return "CAV";
				case ShipTypes.LightAircraftCarrier:
					return "CVL";
				case ShipTypes.Battlecruiser:
					return "BC";    // ? FBB, CC?
				case ShipTypes.Battleship:
					return "BB";
				case ShipTypes.AviationBattleship:
					return "BBV";
				case ShipTypes.AircraftCarrier:
					return "CV";
				case ShipTypes.SuperDreadnoughts:
					return "BB";
				case ShipTypes.Submarine:
					return "SS";
				case ShipTypes.SubmarineAircraftCarrier:
					return "SSV";
				case ShipTypes.Transport:
					return "AP";    // ? AO?
				case ShipTypes.SeaplaneTender:
					return "AV";
				case ShipTypes.AmphibiousAssaultShip:
					return "LHA";
				case ShipTypes.ArmoredAircraftCarrier:
					return "CVB";
				case ShipTypes.RepairShip:
					return "AR";
				case ShipTypes.SubmarineTender:
					return "AS";
				case ShipTypes.TrainingCruiser:
					return "CT";
				case ShipTypes.FleetOiler:
					return "AO";
				default:
					return "IX";
			}
		}


		/// <summary>
		/// 艦型を表す文字列を取得します。(ShipClass)
		/// </summary>
		public static string GetShipClass(int id)
		{
			switch (id)
			{
				case 1: return "綾波型";
				case 2: return "伊勢型";
				case 3: return "加賀型";
				case 4: return "球磨型";
				case 5: return "暁型";
				case 6: return "金剛型";
				case 7: return "古鷹型";
				case 8: return "高雄型";
				case 9: return "最上型";
				case 10: return "初春型";
				case 11: return "祥鳳型";
				case 12: return "吹雪型";
				case 13: return "青葉型";
				case 14: return "赤城型";
				case 15: return "千歳型";
				case 16: return "川内型";
				case 17: return "蒼龍型";
				case 18: return "朝潮型";
				case 19: return "長門型";
				case 20: return "長良型";
				case 21: return "天龍型";
				case 22: return "島風型";
				case 23: return "白露型";
				case 24: return "飛鷹型";
				case 25: return "飛龍型";
				case 26: return "扶桑型";
				case 27: return "鳳翔型";
				case 28: return "睦月型";
				case 29: return "妙高型";
				case 30: return "陽炎型";
				case 31: return "利根型";
				case 32: return "龍驤型";
				case 33: return "翔鶴型";
				case 34: return "夕張型";
				case 35: return "海大VI型";
				case 36: return "巡潜乙型改二";
				case 37: return "大和型";
				case 38: return "夕雲型";
				case 39: return "巡潜乙型";
				case 40: return "巡潜3型";
				case 41: return "阿賀野型";
				case 42: return "「霧」";
				case 43: return "大鳳型";
				case 44: return "潜特型(伊400型潜水艦)";
				case 45: return "特種船丙型";
				case 46: return "三式潜航輸送艇";
				case 47: return "Bismarck級";
				case 48: return "Z1型";
				case 49: return "明石型";		//20210703 変更(艦これwikiに合わせた)
				case 50: return "大鯨型";
				case 51: return "龍鳳型";
				case 52: return "大淀型";
				case 53: return "雲龍型";
				case 54: return "秋月型";
				case 55: return "Admiral Hipper級";
				case 56: return "香取型";
				case 57: return "UボートIXC型";
				case 58: return "V.Veneto級";
				case 59: return "秋津洲型";
				case 60: return "改風早型";
				case 61: return "Maestrale級";
				case 62: return "瑞穂型";
				case 63: return "Graf Zeppelin級";
				case 64: return "Zara級";
				case 65: return "Iowa級";
				case 66: return "神風型";
				case 67: return "Queen Elizabeth級";
				case 68: return "Aquila級";
				case 69: return "Lexington級";
				case 70: return "C.Teste級";
				case 71: return "巡潜甲型改二";
				case 72: return "神威型";
				case 73: return "Гангут級";
				case 74: return "占守型";
				case 75: return "春日丸級";
				case 76: return "大鷹型";
				case 77: return "択捉型";
				case 78: return "Ark Royal級";
				case 79: return "Richelieu級";
				case 80: return "Guglielmo Marconi級";
				case 81: return "Ташкент級";
				case 82: return "J級";
				case 83: return "Casablanca級";
				case 84: return "Essex級";
				case 85: return "日振型";
				case 86: return "呂号";			// 20210703 変更
				case 87: return "John C.Butler級";
				case 88: return "Nelson級";
				case 89: return "Gotland級";
				case 90: return "日進型";
				case 91: return "Fletcher級";
				case 92: return "L.d.S.D.d.Abruzzi級";
				case 93: return "Colorado級";
				case 94: return "御蔵型";
				case 95: return "Northampton級";
				case 96: return "Perth級";
				case 97: return "陸軍特種船(R1)";
				case 98: return "De Ruyter級";
				case 99: return "Atlanta級";
				case 100: return "迅鯨型";
				case 101: return "松型";
				case 102: return "South Dakota級";
				case 103: return "巡潜丙型";
				case 104: return "丁型";		// 20210703 変更
				case 105: return "Yorktown級";
				case 106: return "St. Louis級";
				case 107: return "North Carolina級";
				case 108: return "Town級";
				case 109: return "潜高型";
				case 110: return "Brooklyn級";
				case 111: return "宗谷型";		//宗谷のコンバート改装先の2つも同じIDなので便宜上の命名
				case 112: return "Illustrious級";
				case 113: return "Conte di Cavour級";
				case 114: return "Gato級";
				case 115: return "特2TL型";
				case 116: return "Independence級";
				case 117: return "鵜来型";
				case 118: return "Ranger級";
				case 119: return "特種船M丙型";
				case 120: return "二等輸送艦";
				case 121: return "New Orleans級";
				case 122: return "Salmon級";
				case 123: return "改敷島型";
				case 124: return "Marcello級";
				case 125: return "Nevada級";
				case 126: return "改氷川丸級";
				case 127: return "巡潜乙型改一";
				case 128: return "La Galissonnière級";
				case 129: return "Mogador級";
				case 130: return "大泊型";
				case 131: return "Киров級";
				case 132: return "特1TL型";
				case 133: return "Norge級";
				case 134: return "Courageous級";
				case 135: return "Glorious級";
				case 136: return "野埼型";
				case 137: return "Thonburi級";
				case 138: return "Algérie級";
				case 139: return "Aigle級";
				case 140: return "Visby級";
				case 141: return "Béarn級";
				default: 
					return "不明";
			}
		}

		/// <summary>
		/// 国籍を表す文字列を取得します。(ShipNationality)
		/// </summary>
		public static string GetShipNationality(int id)
		{
			switch (id)
			{
				case 1: return "米";
				case 2: return "英";
				case 3: return "伊";
				case 4: return "独";
				case 5: return "仏";
				case 6: return "露";
				case 7: return "豪";
				case 8: return "蘭";
				case 9: return "瑞";
				case 10: return "中";
				case 11: return "亜";
				case 12: return "諾";
				case 13: return "泰";
				default: return "日";
			}
		}

		/// <summary>
		/// 装備アイコンの文字列を取得します。
		/// </summary>
		public static string GetIconName(int id)
		{
			switch (id)
			{
				case 1: return "小口径主砲";
				case 2: return "中口径主砲";
				case 3: return "大口径主砲";
				case 4: return "副砲";
				case 5: return "魚雷";
				case 6: return "艦上戦闘機";
				case 7: return "艦上爆撃機";
				case 8: return "艦上攻撃機";
				case 9: return "艦上偵察機";
				case 10: return "水上偵察機";
				case 11: return "電波探信儀";
				case 12: return "対空強化弾";
				case 13: return "徹甲弾";
				case 14: return "ダメコン";
				case 15: return "機銃";
				case 16: return "高角砲";
				case 17: return "爆雷投射機";
				case 18: return "ソナー";
				case 19: return "機関部強化";
				case 20: return "上陸用舟艇";
				case 21: return "回転翼機";
				case 22: return "対潜哨戒機";
				case 23: return "追加装甲";
				case 24: return "探照灯";
				case 25: return "簡易輸送部材";
				case 26: return "艦艇修理施設";
				case 27: return "照明弾";
				case 28: return "司令部施設";
				case 29: return "航空要員";
				case 30: return "高射装置";
				case 31: return "対地装備";
				case 32: return "水上艦要員";
				case 33: return "大型飛行艇";
				case 34: return "戦闘食料";
				case 35: return "洋上補給";
				case 36: return "特型内火艇";
				case 37: return "陸上攻撃機";
				case 38: return "局地戦闘機";
				case 39: return "噴式戦闘爆撃機(噴式景雲改)";
				case 40: return "噴式戦闘爆撃機(橘花改)";
				case 41: return "輸送機材";
				case 42: return "潜水艦装備";
				case 43: return "水上戦闘機";
				case 44: return "陸軍戦闘機";
				case 45: return "夜間戦闘機";
				case 46: return "夜間攻撃機";
				case 47: return "陸上対潜哨戒機";
				case 48: return "陸上攻撃機(襲撃機)";
				case 49: return "大型陸上機";
				case 50: return "夜間偵察機";
				case 51: return "夜間水上爆撃機";
				case 52: return "陸戦部隊";
				//case 53: return "未実装";
				case 54: return "艦載発煙装置";
				case 55: return "阻塞気球";
				case 56: return "噴式局地戦闘機";
				case 57: return "局地戦闘機(試製震電)";
				case 58: return "夜間爆撃機";
				case 59: return "全翼戦闘爆撃機";
				default: return "不明";  
			}
		}

		/// <summary>
		/// 改修用のアイテム名を取得します。
		/// </summary>
		public static string GetImprovementItemName(int itemId)
		{
			switch (itemId)
			{
				case 57:
					return "勲章";
				case 58:
					return "改装設計図";
				case 63:
					return "司令部要員";
				case 64:
					return "補強増設";
				case 65:
					return "試製甲板カタパルト";
				case 66:
					return "戦闘糧食";
				case 67:
					return "洋上補給";
				case 70:
					return "熟練搭乗員";
				case 71:
					return "ネ式エンジン";
				case 74:
					return "新型航空機設計図";
				case 75:
					return "新型砲熕兵装資材";
				case 76:
					return "戦闘糧食(特別なおにぎり)";
				case 77:
					return "新型航空兵装資材";
				case 78:
					return "戦闘詳報";
				case 91:
					return "緊急修理資材";
				case 92:
					return "新型噴進装備開発資材";
				case 94:
					return "新型兵装資材";
				case 95:
					return "潜水艦補給物資";
				case 100:
					return "海外艦最新技術";
				case 101:
					return "夜間熟練搭乗員";
				case 102:
					return "航空特別増加食";
				case 103:
					return "工廠拡張キー";
				case 104:
					return "工廠資源";
				case 1000:
					return "(★6)熟練搭乗員";
				case 1001:
					return "(★7)熟練搭乗員";
				case 1002:
					return "(★8)熟練搭乗員";
				case 1003:
					return "(★9)熟練搭乗員";
				case 1004:
					return "(★6～)熟練搭乗員";
				case 1005:
					return "(★7～)熟練搭乗員";
				case 1006:
					return "(★8～)熟練搭乗員";
				case 1007:
					return "(★9～)熟練搭乗員";
				case 1010:
					return "(★6)新型砲熕兵装資材";
				case 1011:
					return "(★7)新型砲熕兵装資材";
				case 1012:
					return "(★8)新型砲熕兵装資材";
				case 1013:
					return "(★9)新型砲熕兵装資材";
				case 1014:
					return "(★6～)新型砲熕兵装資材";
				case 1015:
					return "(★7～)新型砲熕兵装資材";
				case 1016:
					return "(★8～)新型砲熕兵装資材";
				case 1017:
					return "(★9～)新型砲熕兵装資材";
				case 1020:
					return "(★6)新型航空兵装資材";
				case 1021:
					return "(★7)新型航空兵装資材";
				case 1022:
					return "(★8)新型航空兵装資材";
				case 1023:
					return "(★9)新型航空兵装資材";
				case 1024:
					return "(★6～)新型航空兵装資材";
				case 1025:
					return "(★7～)新型航空兵装資材";
				case 1026:
					return "(★8～)新型航空兵装資材";
				case 1027:
					return "(★9～)新型航空兵装資材";
				case 1030:
					return "(★6)新型兵装資材";
				case 1031:
					return "(★7)新型兵装資材";
				case 1032:
					return "(★8)新型兵装資材";
				case 1033:
					return "(★9)新型兵装資材";
				case 1034:
					return "(★6～)新型兵装資材";
				case 1035:
					return "(★7～)新型兵装資材";
				case 1036:
					return "(★8～)新型兵装資材";
				case 1037:
					return "(★9～)新型兵装資材";
				case 1040:
					return "(★6)海外艦最新技術";
				case 1041:
					return "(★7)海外艦最新技術";
				case 1042:
					return "(★8)海外艦最新技術";
				case 1043:
					return "(★9)海外艦最新技術";
				case 1044:
					return "(★6～)海外艦最新技術";
				case 1045:
					return "(★7～)海外艦最新技術";
				case 1046:
					return "(★8～)海外艦最新技術";
				case 1047:
					return "(★9～)海外艦最新技術";
				case 1050:
					return "(★6)緊急修理資材";
				case 1051:
					return "(★7)緊急修理資材";
				case 1052:
					return "(★8)緊急修理資材";
				case 1053:
					return "(★9)緊急修理資材";
				case 1054:
					return "(★6～)緊急修理資材";
				case 1055:
					return "(★7～)緊急修理資材";
				case 1056:
					return "(★8～)緊急修理資材";
				case 1057:
					return "(★9～)緊急修理資材";
				case 1060:
					return "(★6)工廠資源";
				case 1061:
					return "(★7)工廠資源";
				case 1062:
					return "(★8)工廠資源";
				case 1063:
					return "(★9)工廠資源";
				case 1064:
					return "(★6～)工廠資源";
				case 1065:
					return "(★7～)工廠資源";
				case 1066:
					return "(★8～)工廠資源";
				case 1067:
					return "(★9～)工廠資源";
				case 1070:
					return "(★6)高速建造材";
				case 1071:
					return "(★7)高速建造材";
				case 1072:
					return "(★8)高速建造材";
				case 1073:
					return "(★9)高速建造材";
				case 1074:
					return "(★6～)高速建造材";
				case 1075:
					return "(★7～)高速建造材";
				case 1076:
					return "(★8～)高速建造材";
				case 1077:
					return "(★9～)高速建造材";
				case 1080:
					return "(★6)新型噴進装備開発資材";
				case 1081:
					return "(★7)新型噴進装備開発資材";
				case 1082:
					return "(★8)新型噴進装備開発資材";
				case 1083:
					return "(★9)新型噴進装備開発資材";
				case 1084:
					return "(★6～)新型噴進装備開発資材";
				case 1085:
					return "(★7～)新型噴進装備開発資材";
				case 1086:
					return "(★8～)新型噴進装備開発資材";
				case 1087:
					return "(★9～)新型噴進装備開発資材";
				case 1090:
					return "(★6)戦闘糧食";
				case 1091:
					return "(★7)戦闘糧食";
				case 1092:
					return "(★8)戦闘糧食";
				case 1093:
					return "(★9)戦闘糧食";
				case 1094:
					return "(★6～)戦闘糧食";
				case 1095:
					return "(★7～)戦闘糧食";
				case 1096:
					return "(★8～)戦闘糧食";
				case 1097:
					return "(★9～)戦闘糧食";
				case 1100:
					return "(★6)戦闘糧食(特別なおにぎり)";
				case 1101:
					return "(★7)戦闘糧食(特別なおにぎり)";
				case 1102:
					return "(★8)戦闘糧食(特別なおにぎり)";
				case 1103:
					return "(★9)戦闘糧食(特別なおにぎり)";
				case 1104:
					return "(★6～)戦闘糧食(特別なおにぎり)";
				case 1105:
					return "(★7～)戦闘糧食(特別なおにぎり)";
				case 1106:
					return "(★8～)戦闘糧食(特別なおにぎり)";
				case 1107:
					return "(★9～)戦闘糧食(特別なおにぎり)";
				case 1110:
					return "(★6)秋刀魚の缶詰";
				case 1111:
					return "(★7)秋刀魚の缶詰";
				case 1112:
					return "(★8)秋刀魚の缶詰";
				case 1113:
					return "(★9)秋刀魚の缶詰";
				case 1114:
					return "(★6～)秋刀魚の缶詰";
				case 1115:
					return "(★7～)秋刀魚の缶詰";
				case 1116:
					return "(★8～)秋刀魚の缶詰";
				case 1117:
					return "(★9～)秋刀魚の缶詰";
				default:
					return "不明";
			}
		}

		#endregion

		#region 出撃

		/// <summary>
		/// マップ上のセルでのイベントを表す文字列を取得します。
		/// </summary>
		public static string GetMapEventID(int value)
		{

			switch (value)
			{

				case 0:
					return "初期位置";
				case 1:
					return "イベントなし";
				case 2:
					return "資源";
				case 3:
					return "渦潮";
				case 4:
					return "通常戦闘";
				case 5:
					return "ボス戦闘";
				case 6:
					return "気のせいだった";
				case 7:
					return "航空戦";
				case 8:
					return "船団護衛成功";
				case 9:
					return "揚陸地点";
				case 10:
					return "泊地";
				default:
					return "不明";
			}
		}

		/// <summary>
		/// マップ上のセルでのイベント種別を表す文字列を取得します。
		/// </summary>
		public static string GetMapEventKind(int value)
		{

			switch (value)
			{
				case 0:
					return "非戦闘";
				case 1:
					return "昼夜戦";
				case 2:
					return "夜戦";
				case 3:
					return "夜昼戦";       // 対通常?
				case 4:
					return "航空戦";
				case 5:
					return "敵連合";
				case 6:
					return "空襲戦";
				case 7:
					return "夜昼戦";       // 対連合
				case 8:
					return "レーダー";
				default:
					return "不明";
			}
		}


		/// <summary>
		/// 海域難易度を表す文字列を取得します。
		/// </summary>
		public static string GetDifficulty(int value)
		{

			switch (value)
			{
				case -1:
					return "なし";
				case 0:
					return "未選択";
				case 1:
					return "丁";
				case 2:
					return "丙";
				case 3:
					return "乙";
				case 4:
					return "甲";
				default:
					return "不明";
			}
		}

		/// <summary>
		/// 海域難易度を表す数値を取得します。
		/// </summary>
		public static int GetDifficulty(string value)
		{

			switch (value)
			{
				case "未選択":
					return 0;
				case "丁":
					return 1;
				case "丙":
					return 2;
				case "乙":
					return 3;
				case "甲":
					return 4;
				default:
					return -1;
			}

		}

		/// <summary>
		/// 空襲被害の状態を表す文字列を取得します。
		/// </summary>
		public static string GetAirRaidDamage(int value)
		{
			switch (value)
			{
				case 1:
					return "資源に損害";
				case 2:
					return "資源・航空隊に損害";
				case 3:
					return "航空隊に損害";
				case 4:
					return "損害なし";
				default:
					return "発生せず";
			}
		}

		/// <summary>
		/// 空襲被害の状態を表す文字列を取得します。(短縮版)
		/// </summary>
		public static string GetAirRaidDamageShort(int value)
		{
			switch (value)
			{
				case 1:
					return "資源損害";
				case 2:
					return "資源・航空";
				case 3:
					return "航空隊損害";
				case 4:
					return "損害なし";
				default:
					return "-";
			}
		}

		public static string GetHeavyAirRaidButtonResult(int value)
		{
			switch (value)
			{
				case 0:
					return "部隊なし";
				case 1:
					return "最大1部隊出撃";
				case 2:
					return "最大2部隊出撃";
				case 3:
					return "最大3部隊出撃";
				default:
					return "-";
			}
		}

		#endregion


		#region 戦闘

		/// <summary>
		/// 陣形を表す文字列を取得します。
		/// </summary>
		public static string GetFormation(int id)
		{
			switch (id)
			{
				case 1:
					return "単縦陣";
				case 2:
					return "複縦陣";
				case 3:
					return "輪形陣";
				case 4:
					return "梯形陣";
				case 5:
					return "単横陣";
				case 6:
					return "警戒陣";
				case 11:
					return "第一警戒航行序列";
				case 12:
					return "第二警戒航行序列";
				case 13:
					return "第三警戒航行序列";
				case 14:
					return "第四警戒航行序列";
				case 20:
					return "不明";
				default:
					return "不明";
			}
		}

		/// <summary>
		/// 陣形を表す数値を取得します。
		/// </summary>
		public static int GetFormation(string value)
		{
			switch (value)
			{
				case "単縦陣":
					return 1;
				case "複縦陣":
					return 2;
				case "輪形陣":
					return 3;
				case "梯形陣":
					return 4;
				case "単横陣":
					return 5;
				case "警戒陣":
					return 6;
				case "第一警戒航行序列":
					return 11;
				case "第二警戒航行序列":
					return 12;
				case "第三警戒航行序列":
					return 13;
				case "第四警戒航行序列":
					return 14;
				default:
					return -1;
			}
		}

		/// <summary>
		/// 陣形を表す文字列(短縮版)を取得します。
		/// </summary>
		public static string GetFormationShort(int id)
		{
			switch (id)
			{
				case 1:
					return "単縦陣";
				case 2:
					return "複縦陣";
				case 3:
					return "輪形陣";
				case 4:
					return "梯形陣";
				case 5:
					return "単横陣";
				case 6:
					return "警戒陣";
				case 11:
					return "第一警戒";
				case 12:
					return "第二警戒";
				case 13:
					return "第三警戒";
				case 14:
					return "第四警戒";
				default:
					return "不明";
			}
		}

		/// <summary>
		/// 交戦形態を表す文字列を取得します。
		/// </summary>
		public static string GetEngagementForm(int id)
		{
			switch (id)
			{
				case 1:
					return "同航戦";
				case 2:
					return "反航戦";
				case 3:
					return "T字有利";
				case 4:
					return "T字不利";
				default:
					return "不明";
			}
		}

		/// <summary>
		/// 索敵結果を表す文字列を取得します。
		/// </summary>
		public static string GetSearchingResult(int id)
		{
			switch (id)
			{
				case 1:
					return "成功";
				case 2:
					return "成功(未帰還有)";
				case 3:
					return "未帰還";
				case 4:
					return "失敗";
				case 5:
					return "成功(非索敵機)";
				case 6:
					return "失敗(非索敵機)";
				default:
					return "不明";
			}
		}

		/// <summary>
		/// 索敵結果を表す文字列(短縮版)を取得します。
		/// </summary>
		public static string GetSearchingResultShort(int id)
		{
			switch (id)
			{
				case 1:
					return "成功";
				case 2:
					return "成功△";
				case 3:
					return "未帰還";
				case 4:
					return "失敗";
				case 5:
					return "成功";
				case 6:
					return "失敗";
				default:
					return "不明";
			}
		}

		/// <summary>
		/// 制空戦の結果を表す文字列を取得します。
		/// </summary>
		public static string GetAirSuperiority(int id)
		{
			switch (id)
			{
				case 0:
					return "航空均衡";
				case 1:
					return "制空権確保";
				case 2:
					return "航空優勢";
				case 3:
					return "航空劣勢";
				case 4:
					return "制空権喪失";
				default:
					return "不明";
			}
		}


		/// <summary>
		/// 昼戦攻撃種別を表す文字列を取得します。
		/// </summary>
		public static string GetDayAttackKind(DayAttackKind id)
		{
			switch (id)
			{
				case DayAttackKind.NormalAttack:
					return "通常攻撃";
				case DayAttackKind.Laser:
					return "レーザー攻撃";
				case DayAttackKind.DoubleShelling:
					return "連続射撃";
				case DayAttackKind.CutinMainSub:
					return "カットイン(主砲/副砲)";
				case DayAttackKind.CutinMainRadar:
					return "カットイン(主砲/電探)";
				case DayAttackKind.CutinMainAP:
					return "カットイン(主砲/徹甲)";
				case DayAttackKind.CutinMainMain:
					return "カットイン(主砲/主砲)";
				case DayAttackKind.CutinAirAttack:
					return "空母カットイン";
				case DayAttackKind.SpecialNelson:
					return "Nelson Touch";
				case DayAttackKind.SpecialNagato:
					return "一斉射かッ…胸が熱いな！";
				case DayAttackKind.SpecialMutsu:
					return "長門、いい？ いくわよ！ 主砲一斉射ッ！";
				case DayAttackKind.SpecialColorado:
					return "Colorado Touch";
				case DayAttackKind.SpecialKongo:
					return "僚艦夜戦突撃";
				case DayAttackKind.SpecialRichelieu:
					return "Richelieuよ！圧倒しなさいっ！";
				case DayAttackKind.SpecialWarspite:
					return "姉妹艦連携砲撃";
				case DayAttackKind.SpecialSubmarineAttack1:
					return "潜水艦隊攻撃";
				case DayAttackKind.SpecialSubmarineAttack2:
					return "潜水艦隊攻撃";
				case DayAttackKind.SpecialSubmarineAttack3:
					return "潜水艦隊攻撃";
				case DayAttackKind.ZuiunMultiAngle:
					return "瑞雲立体攻撃";
				case DayAttackKind.SeaAirMultiAngle:
					return "海空立体攻撃";
				case DayAttackKind.SpecialYamato1:
					return "大和、突撃します！二番艦も続いてください！";
				case DayAttackKind.SpecialYamato2:
					return "第一戦隊、突撃！主砲、全力斉射ッ！";
				case DayAttackKind.Toku4Attack:
					return "特四式内火艇攻撃";
				case DayAttackKind.Shelling:
					return "砲撃";
				case DayAttackKind.AirAttack:
					return "空撃";
				case DayAttackKind.DepthCharge:
					return "爆雷攻撃";
				case DayAttackKind.Torpedo:
					return "雷撃";
				case DayAttackKind.AirDepthCharge:
					return "航空爆雷攻撃";
				case DayAttackKind.CutinFighterBomberAttacker:
					return "空母カットイン(FBA)";
				case DayAttackKind.CutinBomberBomberAttacker:
					return "空母カットイン(BBA)";
				case DayAttackKind.CutinBomberAttacker:
					return "空母カットイン(BA)";
				case DayAttackKind.CutinJetFighterBomberAttacker:
					return "空母カットイン(jFBA)";
				case DayAttackKind.CutinJetFighterJetBomberJetBomber:
					return "空母カットイン(jFjBjB)";
				case DayAttackKind.CutinJetFighterJetBomber:
					return "空母カットイン(jFjB)";
				case DayAttackKind.Rocket:
					return "ロケット砲撃";
				case DayAttackKind.LandingDaihatsu:
					return "揚陸攻撃(大発動艇)";
				case DayAttackKind.LandingTokuDaihatsu:
					return "揚陸攻撃(特大発動艇)";
				case DayAttackKind.LandingDaihatsuTank:
					return "揚陸攻撃(大発戦車)";
				case DayAttackKind.LandingAmphibious:
					return "揚陸攻撃(内火艇)";
				case DayAttackKind.LandingTokuDaihatsuTank:
					return "揚陸攻撃(特大発戦車)";
				default:
					return "不明(" + (int)id + ")";
			}
		}


		/// <summary>
		/// 夜戦攻撃種別を表す文字列を取得します。
		/// </summary>
		public static string GetNightAttackKind(NightAttackKind id)
		{
			switch (id)
			{
				case NightAttackKind.NormalAttack:
					return "通常攻撃";
				case NightAttackKind.DoubleShelling:
					return "連続射撃";
				case NightAttackKind.CutinMainTorpedo:
					return "カットイン(主砲/魚雷)";
				case NightAttackKind.CutinTorpedoTorpedo:
					return "カットイン(魚雷/魚雷/魚雷)";
				case NightAttackKind.CutinMainSub:
					return "カットイン(主砲/主砲/副砲)";
				case NightAttackKind.CutinMainMain:
					return "カットイン(主砲/主砲/主砲)";
				case NightAttackKind.CutinAirAttack:
					return "空母夜襲カットイン";
				case NightAttackKind.CutinTorpedoRadar:
					return "駆逐カットイン(主砲/魚雷/電探) 1Hit";
				case NightAttackKind.CutinTorpedoPicket:
					return "駆逐カットイン(魚雷/見張員/電探) 1Hit";
				case NightAttackKind.CutinTorpedoTorpedoMasterPicket:
					return "駆逐カットイン(魚雷/魚雷/水雷見張員) 1Hit";
				case NightAttackKind.CutinTorpedoDrumMasterPicket:
					return "駆逐カットイン(魚雷/ドラム缶/水雷見張員) 1Hit";
				case NightAttackKind.CutinTorpedoRadar2:
					return "駆逐カットイン(主砲/魚雷/電探) 2Hit";
				case NightAttackKind.CutinTorpedoPicket2:
					return "駆逐カットイン(魚雷/見張員/電探) 2Hit";
				case NightAttackKind.CutinTorpedoTorpedoMasterPicket2:
					return "駆逐カットイン(魚雷/魚雷/水雷見張員) 2Hit";
				case NightAttackKind.CutinTorpedoDrumMasterPicket2:
					return "駆逐カットイン(魚雷/ドラム缶/水雷見張員) 2Hit";
				case NightAttackKind.CutinTorpedoMasterPicketSubmarine:
					return "潜水艦カットイン(電探/魚雷/魚雷)";
				case NightAttackKind.CutinTorpedoTorpedoSubmarine:
					return "潜水艦カットイン(魚雷/魚雷/魚雷)";
				case NightAttackKind.SpecialNelson:
					return "Nelson Touch";
				case NightAttackKind.SpecialNagato:
					return "一斉射かッ…胸が熱いな！";
				case NightAttackKind.SpecialMutsu:
					return "長門、いい？ いくわよ！ 主砲一斉射ッ！";
				case NightAttackKind.SpecialColorado:
					return "Colorado Touch";
				case NightAttackKind.SpecialKongo:
					return "僚艦夜戦突撃";
				case NightAttackKind.SpecialRichelieu:
					return "Richelieuよ！圧倒しなさいっ！";
				case NightAttackKind.SpecialNightZuiun:
					return "夜間瑞雲攻撃";
				case NightAttackKind.SpecialSubmarineAttack1:
					return "潜水艦隊攻撃";
				case NightAttackKind.SpecialSubmarineAttack2:
					return "潜水艦隊攻撃";
				case NightAttackKind.SpecialSubmarineAttack3:
					return "潜水艦隊攻撃";
				case NightAttackKind.SpecialYamato1:
					return "大和、突撃します！二番艦も続いてください！";
				case NightAttackKind.SpecialYamato2:
					return "第一戦隊、突撃！主砲、全力斉射ッ！";
				case NightAttackKind.Toku4Attack:
					return "特四式内火艇攻撃";
				case NightAttackKind.Shelling:
					return "砲撃";
				case NightAttackKind.AirAttack:
					return "空撃";
				case NightAttackKind.DepthCharge:
					return "爆雷攻撃";
				case NightAttackKind.Torpedo:
					return "雷撃";
				case NightAttackKind.AirDepthCharge:
					return "航空爆雷攻撃";
				case NightAttackKind.Rocket:
					return "ロケット砲撃";
				case NightAttackKind.LandingDaihatsu:
					return "揚陸攻撃(大発動艇)";
				case NightAttackKind.LandingTokuDaihatsu:
					return "揚陸攻撃(特大発動艇)";
				case NightAttackKind.LandingDaihatsuTank:
					return "揚陸攻撃(大発戦車)";
				case NightAttackKind.LandingAmphibious:
					return "揚陸攻撃(内火艇)";
				case NightAttackKind.LandingTokuDaihatsuTank:
					return "揚陸攻撃(特大発戦車)";
				case NightAttackKind.CutinNightAirAttackFFA:
					return "夜襲カットイン(戦戦攻)";
				case NightAttackKind.CutinNightAirAttackFA:
					return "夜襲カットイン(戦攻)";
				case NightAttackKind.CutinNightAirAttackFS:
					return "夜襲カットイン(戦彗)";
				case NightAttackKind.CutinNightAirAttackAS:
					return "夜襲カットイン(攻彗)";
				case NightAttackKind.CutinNightAirAttackFB:
					return "夜襲カットイン(戦爆)";
				case NightAttackKind.CutinNightAirAttackAB:
					return "夜襲カットイン(攻爆)";
				case NightAttackKind.CutinNightAirAttackBS:
					return "夜襲カットイン(爆彗)";
				case NightAttackKind.CutinNightAirAttackFOther:
					return "夜襲カットイン(戦他他)";
				case NightAttackKind.NightAirAttack:
					return "夜間航空攻撃";
				case NightAttackKind.NightSwordfish:
					return " Swordfish";
				case NightAttackKind.CutinTorpedoRadar_:
					return "駆逐カットイン(主砲/魚雷/電探)";
				case NightAttackKind.CutinTorpedoPicket_:
					return "駆逐カットイン(魚雷/見張員/電探)";
				case NightAttackKind.CutinTorpedoTorpedoMasterPicket_:
					return "駆逐カットイン(魚雷/魚雷/水雷見張員)";
				case NightAttackKind.CutinTorpedoDrumMasterPicket_:
					return "駆逐カットイン(魚雷/ドラム缶/水雷見張員)";
				case NightAttackKind.SpecialNightZuiunRader:
					return "夜間瑞雲攻撃(瑞雲/電探)";
				case NightAttackKind.SpecialNightZuiun2:
					return "夜間瑞雲攻撃(瑞雲2)";
				case NightAttackKind.SpecialNightZuiun2Rader:
					return "夜間瑞雲攻撃(瑞雲2/電探)";
				case NightAttackKind.Nothing:
					return "攻撃不能";

				default:
					return "不明(" + (int)id + ")";
			}
		}


		/// <summary>
		/// 対空カットイン種別を表す文字列を取得します。
		/// </summary>
		public static string GetAACutinKind(int id)
		{
			switch (id)
			{
				case 0:
					return "なし";
				case 1:
					return "高角砲×2／電探 <秋月型>";
				case 2:
					return "高角砲／電探 <秋月型・吹雪改三護> ";
				case 3:
					return "高角砲×2 <秋月型>";
				case 4:
					return "大口径主砲／三式弾／対空電探／高射装置";
				case 5:
					return "特殊高角砲×2／対空電探";
				case 6:
					return "大口径主砲／三式弾／高射装置";
				case 7:
					return "高角砲／高射装置／対空電探";
				case 8:
					return "特殊高角砲／対空電探";
				case 9:
					return "高角砲／高射装置";
				case 10:
					return "高角砲／特殊機銃／対空電探 <摩耶改二・飛龍改三・北上改三>";
				case 11:
					return "高角砲／特殊機銃 <摩耶改二・飛龍改三>";
				case 12:
					return "特殊機銃／対空機銃(対空3以上)／対空電探";
				case 13:
					return "特殊高角砲／特殊機銃／対空電探";
				case 14:
					return "高角砲／対空機銃／対空電探 <五十鈴改二・北上改三>";
				case 15:
					return "高角砲／対空機銃 <五十鈴改二・時雨改三・吹雪改三>";
				case 16:
					return "高角砲／対空機銃／対空電探 <霞改二乙・夕張改二・時雨改三・吹雪改三>";
				case 17:
					return "高角砲／対空機銃 <霞改二乙・稲木改二>";
				case 18:
					return "特殊機銃 <皐月改二・稲木改二>";
				case 19:
					return "高角砲(対空7以下)／特殊機銃 <鬼怒改二>";
				case 20:
					return "特殊機銃 <鬼怒改二>";
				case 21:
					return "高角砲／対空電探 <由良改二・時雨改三・吹雪改三/護・北上改三>";
				case 22:
					return "特殊機銃 <文月改二>";
				case 23:
					return "対空機銃(対空3～8) <UIT-25・伊504>";
				case 24:
					return "高角砲／対空機銃(対空3～8) <天龍型改二・時雨改三・吹雪改三>";
				case 25:
					return "噴進砲改二／対空電探／三式弾 <伊勢型改/改二>";
				case 26:
					return "高角砲改＋増設機銃／対空電探 <大和型改二>";
				case 27:
					return "10㎝連装高角砲(砲架) or 8cm高角砲改＋増設機銃 or 10cm連装高角砲改＋増設機銃／噴進砲改二／対空電探 <大淀改・飛龍改三>";
				case 28:
					return "噴進砲改二／対空電探 <伊勢型改/改二・武蔵改/改二>";
				case 29:
					return "高角砲／対空電探 <磯風乙改・浜風乙改>";
				case 30:
					return "高角砲×3 <天龍改二・Gotland改/andra>";
				case 31:
					return "高角砲×2 <天龍改二・稲木改二>";
				case 32:
					return "20連装ロケラン×2 or 20連装ロケラン／ポンポン砲 or FCRtype284／ポンポン砲 <英国艦・金剛型改二/丙>";
				case 33:
					return "高角砲／対空機銃(対空4以上) <Gotland改/andra>";
				case 34:
					return "Fletcher砲改+GFCS×2 <Fletcher級・吹雪改三護>";
				case 35:
					return "Fletcher砲改+GFCS／Fletcher砲(改) <Fletcher級・吹雪改三護>";
				case 36:
					return "Fletcher砲(改)×2／GFCS電探 <Fletcher級・吹雪改三護>";
				case 37:
					return "Fletcher砲(改)×2 <Fletcher級>";
				case 38:
					return "GFCS+Atlanta砲×2 <Atlanta>";
				case 39:
					return "GFCS+Atlanta砲／Atlanta砲 <Atlanta>";
				case 40:
					return "(GFCS+)Atlanta砲×2／GFCS電探 <Atlanta>";
				case 41:
					return "(GFCS+)Atlanta砲×2 <Atlanta>";
				case 42:
					return "連装高角砲群 集中配備×2／測距儀電探／対空機銃(対空6以上) <大和型改二>";
				case 43:
					return "連装高角砲群 集中配備×2／測距儀電探 <大和型改二>";
				case 44:
					return "連装高角砲群 集中配備／測距儀電探／対空機銃(対空6以上) <大和型改二>";
				case 45:
					return "連装高角砲群 集中配備／測距儀電探 <大和型改二>";
				case 46:
					return "35.6cm連装砲改四 or 35.6cm連装砲改三(ダズル迷彩仕様)／特殊機銃／対空電探 <榛名改二乙>";
				case 47:
					return "12.7cm連装砲C型改三H／12.7cm連装砲C型改三H or 25mm対空機銃増備 or 対空電探(対空4以上) <白露改二・村雨改二・春雨改二・時雨改二/改三>";
				case 48:
					return "10cm連装高角砲改＋高射装置改×2／対空電探(対空4以上) <秋月型改/改二・吹雪改三護>";
				case 49:
					return "特殊高角砲×2／対空電探(対空4以上) <吹雪改二/改三/護・白雪改二・初雪改二・藤波改二・浜波改二・早波改二・玉波改二・涼波改二/補・北上改三>";
				case 50:
					return "10cm連装高角砲改(＋高射装置改)×2／対空電探(対空4以上)／94式高射装置 <吹雪改二/改三/護・白雪改二・初雪改二・藤波改二・浜波改二・早波改二・玉波改二・涼波改二/補・秋月型>";
				case 51:
					return "10cm連装高角砲改(＋高射装置改)／対空電探(対空4以上)／対空機銃(対空5以上) <吹雪改二/改三/護・白雪改二・初雪改二・藤波改二・浜波改二・早波改二・玉波改二・涼波改二/補>";
				case 52:
					return "10cm連装高角砲改×2／94式高射装置 <吹雪改二/改三/護・白雪改二・初雪改二・藤波改二・浜波改二・早波改二・玉波改二・涼波改二/補>";
				case 53:
					return "特殊高角砲(対空9以上)／対空電探(対空4以上) <飛龍改三・北上改三>";
				default:
					return "不明(" + id + ")";
			}
		}

		/// <summary>
		/// 勝利ランクを表すIDを取得します。
		/// </summary>
		public static int GetWinRank(string rank)
		{
			switch (rank.ToUpper())
			{
				case "E":
					return 1;
				case "D":
					return 2;
				case "C":
					return 3;
				case "B":
					return 4;
				case "A":
					return 5;
				case "S":
					return 6;
				case "SS":
					return 7;
				default:
					return 0;
			}
		}

		/// <summary>
		/// 勝利ランクを表す文字列を取得します。
		/// </summary>
		public static string GetWinRank(int rank)
		{
			switch (rank)
			{
				case 1:
					return "E";
				case 2:
					return "D";
				case 3:
					return "C";
				case 4:
					return "B";
				case 5:
					return "A";
				case 6:
					return "S";
				case 7:
					return "SS";
				default:
					return "不明";
			}
		}

		#endregion


		#region その他

		/// <summary>
		/// 資源の名前を取得します。
		/// </summary>
		/// <param name="materialID">資源のID。</param>
		/// <returns>資源の名前。</returns>
		public static string GetMaterialName(int materialID)
		{

			switch (materialID)
			{
				case 1:
					return "燃料";
				case 2:
					return "弾薬";
				case 3:
					return "鋼材";
				case 4:
					return "ボーキサイト";
				case 5:
					return "高速建造材";
				case 6:
					return "高速修復材";
				case 7:
					return "開発資材";
				case 8:
					return "改修資材";
				default:
					return "不明";
			}
		}


		/// <summary>
		/// 階級を表す文字列を取得します。
		/// </summary>
		public static string GetAdmiralRank(int id)
		{
			switch (id)
			{
				case 1:
					return "元帥";
				case 2:
					return "大将";
				case 3:
					return "中将";
				case 4:
					return "少将";
				case 5:
					return "大佐";
				case 6:
					return "中佐";
				case 7:
					return "新米中佐";
				case 8:
					return "少佐";
				case 9:
					return "中堅少佐";
				case 10:
					return "新米少佐";
				default:
					return "提督";
			}
		}


		/// <summary>
		/// 任務の発生タイプを表す文字列を取得します。
		/// </summary>
		public static string GetQuestType(int id)
		{
			switch (id)
			{
				case 1:     //デイリー
					return "日";
				case 2:     //ウィークリー
					return "週";
				case 3:     //マンスリー
					return "月";
				case 4:     //単発
					return "単";
				case 5:     //その他(輸送5/空母3)
					return "他";

					// 以下、厳密には LabelType だが面倒なので
				case 101:
					return "1";
				case 102:
					return "2";
				case 103:
					return "3";
				case 104:
					return "4";
				case 105:
					return "5";
				case 106:
					return "6";
				case 107:
					return "7";
				case 108:
					return "8";
				case 109:
					return "9";
				case 110:
					return "10";
				case 111:
					return "11";
				case 112:
					return "12";

				default:
					return "?";
			}

		}


		/// <summary>
		/// 任務のカテゴリを表す文字列を取得します。
		/// </summary>
		public static string GetQuestCategory(int id)
		{
			switch (id)
			{
				case 1:
					return "編成";
				case 2:
				case 8:
				case 9:
				case 10:
					return "出撃";
				case 3:
					return "演習";
				case 4:
					return "遠征";
				case 5:
					return "補給";        //入渠も含むが、文字数の関係
				case 6:
				case 11:
					return "工廠";
				case 7:
					return "改装";
				case 12:
					return "他";
				default:
					return "不明";
			}
		}


		/// <summary>
		/// 遠征の結果を表す文字列を取得します。
		/// </summary>
		public static string GetExpeditionResult(int value)
		{
			switch (value)
			{
				case 0:
					return "失敗";
				case 1:
					return "成功";
				case 2:
					return "大成功";
				default:
					return "不明";
			}
		}


		/// <summary>
		/// 連合艦隊の編成名を表す文字列を取得します。
		/// </summary>
		public static string GetCombinedFleet(int value)
		{
			switch (value)
			{
				case 0:
					return "通常艦隊";
				case 1:
					return "機動部隊";
				case 2:
					return "水上部隊";
				case 3:
					return "輸送部隊";
				default:
					return "不明";
			}
		}
		#endregion

	}

}

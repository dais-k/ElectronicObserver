using ElectronicObserver.Observer;
using ElectronicObserver.Utility.Mathematics;
using ElectronicObserver.Utility.Storage;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ElectronicObserver.Data.Quest
{

	/// <summary>
	/// 任務の進捗を管理します。
	/// </summary>
	[DataContract(Name = "QuestProgress")]
	[KnownType(typeof(ProgressData))]
	[KnownType(typeof(ProgressAGo))]
	[KnownType(typeof(ProgressBattle))]
	[KnownType(typeof(ProgressMultiBattle))]
	[KnownType(typeof(ProgressSpecialBattle))]
	[KnownType(typeof(ProgressConstruction))]
	[KnownType(typeof(ProgressDestruction))]
	[KnownType(typeof(ProgressDevelopment))]
	[KnownType(typeof(ProgressDiscard))]
	[KnownType(typeof(ProgressMultiDiscard))]
	[KnownType(typeof(ProgressDocking))]
	[KnownType(typeof(ProgressExpedition))]
	[KnownType(typeof(ProgressMultiExpedition))]
	[KnownType(typeof(ProgressImprovement))]
	[KnownType(typeof(ProgressModernization))]
	[KnownType(typeof(ProgressPractice))]
	[KnownType(typeof(ProgressSlaughter))]
	[KnownType(typeof(ProgressSupply))]
	public sealed class QuestProgressManager : DataStorage
	{


		public const string DefaultFilePath = @"Settings\QuestProgress.xml";


		[IgnoreDataMember]
		public IDDictionary<ProgressData> Progresses { get; private set; }

		[DataMember]
		private List<ProgressData> SerializedProgresses
		{
			get
			{
				return Progresses.Values.ToList();
			}
			set
			{
				Progresses = new IDDictionary<ProgressData>(value);
			}
		}

		[DataMember]
		public DateTime LastUpdateTime { get; set; }

		/*
		[DataMember]
		private string LastUpdateTimeSerializer {
			get { return DateTimeHelper.TimeToCSVString( LastUpdateTime ); }
			set { LastUpdateTime = DateTimeHelper.CSVStringToTime( value ); }
		}
		*/

		[IgnoreDataMember]
		private DateTime _prevTime;


		public QuestProgressManager()
		{
			Initialize();
		}


		public override void Initialize()
		{
			Progresses = new IDDictionary<ProgressData>();
			LastUpdateTime = DateTime.Now;

			RemoveEvents();     //二重登録防止


			var ao = APIObserver.Instance;

			ao.APIList["api_get_member/questlist"].ResponseReceived += QuestUpdated;

			ao.APIList["api_req_map/start"].ResponseReceived += StartSortie;

			ao.APIList["api_req_map/next"].ResponseReceived += NextSortie;

			ao.APIList["api_req_sortie/battleresult"].ResponseReceived += BattleFinished;
			ao.APIList["api_req_combined_battle/battleresult"].ResponseReceived += BattleFinished;

			ao.APIList["api_req_practice/battle_result"].ResponseReceived += PracticeFinished;

			ao.APIList["api_req_mission/result"].ResponseReceived += ExpeditionCompleted;

			ao.APIList["api_req_nyukyo/start"].RequestReceived += StartRepair;

			ao.APIList["api_req_hokyu/charge"].ResponseReceived += Supplied;

			ao.APIList["api_req_kousyou/createitem"].ResponseReceived += EquipmentDeveloped;

			ao.APIList["api_req_kousyou/createship"].RequestReceived += ShipConstructed;

			ao.APIList["api_req_kousyou/destroyship"].RequestReceived += ShipDestructed;

			// 装備廃棄はイベント前に装備データが削除されてしまうので destroyitem2 から直接呼ばれる

			ao.APIList["api_req_kousyou/remodel_slot"].ResponseReceived += EquipmentRemodeled;

			ao.APIList["api_req_kaisou/powerup"].ResponseReceived += Modernized;

			ao.APIList["api_port/port"].ResponseReceived += TimerSave;


			_prevTime = DateTime.Now;
		}

		public void RemoveEvents()
		{

			var ao = APIObserver.Instance;

			ao.APIList["api_get_member/questlist"].ResponseReceived -= QuestUpdated;

			ao.APIList["api_req_map/start"].ResponseReceived -= StartSortie;

			ao.APIList["api_req_map/next"].ResponseReceived -= NextSortie;

			ao.APIList["api_req_sortie/battleresult"].ResponseReceived -= BattleFinished;
			ao.APIList["api_req_combined_battle/battleresult"].ResponseReceived -= BattleFinished;

			ao.APIList["api_req_practice/battle_result"].ResponseReceived -= PracticeFinished;

			ao.APIList["api_req_mission/result"].ResponseReceived -= ExpeditionCompleted;

			ao.APIList["api_req_nyukyo/start"].RequestReceived -= StartRepair;

			ao.APIList["api_req_hokyu/charge"].ResponseReceived -= Supplied;

			ao.APIList["api_req_kousyou/createitem"].ResponseReceived -= EquipmentDeveloped;

			ao.APIList["api_req_kousyou/createship"].RequestReceived -= ShipConstructed;

			ao.APIList["api_req_kousyou/destroyship"].ResponseReceived -= ShipDestructed;

			// 装備廃棄は(ry

			ao.APIList["api_req_kousyou/remodel_slot"].ResponseReceived -= EquipmentRemodeled;

			ao.APIList["api_req_kaisou/powerup"].ResponseReceived -= Modernized;

			ao.APIList["api_port/port"].ResponseReceived -= TimerSave;

		}

		public ProgressData this[int key] => Progresses[key];



		void TimerSave(string apiname, dynamic data)
		{

			bool iscleared;

			switch (Utility.Configuration.Config.FormQuest.ProgressAutoSaving)
			{
				case 0:
				default:
					iscleared = false;
					break;
				case 1:
					iscleared = DateTimeHelper.IsCrossedHour(_prevTime);
					break;
				case 2:
					iscleared = DateTimeHelper.IsCrossedDay(_prevTime, 0, 0, 0);
					break;
				case 3:
					iscleared = true;
					break;
			}


			if (iscleared)
			{
				_prevTime = DateTime.Now;

				Save();
				Utility.Logger.Add(1, "任務進捗のオートセーブを行いました。");
			}

		}


		void QuestUpdated(string apiname, dynamic data)
		{


			var quests = KCDatabase.Instance.Quest;

			//消えている・達成済みの任務の進捗情報を削除
			if (quests.IsLoadCompleted)
				Progresses.RemoveAll(q => !quests.Quests.ContainsKey(q.QuestID) || quests[q.QuestID].State == 3);


			foreach (var q in quests.Quests.Values)
			{

				//達成済みはスキップ
				if (q.State == 3) continue;

				// 進捗情報の生成
				if (!Progresses.ContainsKey(q.QuestID))
				{

					#region 地 獄 の 任 務 I D べ た 書 き 祭 り

					switch (q.QuestID)
					{
						//============================ 200～299 ============================
						case 201:   //|201|敵艦隊を撃破せよ！|勝利1
							Progresses.Add(new ProgressBattle(q, 1, "B", null, false));
							break;
						case 216:   //|216|敵艦隊主力を撃滅せよ！|戦闘1
							Progresses.Add(new ProgressBattle(q, 1, "E", null, false));
							break;
						case 210:   //|210|敵艦隊を10回邀撃せよ！|戦闘10
							Progresses.Add(new ProgressBattle(q, 10, "E", null, false));
							break;
						case 211:   //|211|敵空母を3隻撃沈せよ！|空母3
							Progresses.Add(new ProgressSlaughter(q, 3, new[] { 7, 11 }));
							break;
						case 212:   //|212|敵輸送船団を叩け！|輸送5
							Progresses.Add(new ProgressSlaughter(q, 5, new[] { 15 }));
							break;
						case 213:   //|213|海上通商破壊作戦|輸送20
							Progresses.Add(new ProgressSlaughter(q, 20, new[] { 15 }));
							break;
						case 214:   //|214|あ号作戦|出撃36/S勝利6/ボス24/ボス勝利12
							Progresses.Add(new ProgressAGo(q));
							break;
						case 218:   //|218|敵補給艦を3隻撃沈せよ！|輸送3
							Progresses.Add(new ProgressSlaughter(q, 3, new[] { 15 }));
							break;
						case 220:   //|220|い号作戦|空母20
							Progresses.Add(new ProgressSlaughter(q, 20, new[] { 7, 11 }));
							break;
						case 226:   //|226|南西諸島海域の制海権を握れ！|2-(1~5)ボス勝利5
							Progresses.Add(new ProgressBattle(q, 5, "B", new[] { 21, 22, 23, 24, 25 }, true));
							break;
						case 221:   //|221|ろ号作戦|輸送50
							Progresses.Add(new ProgressSlaughter(q, 50, new[] { 15 }));
							break;
						case 228:   //|228|海上護衛戦|潜水15
							Progresses.Add(new ProgressSlaughter(q, 15, new[] { 13 }));
							break;
						case 229:   //|229|敵東方艦隊を撃滅せよ！|4-(1~5)ボス勝利12
							Progresses.Add(new ProgressBattle(q, 12, "B", new[] { 41, 42, 43, 44, 45 }, true));
							break;
						case 230:   //|230|敵潜水艦を制圧せよ！|潜水6
							Progresses.Add(new ProgressSlaughter(q, 6, new[] { 13 }));
							break;
						case 234:   //|234|週|バレンタイン2026特別限定任務|1-3・1-4・2-1ボスS勝利各1|要 大井, 球磨, 鹿島, 神威, 大泊, 神風, 高波, 涼波, 藤波, 早波, 浜波 の中から旗艦+随伴2=3以上
							if (DateTime.Now < new DateTime(2026, 12, 31))
							{
								Progresses.Add(new ProgressMultiBattle(q, new[]{
									new ProgressSpecialBattle(q, 1, "S", new[]{ 13 }, true),
									new ProgressSpecialBattle(q, 1, "S", new[]{ 14 }, true),
									new ProgressSpecialBattle(q, 1, "S", new[]{ 21 }, true),
								}));
							}
							break;
						case 242:   //|242|敵東方中枢艦隊を撃破せよ！|4-4ボス勝利1
							Progresses.Add(new ProgressBattle(q, 1, "B", new[] { 44 }, true));
							break;
						case 243:   //|243|南方海域珊瑚諸島沖の制空権を握れ！|5-2ボスS勝利2
							Progresses.Add(new ProgressBattle(q, 2, "S", new[] { 52 }, true));
							break;
						case 261:   //|261|海上輸送路の安全確保に努めよ！|1-5ボスA勝利3
							Progresses.Add(new ProgressBattle(q, 3, "A", new[] { 15 }, true));
							break;
						case 241:   //|241|敵北方艦隊主力を撃滅せよ！|3-(3~5)ボス勝利5
							Progresses.Add(new ProgressBattle(q, 5, "B", new[] { 33, 34, 35 }, true));
							break;
						case 249:   //|249|月|「第五戦隊」出撃せよ！|2-5ボスS勝利1|要「那智」「妙高」「羽黒」
							Progresses.Add(new ProgressSpecialBattle(q, 1, "S", new[] { 25 }, true));
							break;
						case 256:   //|256|月|「潜水艦隊」出撃せよ！|6-1ボスS勝利3
							Progresses.Add(new ProgressBattle(q, 3, "S", new[] { 61 }, true));
							break;
						case 257:   //|257|月|「水雷戦隊」南西へ！|1-4ボスS勝利1|要軽巡旗艦、軽巡3隻まで、他駆逐艦　他艦種禁止
							Progresses.Add(new ProgressSpecialBattle(q, 1, "S", new[] { 14 }, true));
							break;
						case 259:   //|259|月|「水上打撃部隊」南方へ！|5-1ボスS勝利1|要(大和型or長門型or伊勢型or扶桑型)3/軽巡1　巡戦禁止、戦艦追加禁止
							Progresses.Add(new ProgressSpecialBattle(q, 1, "S", new[] { 51 }, true));
							break;
						case 264:   //|264|月|「空母機動部隊」西へ！|4-2ボスS勝利1|要(空母or軽母or装母)2/駆逐2
							Progresses.Add(new ProgressSpecialBattle(q, 1, "S", new[] { 42 }, true));
							break;
						case 265:   //|265|海上護衛強化月間|1-5ボスA勝利10
							Progresses.Add(new ProgressBattle(q, 10, "A", new[] { 15 }, true));
							break;
						case 266:   //|266|月|「水上反撃部隊」突入せよ！|2-5ボスS勝利1|要駆逐旗艦、重巡1軽巡1駆逐4
							Progresses.Add(new ProgressSpecialBattle(q, 1, "S", new[] { 25 }, true));
							break;
						case 280:   //|280|月|兵站線確保！海上警備を強化実施せよ！|1-2・1-3・1-4・2-1ボスS勝利各1|要(軽母or軽巡or雷巡or練巡)1/(駆逐or海防)3
							Progresses.Add(new ProgressMultiBattle(q, new[]{
								new ProgressSpecialBattle(q, 1, "S", new[]{ 12 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[]{ 13 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[]{ 14 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[]{ 21 }, true),
							}));
							break;
						case 284:   //|284|季|南西諸島方面「海上警備行動」発令！|1-4・2-1・2-2・2-3ボスS勝利各1|要(軽母or軽巡or雷巡or練巡)1/(駆逐or海防)3
							Progresses.Add(new ProgressMultiBattle(q, new[]{
								new ProgressSpecialBattle(q, 1, "S", new[]{ 14 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[]{ 21 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[]{ 22 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[]{ 23 }, true),
							}));
							break;
						//============================ 300～399 ============================
						case 303:   //|303|日|「演習」で練度向上！|演習3
							Progresses.Add(new ProgressPractice(q, 3, false));
							break;
						case 304:   //|304|日|「演習」で他提督を圧倒せよ！|演習勝利5
							Progresses.Add(new ProgressPractice(q, 5, true));
							break;
						case 302:   //|302|週|大規模演習|演習勝利20
							Progresses.Add(new ProgressPractice(q, 20, true));
							break;
						case 311:   //|311|月|精鋭艦隊演習|演習勝利7|マンスリーだが1日で進捗リセット
							Progresses.Add(new ProgressPractice(q, 7, true));
							break;
						case 313:	//|313|単|秋季大演習|演習勝利8|単発(というか更新時期不定、名前の通り秋ごろ)だが1日で進捗リセット
							Progresses.Add(new ProgressPractice(q, 8, true));
							break;
						case 314:   //|314|単|冬季大演習|演習勝利8|単発(というか更新時期不定、名前の通り冬ごろ)だが1日で進捗リセット
							Progresses.Add(new ProgressPractice(q, 8, true));
							break;
						case 315:   //|315|単|春季大演習|演習勝利8|単発(というか更新時期不定、名前の通り冬ごろ)だが1日で進捗リセット
							Progresses.Add(new ProgressPractice(q, 8, true));
							break;
						case 318:   //|318|月|給糧艦「伊良湖」の支援|編成条件を満たした状態で演習に3回勝利後、達成後旗艦におにぎり2つ装備|編成条件：軽巡2隻|マンスリーだが1日で進捗リセット|
							Progresses.Add(new ProgressPractice(q, 3, "B", true));
							break;
						case 326:   //|326|単|夏季大演習|演習勝利8|単発(というか更新時期不定、名前の通り夏ごろ)だが1日で進捗リセット
							Progresses.Add(new ProgressPractice(q, 8, true));
							break;
						case 329:   //|329|日|【節分任務:枡】節分演習！二〇二六|演習B勝利3|条件：旗艦潜水母艦+潜水艦3or旗艦海防+海防2or旗艦輸送艦+駆逐5|節分イベントの期間限定デイリー任務 2026/1/28
							if (DateTime.Now < new DateTime(2026, 2, 13))
							{
								Progresses.Add(new ProgressPractice(q, 3, "B", true));
							}
							break;
						case 330:   //|330|Ｑ|空母機動部隊、演習始め！|演習B勝利以上4|条件：航空母艦旗艦他1隻計2隻以上及び駆逐艦2隻を含む|クォータリーだが1日で進捗リセット
							Progresses.Add(new ProgressPractice(q, 4, "B", true));
							break;
						case 337:   //|337|Ｑ|「十八駆」演習！|演習S勝利以上3|条件：霞、霰、陽炎、不知火 |クォータリーだが1日で進捗リセット
							Progresses.Add(new ProgressPractice(q, 3, "S", true));
							break;
						case 339:   //|339|Ｑ|「十九駆」演習！|演習S勝利以上3|条件：磯波、浦波、綾波、敷波|クォータリーだが1日で進捗リセット
							Progresses.Add(new ProgressPractice(q, 3, "S", true));
							break;
						case 340:   //|340|週|【桃の節句任務】桃の節句艦隊演習2026|演習S勝利以上3|条件：海防艦3or駆逐艦4|クォータリーだが1日で進捗リセット
							Progresses.Add(new ProgressPractice(q, 3, "S", true));
							break;
						case 342:   //|342|Ｑ|小艦艇群演習強化任務|演習A勝利以上4|(駆逐艦/海防艦)3隻+(駆逐艦/海防艦/軽巡級)1隻|クォータリーだが1日で進捗リセット
							Progresses.Add(new ProgressPractice(q, 4, "A", true));
							break;
						case 345:   //|345|10|演習ティータイム！|演習勝利A以上4|条件：Warspite、Ark Royal、金剛、Nelson、J級駆逐艦から4隻|イヤーリーだが1日で進捗リセット|
							Progresses.Add(new ProgressPractice(q, 4, "A", true));
							break;
						case 346:   //|346|10|最精鋭！主力オブ主力、演習開始！|演習S勝利以上4|夕雲改二、巻雲改二、風雲改二、秋雲改二の4隻|イヤーリーだが1日で進捗リセット|
							Progresses.Add(new ProgressPractice(q, 4, "S", true));
							break;
						case 348:   //|348|２|「精鋭軽巡」演習！|演習A勝利以上4|条件：軽巡級(雷巡を除く)旗艦、旗艦含む軽巡3隻以上、随伴に駆逐艦2隻以上|イヤーリーだが1日で進捗リセット|
							Progresses.Add(new ProgressPractice(q, 4, "A", true));
							break;
						case 349:   //|349|週|バレンタイン2026限定任務【スイーツ演習】|演習S勝利5|条件：「Thonburi」「Helena」「Mogador」「Gotland」「Perth」「Commandant Teste」「曙」「朧」「野埼」旗艦含め3隻以上 | バレンタインイベントの期間限定ウイークリー任務 
							if (DateTime.Now < new DateTime(2026, 12, 31))
							{
								Progresses.Add(new ProgressPractice(q, 5, "S", true));
							}
							break;
						case 350:   //|350|３|精鋭「第七駆逐隊」演習開始！|演習A勝利以上3|条件：朧、曙、漣、潮|イヤーリーだが1日で進捗リセット|
							Progresses.Add(new ProgressPractice(q, 3, "A", true));
							break;
						case 353:   //|353|６|「巡洋艦戦隊」演習！|演習B勝利以上5|条件：重巡or航巡4(旗艦含む)、駆逐2|イヤーリーだが1日で進捗リセット|
							Progresses.Add(new ProgressPractice(q, 5, "B", true));
							break;
						case 354:   //|354|７|「改装特設空母」任務部隊演習！|演習S勝利以上4|条件：旗艦がガンビアベイMK2かつフレッチャー級orジョンCバトラー級2隻以上を含む|イヤーリーだが1日で進捗リセット|
							Progresses.Add(new ProgressPractice(q, 4, "S", true));
							break;
						case 355:   //|355|10|精鋭「第十五駆逐隊」第一小隊演習！|演習S勝利以上4|条件：親潮改二、黒潮改二を1番艦、2番艦に配置|イヤーリーだが1日で進捗リセット|
							Progresses.Add(new ProgressPractice(q, 4, "S", true));
							break;
						case 356:   //|356|５|精鋭「第十九駆逐隊」演習！|演習S勝利以上3|条件：磯波改二、浦波改二、綾波改二、敷波改二|イヤーリーだが1日で進捗リセット|
							Progresses.Add(new ProgressPractice(q, 3, "S", true));
							break;
						case 357:   //|357|６|「大和型戦艦」第一戦隊演習、始め！|演習S勝利以上3|条件：大和、武蔵、軽巡1隻、駆逐2隻|イヤーリーだが1日で進捗リセット|
							Progresses.Add(new ProgressPractice(q, 3, "S", true));
							break;
						case 359:   //|359|週|Halloween艦隊 実りの秋、最新演習！|演習A勝利以上5|条件：鈴谷, Minneapolis, 阿武隈, 朧, 曙, 村雨, 夕立, 野分, 朝潮, 早波, 浜波, Jervis, Johnston, 伊201 から4隻以上| イヤーリーだが1日で進捗リセット|
							Progresses.Add(new ProgressPractice(q, 5, "A", true));
							break;
						case 362:   //|362|４|特型初代「第十一駆逐隊」演習スペシャル！|演習A勝利以上4|条件：吹雪、白雪、初雪、深雪|イヤーリーだが1日で進捗リセット|
							Progresses.Add(new ProgressPractice(q, 4, "A", true));
							break;
						case 363:   //|363|週|【艦隊12周年記念任務】記念艦隊演習！|演習A勝利以上5|条件：「平安丸」「Mogador」「Gotland」「大泊」「朧」「曙」「衣笠改二」が旗艦と2番艦 | 1日で進捗リセット|2025/04/23～2025/05/30
							if (DateTime.Now < new DateTime(2025, 5, 31))
							{
								Progresses.Add(new ProgressPractice(q, 5, "A", true));
							}
							break;
						case 367:   //|367|日|【梅雨限定任務】海上護衛隊、雨中演習！|演習A勝利4|条件：海防艦3隻以上または駆逐艦5隻以上|期間限定デイリー任務 2025/05/30～
							if (DateTime.Now < new DateTime(2026, 12, 31))
							{
								Progresses.Add(new ProgressPractice(q, 4, "A", true));
							}
							break;
						case 368:   //|368|７|「十六駆」演習！|演習S勝利以上3|条件：天津風、雪風、時津風、初風のうち2隻以上|イヤーリーだが1日で進捗リセット|
							Progresses.Add(new ProgressPractice(q, 3, "S", true));
							break;
						case 369:   //|369|週|【鎮守府秋刀魚祭り】秋刀魚塩焼き演習！|A勝利以上×4回|条件：祥鳳, Béarn, 敷波, 朧, 曙, 漣, 潮, 時雨改二 / 改三, 夕立改二, 磯風, 秋月, 初月, Mogador, Vautour, 平安丸, 大泊から4隻以上 | イヤーリーだが1日で進捗リセット|
							Progresses.Add(new ProgressPractice(q, 4, "A", true));
							break;
						case 371:   //|371|４|春です！「春雨」、演習しますっ！|演習A勝利以上×4回|条件：春雨(旗艦)・村雨/夕立/五月雨/白露/時雨から3隻|イヤーリーだが1日で進捗リセット|
							Progresses.Add(new ProgressPractice(q, 4, "A", true));
							break;
						case 372:   //|372|６|水上艦「艦隊防空演習」を実施せよ！|演習A勝利以上×4回|条件：秋月型(旗艦), 駆逐2, 航戦2, 自由1|イヤーリーだが1日で進捗リセット|
							Progresses.Add(new ProgressPractice(q, 4, "A", true));
							break;
						case 373:   //|373|７|「フランス艦隊」演習！|演習A勝利以上×4回|条件：フランス艦(旗艦)、旗艦含め3隻以上|イヤーリーだが1日で進捗リセット|
							Progresses.Add(new ProgressPractice(q, 4, "A", true));
							break;
						case 374:   //|374|週|【期間限定任務】「三十二駆」特別演習！|演習S勝利以上×3回|条件：「玉波」「涼波」「藤波」「早波」「浜波」から3隻以上含む|1日で進捗リセット| 期間限定ウィークリー任務 2024/12/3終了→2025/05復活
							Progresses.Add(new ProgressPractice(q, 3, "S", true));
							break;
						case 375:   //|375|９|「第三戦隊」第二小隊、演習開始！|演習S勝利以上×4回|条件：「比叡」「霧島」軽巡1, 駆逐2, 自由1|イヤーリーだが1日で進捗リセット|
							Progresses.Add(new ProgressPractice(q, 4, "S", true));
							break;
						case 377:   //|377|10|「第二駆逐隊(後期編成)」、練度向上！|演習S勝利以上×4回|条件：「早霜」「秋霜」「清霜」の1隻を旗艦、僚艦に「早霜」「秋霜」「清霜」「朝霜」2隻を含む|イヤーリーだが1日で進捗リセット|
							Progresses.Add(new ProgressPractice(q, 4, "S", true));
							break;
						case 378:   //|378|週|新春限定！第六艦隊特別演習|演習A勝利以上×4回|条件：潜母(旗艦), (潜母+潜水)1, 潜水1|1日で進捗リセット|期間限定ウィークリー任務
							Progresses.Add(new ProgressPractice(q, 4, "A", true));
							break;
						case 379:   //|379|週|【期間限定任務】「精鋭十一駆」特別演習！|演習S勝利以上×4回|条件：「吹雪改二」「白雪改二」「深雪改二」「初雪改」から2隻以上|1日で進捗リセット|期間限定ウィークリー任務
							Progresses.Add(new ProgressPractice(q, 4, "S", true));
							break;
						case 380:   //|380|週|【期間限定任務】揚陸船団護衛演習|演習A勝利以上×3回|条件：揚陸1海防2自由3 or 海防3自由3|1日で進捗リセット|期間限定ウィークリー任務
							Progresses.Add(new ProgressPractice(q, 3, "A", true));
							break;
						case 381:   //|381|週|【期間限定任務】秋月型演習任務|演習A勝利以上×3回|条件：秋月型：秋月, 照月, 涼月, 初月, 冬月, 花月, 秋雲, 秋霜, 秋津洲 から3隻以上|1日で進捗リセット|期間限定ウィークリー任務
							Progresses.Add(new ProgressPractice(q, 3, "A", true));
							break;
						case 382:   //|382|月|【期間限定任務】第三十一戦隊 緊急演習！|演習A勝利以上×3回|条件：「榧」「杉」「樫」「竹」「潮」「響」「初霜」「雪風」「冬月」「涼月」から5隻編成 | 1日で進捗リセット|期間限定任務
							Progresses.Add(new ProgressPractice(q, 3, "A", true));
							break;
						case 383:   //|383|週|【期間限定任務】フランス艦隊、特別演習！|演習A勝利以上×3回|条件：フランス艦を3隻以上 | 1日で進捗リセット|期間限定任務
							Progresses.Add(new ProgressPractice(q, 3, "A", true));
							break;
						case 384:   //|384|週|【期間限定任務】提督との秋祭り演習！|演習B勝利以上×4回|条件：「秋雲」「秋月」「綾波」「敷波」「白露」「浦風」「浜風」「長波」「藤波」「朝霜」「白雲」「朧」「漣」「迅鯨」「長鯨」「大鯨」「神通」から4隻以上 | 1日で進捗リセット|期間限定任務
							Progresses.Add(new ProgressPractice(q, 4, "B", true));
							break;
						case 385:   //|385|週|【期間限定拡張任務】秋祭り拡張演習！|演習S勝利以上×4回|条件：「Algérie」「Vautour」「Mogador」「Béarn」「日枝丸」「平安丸」「大泊」「陸奥」「South Dakota」「Victorious」から3隻以上 | 1日で進捗リセット|期間限定任務
							Progresses.Add(new ProgressPractice(q, 4, "S", true));
							break;
						case 386:   //|386|週|【期間限定任務】秋刀魚祭り準備演習！|演習S勝利以上×3回|条件：Ranger, 曙, 天霧, 村雨, 大潮,  Heywood, 第四号海防艦, 山汐丸, 熊野丸から旗艦と随伴3以上(計4以上) | 1日で進捗リセット|期間限定任務
							Progresses.Add(new ProgressPractice(q, 3, "S", true));
							break;
						//============================ 400～499 ============================
						case 402:   //|402|「遠征」を3回成功させよう！|遠征成功3
							Progresses.Add(new ProgressExpedition(q, 3, null));
							break;
						case 403:   //|403|「遠征」を10回成功させよう！|遠征成功10
							Progresses.Add(new ProgressExpedition(q, 10, null));
							break;
						case 404:   //|404|大規模遠征作戦、発令！|遠征成功30
							Progresses.Add(new ProgressExpedition(q, 30, null));
							break;
						case 410:   //|410|南方への輸送作戦を成功させよ！|「東京急行」「東京急行(弐)」成功1
							Progresses.Add(new ProgressExpedition(q, 1, new[] { 37, 38 }));
							break;
						case 411:   //|411|南方への鼠輸送を継続実施せよ！|「東京急行」「東京急行(弐)」成功6
							Progresses.Add(new ProgressExpedition(q, 6, new[] { 37, 38 }));
							Progresses[q.QuestID].SharedCounterShift = 1;
							break;
						case 424:   //|424|月|輸送船団護衛を強化せよ！|「海上護衛任務」成功4
							Progresses.Add(new ProgressExpedition(q, 4, new[] { 5 }));
							Progresses[q.QuestID].SharedCounterShift = 1;
							break;
						case 426:   //|426|季|海上通商航路の警戒を厳とせよ！|「警備任務」「対潜警戒任務」「海上護衛任務」「強行偵察任務」成功各1|3エリア達成時点で80%				 
							Progresses.Add(new ProgressMultiExpedition(q, new[]{
								new ProgressExpedition(q, 1, new[]{ 3 }),
								new ProgressExpedition(q, 1, new[]{ 4 }),
								new ProgressExpedition(q, 1, new[]{ 5 }),
								new ProgressExpedition(q, 1, new[]{ 10 }),
							}));
							break;
						case 428:   //|428|季|近海に侵入する敵潜を制圧せよ！|「対潜警戒任務」「海峡警備行動」「長時間対潜警戒」成功各2|1エリア達成ごとに進捗が進む
							Progresses.Add(new ProgressMultiExpedition(q, new[]{
								new ProgressExpedition(q, 2, new[]{ 4 }),
								new ProgressExpedition(q, 2, new[]{ 101 }),
								new ProgressExpedition(q, 2, new[]{ 102 }),
							}));
							break;
						case 434:   //|434|年(2月)|特設護衛船団司令部、活動開始！|「警備任務」「海上護衛任務」「兵站強化任務」「海峡警備行動」「タンカー護衛任務」成功各1|
							Progresses.Add(new ProgressMultiExpedition(q, new[]{
								new ProgressExpedition(q, 1, new[]{ 3 }),
								new ProgressExpedition(q, 1, new[]{ 5 }),
								new ProgressExpedition(q, 1, new[]{ 100 }),
								new ProgressExpedition(q, 1, new[]{ 101 }),
								new ProgressExpedition(q, 1, new[]{ 9 }),
							}));
							break;
						case 436:   //|436|年(3月)|練習航海及び警備任務を実施せよ！|「練習航海」「長距離練習航海」「警備任務」「対潜警戒任務」「強行偵察任務」成功各1|
							Progresses.Add(new ProgressMultiExpedition(q, new[]{
								new ProgressExpedition(q, 1, new[]{ 1 }),
								new ProgressExpedition(q, 1, new[]{ 2 }),
								new ProgressExpedition(q, 1, new[]{ 3 }),
								new ProgressExpedition(q, 1, new[]{ 4 }),
								new ProgressExpedition(q, 1, new[]{ 10 }),
							}));
							break;
						case 437:   //|437|年(5月)|小笠原沖哨戒線の強化を実施せよ！|「対潜警戒任務」「小笠原沖哨戒線遠征」「小笠原沖戦闘哨戒」「南西方面航空偵察作戦」成功各1?|
							Progresses.Add(new ProgressMultiExpedition(q, new[]{
								new ProgressExpedition(q, 1, new[]{ 4 }),
								new ProgressExpedition(q, 1, new[]{ 104 }),
								new ProgressExpedition(q, 1, new[]{ 105 }),
								new ProgressExpedition(q, 1, new[]{ 110 }),
							}));
							break;
						case 438:   //|438|年(8月)|南西諸島方面の海上護衛を強化せよ！|「対潜警戒任務」「兵站強化任務」「タンカー護衛任務」「南西諸島捜索撃滅戦」成功各1|
							Progresses.Add(new ProgressMultiExpedition(q, new[]{
								new ProgressExpedition(q, 1, new[]{ 4 }),
								new ProgressExpedition(q, 1, new[]{ 100 }),
								new ProgressExpedition(q, 1, new[]{ 9 }),
								new ProgressExpedition(q, 1, new[]{ 114 }),
							}));
							break;
						case 439:   //|439|年(9月)|兵站強化遠征任務【基本作戦】|「海上護衛任務」「兵站強化任務」「ボーキサイト輸送任務」「南西方面航空偵察作戦」成功各1
							Progresses.Add(new ProgressMultiExpedition(q, new[]{
								new ProgressExpedition(q, 1, new[]{ 5 }),
								new ProgressExpedition(q, 1, new[]{ 100 }),
								new ProgressExpedition(q, 1, new[]{ 11 }),
								new ProgressExpedition(q, 1, new[]{ 110 }),
							}));
							break;
						case 440:   //|440|９|兵站強化遠征任務【拡張作戦】|「ブルネイ泊地沖哨戒」「海上護衛任務」「水上機前線輸送」「強行鼠輸送作戦」「南西海域戦闘哨戒」成功各1
							Progresses.Add(new ProgressMultiExpedition(q, new[]{
								new ProgressExpedition(q, 1, new[]{ 41 }),
								new ProgressExpedition(q, 1, new[]{ 5 }),
								new ProgressExpedition(q, 1, new[]{ 40 }),
								new ProgressExpedition(q, 1, new[]{ 142 }),
								new ProgressExpedition(q, 1, new[]{ 46 }),
							}));
							break;
						case 441:   //|441|単|【節分任務:恵方】令和八年節分遠征|「海上護衛任務」「長時間対戦警戒」「タンカー護衛任務」「兵站強化任務」「遠洋潜水艦作戦」成功各1
							Progresses.Add(new ProgressMultiExpedition(q, new[]{
								new ProgressExpedition(q, 1, new[]{ 5 }),
								new ProgressExpedition(q, 1, new[]{ 102 }),
								new ProgressExpedition(q, 1, new[]{ 9 }),
								new ProgressExpedition(q, 1, new[]{ 100 }),
								new ProgressExpedition(q, 1, new[]{ 39 }),
							}));
							break;
						case 442:   //|442|２|西方連絡作戦準備を実施せよ！|「西方海域偵察作戦」「潜水艦派遣演習」「潜水艦派遣作戦」「欧州方面友軍との接触」成功各1?|
							Progresses.Add(new ProgressMultiExpedition(q, new[]{
								new ProgressExpedition(q, 1, new[]{ 131 }),
								new ProgressExpedition(q, 1, new[]{ 29 }),
								new ProgressExpedition(q, 1, new[]{ 30 }),
								new ProgressExpedition(q, 1, new[]{ 133 }),
							}));
							break;
						case 444:   //|444|３|新兵装開発資材輸送を船団護衛せよ！|「海上護衛任務」「資源輸送任務」「タンカー護衛任務」「南西方面航空偵察作戦」「ボーキサイト輸送任務」成功各1|
							Progresses.Add(new ProgressMultiExpedition(q, new[]{
								new ProgressExpedition(q, 1, new[]{ 5 }),
								new ProgressExpedition(q, 1, new[]{ 12 }),
								new ProgressExpedition(q, 1, new[]{ 9 }),
								new ProgressExpedition(q, 1, new[]{ 110 }),
								new ProgressExpedition(q, 1, new[]{ 11 }),
							}));
							break;
						case 445:   //|445|単|航空基地を整備拡張せよ！|「海上護衛任務」「兵站強化任務」「タンカー護衛任務」「航空機輸送作戦」「ボーキサイト船団護衛」「水上機基地建設」「水上機前線輸送」成功各1
							Progresses.Add(new ProgressMultiExpedition(q, new[]{
								new ProgressExpedition(q, 1, new[]{ 5 }),
								new ProgressExpedition(q, 1, new[]{ 100 }),
								new ProgressExpedition(q, 1, new[]{ 9 }),
								new ProgressExpedition(q, 1, new[]{ 18 }),
								new ProgressExpedition(q, 1, new[]{ 45 }),
								new ProgressExpedition(q, 1, new[]{ 36 }),
								new ProgressExpedition(q, 1, new[]{ 40 }),
							}));
							break;
						case 446:   //|446|単|【作戦準備】第一段階任務(対潜整備)|「警備任務」「対潜警戒任務」「海上護衛任務」「海峡警備行動」「兵站強化任務」を各1回|
							Progresses.Add(new ProgressMultiExpedition(q, new[]{
								new ProgressExpedition(q, 1, new[]{ 3 }),
								new ProgressExpedition(q, 1, new[]{ 4 }),
								new ProgressExpedition(q, 1, new[]{ 5 }),
								new ProgressExpedition(q, 1, new[]{ 101 }),
								new ProgressExpedition(q, 1, new[]{ 100 }),
							}));
							break;
						case 447:   //|447|単|海上輸送航路の護衛強化|「対潜警戒任務」「海上護衛任務」「タンカー護衛任務」「兵站強化任務」「南西方面航空偵察作戦」を各1回|
							Progresses.Add(new ProgressMultiExpedition(q, new[]{
								new ProgressExpedition(q, 1, new[]{ 4 }),
								new ProgressExpedition(q, 1, new[]{ 5 }),
								new ProgressExpedition(q, 1, new[]{ 9 }),
								new ProgressExpedition(q, 1, new[]{ 100 }),
								new ProgressExpedition(q, 1, new[]{ 110 }),
							})); 
							break;
						case 449:   //|449|週|【艦隊12周年記念任務】資源輸出|05「海上護衛任務」09「タンカー護衛任務」11「ボーキサイト輸送任務」(2回ずつ)|2025/04/23～2025/05/30
							if (DateTime.Now < new DateTime(2025, 5, 31))
							{
								Progresses.Add(new ProgressMultiExpedition(q, new[]{
									new ProgressExpedition(q, 2, new[]{ 5 }),
									new ProgressExpedition(q, 2, new[]{ 9 }),
									new ProgressExpedition(q, 2, new[]{ 11 }),
								}));
							}
							break;
						//============================ 500～599 ============================
						case 503:   //|503|艦隊大整備！|入渠5
							Progresses.Add(new ProgressDocking(q, 5));
							break;
						case 504:   //|504|艦隊酒保祭り！|補給15回
							Progresses.Add(new ProgressSupply(q, 15));
							break;
						//============================ 600～699 ============================
						case 605:   //|605|新装備「開発」指令|開発1
							Progresses.Add(new ProgressDevelopment(q, 1));
							break;
						case 606:   //|606|新造艦「建造」指令|建造1
							Progresses.Add(new ProgressConstruction(q, 1));
							break;
						case 607:   //|607|装備「開発」集中強化！|開発3
							Progresses.Add(new ProgressDevelopment(q, 3));
							Progresses[q.QuestID].SharedCounterShift = 1;
							break;
						case 608:   //|608|艦娘「建造」艦隊強化！|建造3
							Progresses.Add(new ProgressConstruction(q, 3));
							Progresses[q.QuestID].SharedCounterShift = 1;
							break;
						case 609:   //|609|軍縮条約対応！|解体2
							Progresses.Add(new ProgressDestruction(q, 2));
							break;
						case 613:   //|613|資源の再利用|廃棄24回
							Progresses.Add(new ProgressDiscard(q, 24, false, null));
							break;
						case 619:   //|619|装備の改修強化|装備改修1(失敗可)
							Progresses.Add(new ProgressImprovement(q, 1));
							break;
						case 626:   //|626|月|精鋭「艦戦」隊の新編成|熟練搭乗員, 零式艦戦21型>>装備の鳳翔旗艦, (零式艦戦21型x2,九六式艦戦x1)廃棄
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 2, true, new[]{ 20 }, -1),
								new ProgressDiscard(q, 1, true, new[]{ 19 }, -1),
							}));
							break;
						case 628:   //|628|月|機種転換|零式艦戦21型(熟練)>>装備の空母旗艦, 零式艦戦52型x2廃棄
							Progresses.Add(new ProgressDiscard(q, 2, true, new[] { 21 }, -1));
							break;
						case 638:   //|638|対空機銃量産|機銃廃棄6個|回ではない
							Progresses.Add(new ProgressDiscard(q, 6, true, new[] { 21 }));
							break;
						case 643:   //|643|季|主力「陸攻」の調達|零式艦戦21型x2廃棄, (九六式陸攻x1, 九七式艦攻x2)保有
							Progresses.Add(new ProgressDiscard(q, 2, true, new[] { 20 }, -1));
							break;
						case 645:   //|645|月|「洋上補給」物資の調達|三式弾廃棄, (燃料750, 弾薬750, ドラム缶(輸送用)x2, 九一式徹甲弾)保有
							Progresses.Add(new ProgressDiscard(q, 1, true, new[] { 18 }));
							break;
						case 653:   //|653|季|工廠稼働！次期作戦準備！|14cm単装砲x6廃棄, (家具コイン6000, 35.6cm連装砲x3, 九六式艦戦x3)保有
							Progresses.Add(new ProgressDiscard(q, 6, true, new[] { 4 }, -1));
							break;
						case 654:   //|654|10|精鋭複葉機飛行隊の編成|(Swordfishx1, Fulmarx2)廃棄, 秘書艦Ark Royalの第一スロットにSwordfish★10装備, (熟練搭乗員x1, 弾薬x1500, ボーキx1500)保有
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 1, true, new[]{ 242 }, -1),
								new ProgressDiscard(q, 2, true, new[]{ 249 }, -1),
							}));
							break;
						case 655:   //|655|11|工廠フル稼働！新兵装を開発せよ！|(小口径主砲x5, 中口径主砲x5, 大口径主砲x5, 水上偵察機x5, 艦上攻撃機x5)廃棄, (燃料x1500, 鋼材x1500, ボーキx1500)保有
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 5, true, new[]{ 1 }),
								new ProgressDiscard(q, 5, true, new[]{ 2 }),
								new ProgressDiscard(q, 5, true, new[]{ 3 }),
								new ProgressDiscard(q, 5, true, new[]{ 8 }),
								new ProgressDiscard(q, 5, true, new[]{ 10 }),
							}));
							break;
						case 657:   //|657|年(9月)|新型兵装開発整備の強化|(小口径主砲x6, 中口径主砲x5, 魚雷x4)廃棄, 鋼材4000保有|
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 6, true, new[]{ 1 }),
								new ProgressDiscard(q, 5, true, new[]{ 2 }),
								new ProgressDiscard(q, 4, true, new[]{ 5 }),
							}));
							break;
						case 663:   //|663|季|新型艤装の継続研究|大口径主砲x10廃棄, 鋼材18000保有
							Progresses.Add(new ProgressDiscard(q, 10, true, new[] { 3 }));
							break;
						case 675:   //|675|季|運用装備の統合整備|(艦上戦闘機x6, 機銃x4)廃棄, ボーキ800保有
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 6, true, new[]{ 6 }),
								new ProgressDiscard(q, 4, true, new[]{ 21 }),
								}));
							break;
						case 673:   //|673|装備開発力の整備|小口径主砲廃棄4個|進捗は1/5から始まる(3個廃棄時点で80%達成になる)
							Progresses.Add(new ProgressDiscard(q, 4, true, new[] { 1 }));
							Progresses[q.QuestID].SharedCounterShift = 1;
							break;
						case 674:   //|674|工廠環境の整備|機銃廃棄3個,鋼材300保有|進捗は2/5から始まる(2個廃棄時点で80%達成になる)
							Progresses.Add(new ProgressDiscard(q, 3, true, new[] { 21 }));
							Progresses[q.QuestID].SharedCounterShift = 2;
							break;
						case 676:   //|676|週|装備開発力の集中整備|(中口径主砲x3, 副砲x3, 簡易輸送部材x1)廃棄, 鋼材2400保有|進捗は n/7 で1つごとに進む
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 3, true, new[]{ 2 }),
								new ProgressDiscard(q, 3, true, new[]{ 4 }),
								new ProgressDiscard(q, 1, true, new[]{ 30 }),
								}));
							break;
						case 677:   //|677|週|継戦支援能力の整備|(大口径主砲x4, 水上偵察機x2, 魚雷x3)廃棄, 鋼材3600保有
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 4, true, new[]{ 3 }),
								new ProgressDiscard(q, 2, true, new[]{ 10 }),
								new ProgressDiscard(q, 3, true, new[]{ 5 }),
								}));
							break;
						case 678:   //|678|季|主力艦上戦闘機の更新|(九六式艦戦x3, 零式艦戦21型x5)廃棄, 秘書艦の第1・第2スロットに零式艦戦52型装備, ボーキ4000保有
									//※この任務は装備を捨ててから秘書艦の装備を変えてもよい
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 3, true, new[]{ 19 }, -1),
								new ProgressDiscard(q, 5, true, new[]{ 20 }, -1),
							}));
							break;
						case 680:   //|680|季|対空兵装の整備拡充|(対空機銃x4, (小型電探or大型電探)x4)廃棄, ボーキ1500保有
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 4, true, new[]{ 21 }),
								new ProgressDiscard(q, 4, true, new[]{ 12, 13 }),
							}));
							break;
						case 681:   //|681|１|航空戦力の再編増強準備|(艦上爆撃機x4, 艦上攻撃機x4)廃棄, (開発資材20, ボーキ1600)保有
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 4, true, new[]{ 7 }),
								new ProgressDiscard(q, 4, true, new[]{ 8 }),
							}));
							break;
						case 686:   //|686|季|戦時改修A型高角砲の量産|12.7cm連装砲A型改二★10を第一スロ装備の特型駆逐艦旗艦, (10cm連装高角砲x4, 94式高射装置x1)廃棄, (開発資材30, 鋼材900, 新型砲熕兵装資材1)保有
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 4, true, new[]{ 3 }, -1),
								new ProgressDiscard(q, 1, true, new[]{ 121 }, -1),
							}));
							break;
						case 688:   //|688|季|航空戦力の強化|(艦上戦闘機x3, 艦上爆撃機x3, 艦上攻撃機x3, 水上偵察機x3)廃棄, (熟練搭乗員x1, ボーキサイトx1800)保有
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 3, true, new[]{ 6 }),
								new ProgressDiscard(q, 3, true, new[]{ 7 }),
								new ProgressDiscard(q, 3, true, new[]{ 8 }),
								new ProgressDiscard(q, 3, true, new[]{ 10 }),
							}));
							break;
						//============================ 700～799 ============================
						case 702:   //|702|艦の「近代化改修」を実施せよ！|改修成功2
							Progresses.Add(new ProgressModernization(q, 2));
							break;
						case 703:   //|703|「近代化改修」を進め、戦備を整えよ！|改修成功15
							Progresses.Add(new ProgressModernization(q, 15));
							break;
						//============================ 800～899 ============================
						case 822:   //|822|季|沖ノ島海域迎撃戦|2-4ボスS勝利2
							Progresses.Add(new ProgressBattle(q, 2, "S", new[] { 24 }, true));
							break;
						case 840:   //|840|週|【節分任務:豆】節分作戦二〇二六|1-2・1-3・1-4ボスA勝利各1|旗艦と二番艦に鳳翔・朝日・明石・大淀・迅鯨・長鯨・朧・漣・曙・潮から, 期間限定 2026/1/28～
							if (DateTime.Now < new DateTime(2026, 2, 13))
							{
								Progresses.Add(new ProgressMultiBattle(q, new[] {
									new ProgressSpecialBattle(q, 2, "A", new[] { 12 }, true),
									new ProgressSpecialBattle(q, 2, "A", new[] { 13 }, true),
									new ProgressSpecialBattle(q, 2, "A", new[] { 14 }, true),
								}));
							}
							break;
						case 841:   //|841|週|【節分任務:鬼】南西方面節分作戦二〇二六|1-4・2-1・2-2のボスA勝利各2|Jean Bart, Ranger, 神鷹, Minneapolis, 夕張, Gloire, Johnston, 風雲, 早霜が旗艦及び2番艦, 期間限定 2026/1/28～
							if (DateTime.Now < new DateTime(2026, 2, 13))
							{
								Progresses.Add(new ProgressMultiBattle(q, new[] {
									new ProgressSpecialBattle(q, 2, "A", new[] { 21 }, true),
									new ProgressSpecialBattle(q, 2, "A", new[] { 22 }, true),
									new ProgressSpecialBattle(q, 2, "A", new[] { 23 }, true),
								}));
							}
							break;
						case 843:   //|843|週|【節分任務:柊】節分拡張作戦二〇二六、重巡出撃！|4-1・4-2・4-3・7-5-3ボスS勝利各1|重巡2(旗艦含), 軽空母級(あきつ丸, 山汐丸, 熊野丸も含む)1+自由枠3, 期間限定 2026/1/28～
							if (DateTime.Now < new DateTime(2026, 2, 13))
							{
								Progresses.Add(new ProgressMultiBattle(q, new[] {
									new ProgressSpecialBattle(q, 1, "S", new[] { 41 }, true),
									new ProgressSpecialBattle(q, 1, "S", new[] { 42 }, true),
									new ProgressSpecialBattle(q, 1, "S", new[] { 43 }, true),
									new ProgressSpecialBattle(q, 1, "S", new[] { 75 }, true, 3),
								}));
							}
							break;
						case 845:   //|845|季|発令！「西方海域作戦」|4-1・4-2・4-3・4-4・4-5ボスS勝利各1
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressBattle(q, 1, "S", new[] { 41 }, true),
								new ProgressBattle(q, 1, "S", new[] { 42 }, true),
								new ProgressBattle(q, 1, "S", new[] { 43 }, true),
								new ProgressBattle(q, 1, "S", new[] { 44 }, true),
								new ProgressBattle(q, 1, "S", new[] { 45 }, true),
							}));
							break;
						case 854:   //|854|季|戦果拡張任務！「Z作戦」前段作戦|2-4・6-1・6-3ボスA勝利各1/6-4ボスS勝利1
							Progresses.Add(new ProgressMultiBattle(q, new[]{
								new ProgressBattle(q, 1, "A", new[]{ 24 }, true),
								new ProgressBattle(q, 1, "A", new[]{ 61 }, true),
								new ProgressBattle(q, 1, "A", new[]{ 63 }, true),
								new ProgressBattle(q, 1, "S", new[]{ 64 }, true),
							}));
							break;
						case 861:   //|861|季|強行輸送艦隊、抜錨！|1-6終点到達2|要(航空戦艦or補給艦)2
							Progresses.Add(new ProgressSpecialBattle(q, 2, "x", new[] { 16 }, true));
							break;
						case 862:   //|862|季|前線の航空偵察を実施せよ！|6-3ボスA勝利2|要水母1軽巡2
							Progresses.Add(new ProgressSpecialBattle(q, 2, "A", new[] { 63 }, true));
							break;
						case 872:   //|872|季|戦果拡張任務！「Z作戦」後段作戦|5-5・6-2・6-5・7-2(第二)ボスS勝利各1|要第一艦隊？
							Progresses.Add(new ProgressMultiBattle(q, new[]{
								new ProgressBattle(q, 1, "S", new[]{ 55 }, true),
								new ProgressBattle(q, 1, "S", new[]{ 62 }, true),
								new ProgressBattle(q, 1, "S", new[]{ 65 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[]{ 72 }, true, 2),
							}));
							break;
						case 873:   //|873|季|北方海域警備を実施せよ！|3-1・3-2・3-3ボスA勝利各1|要軽巡1, 1エリア達成で50%,2エリアで80%
							Progresses.Add(new ProgressMultiBattle(q, new[]{
								new ProgressSpecialBattle(q, 1, "A", new[]{ 31 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[]{ 32 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[]{ 33 }, true),
							}));
							break;
						case 875:   //|875|季|精鋭「三一駆」、鉄底海域に突入せよ！|5-4ボスS勝利2|要長波改二/(高波改or沖波改or朝霜改)
							Progresses.Add(new ProgressSpecialBattle(q, 2, "S", new[] { 54 }, true));
							break;
						case 888:   //|888|季|新編成「三川艦隊」、鉄底海峡に突入せよ！|5-1・5-3・5-4ボスS勝利各1|要(鳥海or青葉or衣笠or加古or古鷹or天龍or夕張)4
							Progresses.Add(new ProgressMultiBattle(q, new[]{
								new ProgressSpecialBattle(q, 1, "S", new[]{ 51 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[]{ 53 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[]{ 54 }, true),
							}));
							break;
						case 893:   //|893|季|泊地周辺海域の安全確保を徹底せよ！|1-5・7-1・7-2(第一＆第二)ボスS勝利各3|3エリア達成時点で80%
							Progresses.Add(new ProgressMultiBattle(q, new[]{
								new ProgressBattle(q, 3, "S", new[]{ 15 }, true),
								new ProgressBattle(q, 3, "S", new[]{ 71 }, true),
								new ProgressSpecialBattle(q, 3, "S", new[]{ 72 }, true, 1),
								new ProgressSpecialBattle(q, 3, "S", new[]{ 72 }, true, 2),
							})); break;
						case 894:   //|894|季|空母戦力の投入による兵站線戦闘哨戒|1-3・1-4・2-1・2-2・2-3ボスS勝利各1?|要空母系
							Progresses.Add(new ProgressMultiBattle(q, new[]{
								new ProgressSpecialBattle(q, 1, "S", new[]{ 13 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[]{ 14 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[]{ 21 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[]{ 22 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[]{ 23 }, true),
							}));
							break;
						//============================ 900～999 ============================
						case 903:   //|903|季|拡張「六水戦」、最前線へ！|5-1・5-4・6-4・6-5ボスS勝利各1|要旗艦夕張改二(|特|丁), 由良改二or(睦月/如月/弥生/卯月/菊月/望月2)|進捗3/4で80%
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 1, "S", new[] { 51 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 54 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 64 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 65 }, true),
							}));
							break;
						case 904:   //|904|年(2月)|精鋭「十九駆」、躍り出る！|2-5・3-4・4-5・5-3ボスS勝利各1|要綾波改二/敷波改二
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 1, "S", new[] { 25 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 34 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 45 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 53 }, true),
							}));
							break;
						case 905:   //|905|年(2月)|「海防艦」、海を護る！|1-1・1-2・1-3・1-5ボスA勝利各1/1-6終点到達1|要海防艦3, 5隻以下の編成
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 1, "A", new[] { 11 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 12 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 13 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 15 }, true),
								new ProgressSpecialBattle(q, 1, "x", new[] { 16 }, true),
							}));
							break;
						case 912:   //|912|年(3月)|工作艦「明石」護衛任務|1-3・2-1・2-2・2-3ボスA勝利各1/1-6終点到達1|要明石旗艦, 駆逐艦3
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 1, "A", new[] { 13 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 21 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 22 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 23 }, true),
								new ProgressSpecialBattle(q, 1, "x", new[] { 16 }, true),
							}));
							break;
						case 914:   //|914|３|重巡戦隊、西へ！|4-1・4-2・4-3・4-4ボスA勝利各1|要重巡3/駆逐1
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 1, "A", new[] { 41 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 42 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 43 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 44 }, true),
							}));
							break;
						case 928:   //|928|９|歴戦「第十方面艦隊」、全力出撃！|4-2・7-2(第二)・7-3(第二)ボスS勝利各2|要(羽黒/足柄/妙高/高雄/神風)2
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 2, "S", new[] { 42 }, true),
								new ProgressSpecialBattle(q, 2, "S", new[] { 72 }, true, 2),
								new ProgressSpecialBattle(q, 2, "S", new[] { 73 }, true, 2),
							}));
							break;
						case 944:   //|944|６|鎮守府近海海域の哨戒を実施せよ！|1-2、1-3、1-4ボスA勝利以上各2回|条件：旗艦に重巡洋艦(航空巡洋艦は不可)or駆逐艦、随伴に駆逐艦or海防艦3
							Progresses.Add(new ProgressMultiBattle(q, new[]{
								new ProgressSpecialBattle(q, 2, "A", new[] { 12 }, true),
								new ProgressSpecialBattle(q, 2, "A", new[] { 13 }, true),
								new ProgressSpecialBattle(q, 2, "A", new[] { 14 }, true),
								}));
							break;
						case 945:   //|945|６|南西方面の兵站航路の安全を図れ！|1-5、2-1ボスA勝利以上各2回、1-6輸送マス到達2回|条件：旗艦に練巡/軽巡/駆逐、随伴に駆逐艦or海防艦3
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 2, "A", new[] { 15 }, true),
								new ProgressSpecialBattle(q, 2, "x", new[] { 16 }, true),
								new ProgressSpecialBattle(q, 2, "A", new[] { 21 }, true),
							}));
							break;
						case 946:   //|946|６|空母機動部隊、出撃！敵艦隊を迎撃せよ！|2-2，2-3、2-4ボスS勝利各1回|条件：旗艦に空母系、随伴に重巡・航巡2
							Progresses.Add(new ProgressMultiBattle(q, new[]{
								new ProgressSpecialBattle(q, 1, "S", new[] { 22 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 23 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 24 }, true),
							}));
							break;
						case 947:   //|947|６|AL作戦|3-1、3-3、3-4、3-5ボスS勝利各1回|条件：軽空母x2他自由
							Progresses.Add(new ProgressMultiBattle(q, new[]{
								new ProgressSpecialBattle(q, 1, "S", new[] { 31 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 33 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 34 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 35 }, true),
							}));
							break;
						case 948:   //|948|６|機動部隊決戦|5-2、5-5、6-4、6-5ボスS勝利各1回|条件：旗艦に空母系
							Progresses.Add(new ProgressMultiBattle(q, new[]{
								new ProgressSpecialBattle(q, 2, "S", new[] { 52 }, true),
								new ProgressSpecialBattle(q, 2, "S", new[] { 55 }, true),
								new ProgressSpecialBattle(q, 2, "A", new[] { 64 }, true),
								new ProgressSpecialBattle(q, 2, "S", new[] { 65 }, true),
							}));
							break;
						case 949:   //|949|単|改装特務空母「Gambier Bay Mk.II」抜錨！|2-4, 3-5ボスS勝利各2回、6-4AボスA勝利2回|要Gambier Bay Mk.II旗艦、Flecher級駆逐艦x1
							Progresses.Add(new ProgressMultiBattle(q, new[]{
								new ProgressSpecialBattle(q, 2, "S", new[] { 24 }, true),
								new ProgressSpecialBattle(q, 2, "S", new[] { 35 }, true),
								new ProgressSpecialBattle(q, 2, "A", new[] { 64 }, true),
							}));
							break;
						case 950:   //|950|単|【夏季限定】「渚のマーメイド」作戦！|1-4, 2-3, 3-2ボスS勝利各2回|条件：曙/潮/漣/朧 or 白露改二/時雨改二/村雨改二/夕立改二、期間限定(2021/07/15～2021/09/28)
							if (DateTime.Now < new DateTime(2021, 9, 29))
							{
								Progresses.Add(new ProgressMultiBattle(q, new[]{
									new ProgressSpecialBattle(q, 2, "S", new[] { 14 }, true),
									new ProgressSpecialBattle(q, 2, "S", new[] { 23 }, true),
									new ProgressSpecialBattle(q, 2, "S", new[] { 32 }, true),
								}));
							}
							break;
						case 951:   //|951|単|【夏季限定】「渚のシレーナ」欧州作戦！|4-1, 4-3, 4-4ボスS勝利各2回|条件：伊駆逐、独駆逐、米駆逐、仏艦艇、「Littorio(Italia)」「U-511(呂500)」「Houston」「Gotland」の中から5隻、期間限定(2021/07/15～2021/09/28)
							if (DateTime.Now < new DateTime(2021, 9, 29))
							{
								Progresses.Add(new ProgressMultiBattle(q, new[]{
									new ProgressSpecialBattle(q, 2, "S", new[] { 41 }, true),
									new ProgressSpecialBattle(q, 2, "S", new[] { 43 }, true),
									new ProgressSpecialBattle(q, 2, "S", new[] { 44 }, true),
								}));
							}
							break;
						case 952:   //|952|単|【作戦準備】第二段階任務(対地/対空整備)|1-3, 1-4, 2-1, 2-2ボスS勝利各1回|条件：駆逐3以上|
							Progresses.Add(new ProgressMultiBattle(q, new[]{
								new ProgressSpecialBattle(q, 1, "S", new[] { 13 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 14 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 21 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 22 }, true),
							}));
							break;
						case 953:   //|953|週|【梅雨限定任務】雨の南西諸島防衛戦2026|1-2, 1-4, 2-1, 2-2ボスA勝利各1回|条件：(海防2 または 水母2)旗艦,2番艦、駆逐2|期間限定任務 2026/5/29～
							if (DateTime.Now < new DateTime(2026, 12, 30))
							{
								Progresses.Add(new ProgressMultiBattle(q, new[]{
									new ProgressSpecialBattle(q, 1, "A", new[] { 12 }, true),
									new ProgressSpecialBattle(q, 1, "A", new[] { 14 }, true),
									new ProgressSpecialBattle(q, 1, "A", new[] { 21 }, true),
									new ProgressSpecialBattle(q, 1, "A", new[] { 22 }, true),
								}));
							}
							break;
						case 954:   //|954|週|【梅雨拡張任務】梅雨の海上護衛強化2026|1-3, 1-5, 2-3, 7-4ボスA勝利各1回+1-6到達3回|条件：軽空(旗艦), 駆逐2以上|期間限定任務 2026/5/29～
							if (DateTime.Now < new DateTime(2026, 12, 30))
							{
								Progresses.Add(new ProgressMultiBattle(q, new[]{
									new ProgressSpecialBattle(q, 1, "A", new[] { 13 }, true),
									new ProgressSpecialBattle(q, 1, "A", new[] { 15 }, true),
									new ProgressSpecialBattle(q, 1, "A", new[] { 23 }, true),
									new ProgressSpecialBattle(q, 1, "A", new[] { 74 }, true),
									new ProgressSpecialBattle(q, 3, "x", new[] { 16 }, true),
								}));
							}
							break;
						case 955:   //|955|月|【梅雨任務拡張作戦】南方反攻望楼作戦を叩け！|5-1, 5-2, 5-3, 5-4, 5-5, 5-6-3ボスS勝利各1回|条件：戦艦1, 重巡級2または夕雲型2|期間限定任務  2025/5/30～
							if (DateTime.Now < new DateTime(2026, 12, 30))
							{
								Progresses.Add(new ProgressMultiBattle(q, new[]{
									new ProgressSpecialBattle(q, 1, "A", new[] { 51 }, true),
									new ProgressSpecialBattle(q, 1, "A", new[] { 52 }, true),
									new ProgressSpecialBattle(q, 1, "A", new[] { 53 }, true),
									new ProgressSpecialBattle(q, 1, "A", new[] { 54 }, true),
									new ProgressSpecialBattle(q, 1, "A", new[] { 55 }, true),
									new ProgressSpecialBattle(q, 1, "A", new[] { 56 }, true, 3),
								}));
							}
							break;
						case 957:   //|957|単|「山風改二」、抜錨せよ！|1-2、1-3、1-4、1-5ボス各S勝利1改|条件：山風改二旗艦および随伴に駆逐/海防3|
							Progresses.Add(new ProgressMultiBattle(q, new[]{
								new ProgressSpecialBattle(q, 1, "S", new[] { 12 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 13 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 14 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 15 }, true),
							}));
							break;
						case 958:   //|958|単|改白露型駆逐艦「山風改二」、奮戦す！|2-2、7-2-2、5-1、6-4ボスS勝利1回||条件：山風改二、江風改二、海風改二から2隻|
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 1, "S", new[] { 22 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 51 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 64 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 72 }, true, 2),
							}));
							break;
						case 961:   //|961|単|奮戦！精鋭「第十五駆逐隊」第一小隊|2-4、5-4、7-2-2ボスを各S勝利2回ずつ|条件：黒潮改二、親潮改二を編成に入れる|
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 2, "S", new[] { 24 }, true),
								new ProgressSpecialBattle(q, 2, "S", new[] { 54 }, true),
								new ProgressSpecialBattle(q, 2, "S", new[] { 72 }, true, 2),
							}));
							break;
						case 973:   //|973|５|日英米合同水上艦隊、抜錨せよ！|3-1、3-3、4-3、7-3-2ボスを各A勝利以上1回ずつ|条件：米+英艦艇3隻を編成に入れる、かつ空母を含まない|
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 1, "A", new[] { 31 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 33 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 43 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 73 }, true, 2),
							}));
							break;
						case 975:   //|975|５|精鋭「第十九駆逐隊」、全力出撃！|1-5、2-3、3-2、5-3ボスを各S勝利1回ずつ|条件：磯波改二、浦波改二、綾波改二、敷波改二を編成に入れる|
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 1, "S", new[] { 15 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 23 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 32 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 53 }, true),
							}));
							break;
						case 984:   //|984|単|【期間限定任務】14年目実りの秋、南瓜始め！|1-3, 1-4, 2-1 それぞれS勝利×2回|条件：鈴谷, 村雨, 夕立, 曙, 朧, 朝潮, 野分, 迅鯨, 長鯨から旗艦と随伴2(計3隻) |
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 2, "S", new[] { 13 }, true),
								new ProgressSpecialBattle(q, 2, "S", new[] { 14 }, true),
								new ProgressSpecialBattle(q, 2, "S", new[] { 21 }, true),
							}));
							break;
						case 985:   //|985|週|【期間限定任務】特務護衛戦隊、抜錨せよ！|1-2、1-5、2-2、2-3ボスを各S勝利1回ずつ|条件：村雨, 巻波, 早波, 浜波, 樫, 対馬, 鵜来, 稲木, 大泊, 迅鯨, 長鯨 朝日から3隻以上 |
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 1, "S", new[] { 12 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 15 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 22 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 23 }, true),
							}));
							break;
						case 986:   //|986|単|【期間限定任務】USS Trick or Treat！|2-1, 2-5, 3-1 それぞれS勝利×2回|条件：Indiana, Gambier Bay, Minneapolis, Tuscaloosa, Brooklyn, Johnston, Richard P.Leary から3隻以上|
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 2, "S", new[] { 21 }, true),
								new ProgressSpecialBattle(q, 2, "S", new[] { 25 }, true),
								new ProgressSpecialBattle(q, 2, "S", new[] { 31 }, true),
							}));
							break;
						case 987:   //|987|月|【期間限定任務】西方南瓜祭り!  Buono!|4-2, 4-3, 4-4 それぞれS勝利×1回|条件：Roma, 鈴谷, Maestrale, Grecale, Libeccio, Scirocco, Jervis, 村雨, 朧, 曙, Luigi Torelli, 伊47, 伊201から旗艦含め3隻以上
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 1, "S", new[] { 42 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 43 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 44 }, true),
							}));
							break;
						//============================ 1000～1099 ============================
						case 1002:  //|1002|単|【限定拡張作戦】南瓜祭り2026、北方作戦！|3-2, 3-4, 3-5 それぞれS勝利×1回|条件：Gambier Bay, 鈴谷, Minneapolis, Tuscaloosa, 阿武隈, 曙, 朧, 清霜, 樫, Johnston から旗艦含む3隻以上

							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 1, "S", new[] { 32 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 34 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 35 }, true),
							}));
							break;
						case 1005:  //|1005|１|精強「第七駆逐隊」緊急出動！|1-2、1-3、1-5、3-2ボスを各A勝利1回ずつ|条件：「朧改」「漣改」「曙改(二)」「潮改(二)」を編成に入れる|
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 1, "A", new[] { 12 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 13 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 15 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 32 }, true),
							}));
							break;
						case 1010:  //|1010|週|【期間限定任務】対潜掃討作戦|1-5 S勝利×3回,1-6×1回港到達|条件：(駆逐+海防)3|2024/05/01～2024/06/27
							if (DateTime.Now < new DateTime(2024, 6, 28))
							{
								Progresses.Add(new ProgressMultiBattle(q, new[] {
									new ProgressSpecialBattle(q, 3, "S", new[] { 15 }, true),
									new ProgressSpecialBattle(q, 1, "x", new[] { 16 }, true),
								}));
							}
							break;
						case 1011:  //|1011|週|【期間限定任務】精強海防艦、緊急近海防衛！|1-1, 1-2, 1-3, 1-5, 2-1 A勝利以上×1回|条件：海防3(旗艦含)|2024/05/01～2024/06/27
							if (DateTime.Now < new DateTime(2024, 6, 28))
							{
								Progresses.Add(new ProgressMultiBattle(q, new[] {
									new ProgressSpecialBattle(q, 1, "A", new[] { 11 }, true),
									new ProgressSpecialBattle(q, 1, "A", new[] { 12 }, true),
									new ProgressSpecialBattle(q, 1, "A", new[] { 13 }, true),
									new ProgressSpecialBattle(q, 1, "A", new[] { 15 }, true),
									new ProgressSpecialBattle(q, 1, "A", new[] { 21 }, true),
								}));
							}
							break;
						case 1012:  //|1012|５|鵜来型海防艦、静かな海を防衛せよ！|1-1S勝利3回、1-2, 1-5 A勝利2回以上|条件：鵜来型(旗艦), 海防1-3 (旗艦込最大4隻), 海防艦のみ|
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 3, "S", new[] { 11 }, true),
								new ProgressSpecialBattle(q, 2, "A", new[] { 12 }, true),
								new ProgressSpecialBattle(q, 2, "A", new[] { 15 }, true),
							}));
							break;
						case 1018:  //|1018|９|「第三戦隊」第二小隊、鉄底海峡へ！|5-1、5-3、5-4、5-5ボスを各A勝利1回ずつ|条件：「比叡」「霧島」駆逐2, 自由2|
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 1, "A", new[] { 51 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 53 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 54 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 55 }, true),
							}));
							break;
						case 1022:  //|1022|月|【期間限定任務】「三十二駆」月次戦闘哨戒！|2-3、4-1、5-1、7-1ボスを各S勝利1回ずつ|条件：玉波、涼波、藤波、早波、浜波から3, 自由2|2024/12/2～
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 1, "A", new[] { 23 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 71 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 41 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 51 }, true),
							}));
							break;
						case 1030:  //|1030|週|【期間限定任務】Fletcher級、哨戒任務！|1-3, 1-4, 2-4　それぞれS勝利×2回|条件：Fletcher級駆逐艦2,Northampton級かNew Orleans級1|2025/5/12～2025/5/30
							if (DateTime.Now < new DateTime(2025, 5, 31))
							{
								Progresses.Add(new ProgressMultiBattle(q, new[] {
									new ProgressSpecialBattle(q, 2, "S", new[] { 13 }, true),
									new ProgressSpecialBattle(q, 2, "S", new[] { 14 }, true),
									new ProgressSpecialBattle(q, 2, "S", new[] { 24 }, true),
								}));
							}
							break;
						case 1031:  //|1031|単|【初夏限定任務】北方海域 戦闘哨戒作戦2026|3-1, 3-2, 3-5 それぞれS勝利×2回|条件：榛名, Gambier Bay, Tuscaloosa, 夕張, 大井, 早波, 浜波, 薄雲, 朧, Thonburi, 宗谷 から旗艦含め3隻
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 2, "S", new[] { 31 }, true),
								new ProgressSpecialBattle(q, 2, "S", new[] { 32 }, true),
								new ProgressSpecialBattle(q, 2, "S", new[] { 35 }, true),
							}));
							break;
						case 1034:  //|1034|月|【夏季限定任務】夏の日の「朝日」護衛|1-2, 1-3, 1-4, 2-1それぞれS勝利×1回|条件：朝日[旗艦], 駆逐3 or 海防1
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 1, "S", new[] { 12 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 13 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 14 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 21 }, true),
							}));
							break;
						case 1035:  //|1035|月|【夏季限定任務】ソロモンの夏夜|5-1, 5-3, 5-4それぞれS勝利×1回|条件：旗艦に能代 or Atlanta or Richard P.Leary, 駆逐艦 x3
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 1, "S", new[] { 51 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 53 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 54 }, true),
							}));
							break;
						case 1038:  //|1038|単|【限定拡張作戦】Halloween、おかわり開始！|1-1, 1-3 それぞれS勝利×4回|条件：鈴谷, 曙, 朧, 樫, Johnston, Richard P.Leary, 朝日, 迅鯨, 長鯨, 瑞穂から旗艦含め4隻以上
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 4, "S", new[] { 11 }, true),
								new ProgressSpecialBattle(q, 4, "S", new[] { 13 }, true),
							}));
							break;
						case 1039:  //|1039|週|【期間限定任務】Halloween海上護衛隊出撃！|1-2, 1-4, 1-5それぞれS勝利×1回|条件：阿武隈, 樫, 朝潮, 巻波, 浜波, 対馬, 鵜来, 稲木, 能美, 第四号海防艦, 第三〇号海防艦, 第二十二号海防艦 から4隻

							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 1, "S", new[] { 12 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 14 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 15 }, true),
							}));
							break;
						case 1040:  //|1040|月|【限定拡張作戦】Halloween狼隊、夜の襲撃！|2-1, 2-2それぞれS勝利×2回|条件：Indiana, Tuscaloosa, 朧, 夕立, 野分, 早波, 熊野丸, 迅鯨改から旗艦と随伴2(計3隻)
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 2, "S", new[] { 21 }, true),
								new ProgressSpecialBattle(q, 2, "S", new[] { 22 }, true),
							}));
							break;
						case 1045:  //|1045|４|「吹雪改三」抜錨します！見てくださいっ！|7-5-3, 5-1, 5-3, 5-4, 5-5 それぞれS勝利?×1回|条件：吹雪改三/改三護(六式)旗艦、特I型2番艦
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 1, "S", new[] { 51 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 53 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 54 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 55 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 75 }, true, 3),
							}));
							break;
						case 1047:  //|1047|単|「涼波改二」ラバウルより抜錨せよ！|5-4, 5-5, 5-6 それぞれS勝利×2回|条件：涼波改二/補(旗艦)、「鳥海」「鈴谷」「最上」「能代」「玉波」「藤波」「早波」から2隻
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 2, "S", new[] { 54 }, true),
								new ProgressSpecialBattle(q, 2, "S", new[] { 55 }, true),
								new ProgressSpecialBattle(q, 2, "S", new[] { 56 }, true, 3),
							}));
							break;
						case 1048:  //|1048|月|【期間限定任務】戦略兵站物資、緊急輸送！|1-3, 1-4 それぞれA勝利以上×1回|条件：「補給or揚陸or水母or航戦」(旗艦), 「駆逐+海防」4以上
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 1, "A", new[] { 13 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 14 }, true),
							}));
							break;
						case 1049:  //|1049|月|【期間限定拡張作戦】戦略兵站物資、拡張輸送！|2-3, 7-5-2 それぞれA勝利以上×1回|条件：「補給or揚陸」(旗艦), 「駆逐+海防」3以上
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 1, "A", new[] { 23 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 75 }, true, 2),
							}));
							break;
						case 1050:  //|1050|９|「第九戦隊」抜錨！前線展開せよッ！|1-4, 2-1, 2-2, 2-3 それぞれS勝利以上×1回|条件：旗艦及び随伴艦に「北上改二／改三」及び「大井改二」、駆逐2
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 1, "S", new[] { 14 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 21 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 22 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 23 }, true),
							}));
							break;
						case 1051:  //|1051|８|改装「1YB3H」旗艦、敵中を突破せよ！|1-5, 2-3, 2-5, 4-3  それぞれA勝利以上×1回, 1-6終点到達|条件：「山城改二補」旗艦、随伴「扶桑」または「時雨」、さらに「最上」「満潮」「朝雲」「山雲」から2隻
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 1, "A", new[] { 15 }, true),
								new ProgressSpecialBattle(q, 1, "x", new[] { 16 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 23 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 25 }, true),
								new ProgressSpecialBattle(q, 1, "A", new[] { 43 }, true),
							}));
							break;
						case 1053:  //|1053|単|再編二十駆「天霧」「狭霧」南方へ展開せよ！|5-1, 5-3, 5-4, 5-6-3 それぞれS勝利×1回|条件：天霧改二/丁, 狭霧改二 を含む
							Progresses.Add(new ProgressMultiBattle(q, new[] {
								new ProgressSpecialBattle(q, 1, "S", new[] { 51 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 53 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 54 }, true),
								new ProgressSpecialBattle(q, 1, "S", new[] { 56 }, true, 3),
							}));
							break;
						//============================ 1100～1199 ============================
						case 1103:  //|1103|６|潜水艦強化兵装の量産|61cm三連装(酸素)魚雷x3を破棄し、開発資材60、九三式水中聴音機x2、13号対空電探改x2を所有|
							Progresses.Add(new ProgressDiscard(q, 3, true, new[] { 125 }, -1));
							break;
						case 1104:  //|1104|６|潜水艦電子兵装の量産|13号対空電探改x3を破棄し、開発資材100、九三式水中聴音機x2、22号対水上電探x2を所有|
							Progresses.Add(new ProgressDiscard(q, 3, true, new[] { 28 }, -1));
							break;
						case 1105:  //|1105|７|夏の格納庫整備＆航空基地整備|陸攻系x3廃棄、弾薬2800、九七式艦攻x4、天山x4を保有
							Progresses.Add(new ProgressDiscard(q, 3, true, new[] { 47 }));
							break;
						case 1106:  //|1106|単|精鋭三座水上偵察機隊の前線投入|秘書艦「由良改二」の第一スロットに零式水上偵察機11型乙★10を装備した状態で瑞雲x3、零式水上偵察機x3破棄、燃料1300、ボーキ1700、新型航空兵装資材x1、戦闘詳報x1、熟練搭乗員x3を保有
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 3, true, new[]{ 25 }, -1),
								new ProgressDiscard(q, 3, true, new[]{ 26 }, -1),
							}));
							break;
						case 1107:  //|1107|９|【鋼材輸出】基地航空兵力を増備せよ！|艦上戦闘機x2、艦上攻撃機x2を破棄、鋼材24000と開発資材10を保有
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 2, true, new[]{ 6 }),
								new ProgressDiscard(q, 2, true, new[]{ 8 }),
							}));
							break;
						case 1108:  //|1108|単|調整改良型「水中探信儀」の増産|秘書艦「山風改二(丁)」もしくは「時雨改二」の第一スロットに三式水中探信儀★10を装備した状態で九三式水中聴音機x2破棄、三式水中探信儀x2破棄、新型兵装資材x2＆開発資材x30＆ボーキ1300を保有
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 2, true, new[]{ 46 }, -1),
								new ProgressDiscard(q, 2, true, new[]{ 47 }, -1),
							}));
							break;
						case 1109:  //|1109|単|上陸作戦支援用装備の配備|秘書艦「神州丸」の第一スロットに大発戦車★10を装備した状態で7.7mm機銃x2、大発動艇x2を破棄、高速建造材x8、開発資材x10、鋼材800を保有
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 2, true, new[]{ 37 }, -1),
								new ProgressDiscard(q, 2, true, new[]{ 68 }, -1),
							}));
							break;
						case 1112:  //|1112|単|鎮守府「大掃除」祭り！|小口径主砲x4、中口径主砲x4、大口径主砲x4を破棄、ドラム缶x1、開発資材x10、鋼材1800を保有
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 4, true, new[]{ 1 }),
								new ProgressDiscard(q, 4, true, new[]{ 2 }),
								new ProgressDiscard(q, 4, true, new[]{ 3 }),
							}));
							break;
						case 1119:   //|1119|月|【期間限定】Halloweenの南瓜、食べりゅ？|(小口径主砲x8, 中口径主砲x9,  水上偵察機x9)廃棄, (九九式艦爆×10、九七式艦攻×10、家具コイン1031を準備)保有、南瓜イベント
							{
								Progresses.Add(new ProgressMultiDiscard(q, new[]{
									new ProgressDiscard(q, 9, true, new[]{ 1 }),
									new ProgressDiscard(q, 9, true, new[]{ 2 }),
									new ProgressDiscard(q, 9, true, new[]{ 10 }),
								}));
							}
							break;
						case 1120:  //|1120|12|【機種整理統合】新型戦闘機の量産計画|「艦上戦闘機」「艦上爆撃機」「艦上攻撃機」各x4を廃棄、「零式艦戦21型」x3「零式艦戦52型」x3ボーキサイト1800を保有
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 4, true, new[]{ 6 }),
								new ProgressDiscard(q, 4, true, new[]{ 7 }),
								new ProgressDiscard(q, 4, true, new[]{ 8 }),
							}));
							break;
						case 1121:  //|1121|単|【年末年始】鎮守府大掃除！良いお年を！|「小口径主砲」「中口径主砲」「水上偵察機」各x11を廃棄、「九六式艦戦」x8「九四式爆雷投射機」x5鋼材2500を保有
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 11, true, new[]{ 1 }),
								new ProgressDiscard(q, 11, true, new[]{ 2 }),
								new ProgressDiscard(q, 11, true, new[]{ 10 }),
							}));
							break;
						case 1123:  //|1123|１|改良三座水上偵察機の増備|秘書艦「利根改二」または「由良改二」に零式水上偵察機★10を装備した状態で九七式艦攻(九三一空)x2を破棄、ボーキ950、新型航空兵装資材x2、開発資材x35、熟練搭乗員x2を保有
							Progresses.Add(new ProgressDiscard(q, 2, true, new[] { 82 }, -1));
							break;
						case 1138:  //|1138|６|【高射装置量産】94式高射装置の追加配備|秘書艦に秋月型を配置し91式高射装置を4つ廃棄、ボーキ1300、鋼材480、高速建造材x4、開発資材x16を保有
							Progresses.Add(new ProgressDiscard(q, 4, true, new[] { 120 }, -1));
							break;
						case 1145:  //|1145|単|【工廠任務】伊号潜水艦装備の拡充|潜水を旗艦にし、第一スロに「零式水上偵察機☆4」を装備。九三式水中聴音機×4, 新型航空兵装資材1, 開発資材60, 新型兵装資材1 を準備、零式水上偵察機×8, 魚雷×15 を廃棄
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 8, true, new[]{ 25 }, -1),
								new ProgressDiscard(q, 15, true, new[]{ 5 }),
							}));
							break;
						case 1146:  //|1146|単|【年末年始】拡張大掃除&特別資源輸出-I|艦上爆撃機x8、艦上攻撃機x8、魚雷x16を廃棄、発煙装置(煙幕)x5、家具箱(小)x25、弾薬2025を準備
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 8, true, new[]{ 7 }),
								new ProgressDiscard(q, 8, true, new[]{ 8 }),
								new ProgressDiscard(q, 16, true, new[]{ 5 }),
							}));
							break;
						case 1147:  //|1147|単|【年末年始】拡張大掃除&特別資源輸出-II|大口径主砲8、中口径主砲16、水偵20を廃棄、13号対空電探8、21号対空電探4、鋼材2025を準備
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 8, true, new[]{ 3 }),
								new ProgressDiscard(q, 16, true, new[]{ 2 }),
								new ProgressDiscard(q, 20, true, new[]{ 10 }),
							}));
							break;
						case 1149:  //|1149|週|【期間限定任務】作戦後の不要装備等用途廃止|「高速建造材」x48を準備した上で、「中口径主砲」x8及び「魚雷」x8、「大口径主砲」x4を廃棄|2025/5/12～2025/5/30
							if (DateTime.Now < new DateTime(2025, 5, 31))
							{
								Progresses.Add(new ProgressMultiDiscard(q, new[]{
									new ProgressDiscard(q, 8, true, new[]{ 2 }),
									new ProgressDiscard(q, 8, true, new[]{ 5 }),
									new ProgressDiscard(q, 4, true, new[]{ 3 }),
								}));
							}
							break;
						case 1151:  //|1151|単|陸軍戦闘機及び海外戦闘機の増備|「水上偵察機」×14、「中口径主砲」×12、「艦上爆撃機」×10を廃棄し、「零式艦戦21型」×8「零式艦戦32型」×4, 開発資材36を準備
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 14, true, new[]{ 10 }),
								new ProgressDiscard(q, 12, true, new[]{ 2 }),
								new ProgressDiscard(q, 10, true, new[]{ 7 }),
							}));
							break;
						case 1154:  //|1154|単|【新型対潜兵装開発】対潜噴進爆雷砲の開発|Lv.96以上の駆逐を秘書艦にし、第一スロットに「三式爆雷投射機 集中配備」★MAX、第二スロットに「12cm単装砲」★6以上を装備。新型噴進装備開発資材3を準備。「三式水中探信儀」×6を廃棄
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 6, true, new[]{ 47 }, -1),
							}));
							break;
						case 1156:  //|1156|単|【重南瓜祭り拡張任務】大きいの収穫すりゅ？|「艦上爆撃機」×12「艦上攻撃機」×12「水上偵察機」×12を廃棄、新型航空兵装資材2、南瓜5、開発資材80を準備
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 12, true, new[]{ 7 }),
								new ProgressDiscard(q, 12, true, new[]{ 8 }),
								new ProgressDiscard(q, 12, true, new[]{ 10 }),
							}));
							break;
						case 1157:  //|1157|単|【重南瓜祭り拡張任務】対潜装備も整理整頓！|「九四式爆雷投射機」「三式爆雷投射機」「二式12cm迫撃砲改」各×6を廃棄、南瓜2, 12cm30連装噴進砲×3, 開発資材30を準備
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 6, true, new[]{ 44 }, -1),
								new ProgressDiscard(q, 6, true, new[]{ 45 }, -1),
								new ProgressDiscard(q, 6, true, new[]{ 346 }, -1),
							}));
							break;
						case 1160:  //|1160|単|【工廠任務】試製震電の艦戦型改二への改修|零式艦戦52型×5, 紫電改二×5を廃棄
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 5, true, new[]{ 21 }, -1),
								new ProgressDiscard(q, 5, true, new[]{ 55 }, -1),
							}));
							break;
						case 1161:  //|1161|単|【工廠任務】新装備運用のための工廠整備【壱】|旗艦に「飛龍改二/改三」を配備。弾薬8800を準備。艦戦×9, 艦爆×9, 艦攻×9, 爆雷兵装x8,機銃兵装x8, 中口径主砲x9, 大口径主砲x7を廃棄
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 9, true, new[]{ 6 }),
								new ProgressDiscard(q, 9, true, new[]{ 7 }),
								new ProgressDiscard(q, 9, true, new[]{ 8 }),
								new ProgressDiscard(q, 8, true, new[]{ 15 }),
								new ProgressDiscard(q, 8, true, new[]{ 21 }),
								new ProgressDiscard(q, 9, true, new[]{ 2 }),
								new ProgressDiscard(q, 7, true, new[]{ 3 }),
							}));
							break;
						case 1162:  //|1162|単|【工廠任務】新装備運用のための工廠整備【弐】|零式艦戦52型×6, 紫電一一型×4, 12.7cm連装高角砲×8, 46cm三連装砲x2を廃棄
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 6, true, new[]{ 21 }, -1),
								new ProgressDiscard(q, 4, true, new[]{ 201 }, -1),
								new ProgressDiscard(q, 8, true, new[]{ 10 }, -1),
								new ProgressDiscard(q, 2, true, new[]{ 9 }, -1),
							}));
							break;
						case 1164:  //|1164|単|【工廠任務】水雷戦隊新改装艦、改装準備！|玉波(旗艦)且つ、藤波, 北上を配備した艦隊で、新型兵装資材1、15.2cm連装砲4を準備(←廃棄しない)。三式爆雷投射機8、三式水中探信儀4、12.7cm連装高角砲8を廃棄
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 8, true, new[]{ 45 }, -1),
								new ProgressDiscard(q, 4, true, new[]{ 47 }, -1),
								new ProgressDiscard(q, 8, true, new[]{ 10 }, -1),
							}));
							break;
						case 1166:   //|1166|続：装備の改修強化1(失敗可)
							Progresses.Add(new ProgressImprovement(q, 1));
							break;
						case 1167:   //|1167|装備の改修集中強化3(失敗可)
							Progresses.Add(new ProgressImprovement(q, 3));
							break;
						case 1171:  //|1171|単|【限定拡張作戦】対潜装備の整理整頓！2026|九四式爆雷投射機×12、九五式爆雷×8、九三式水中聴音機×6を廃棄
							Progresses.Add(new ProgressMultiDiscard(q, new[]{
								new ProgressDiscard(q, 12, true, new[]{ 44 }, -1),
								new ProgressDiscard(q, 8, true, new[]{ 226 }, -1),
								new ProgressDiscard(q, 6, true, new[]{ 46 }, -1),
							}));
							break;
					}

					#endregion

				}

				// 進捗度にずれがあった場合補正する
				var p = Progresses[q.QuestID];
				if (p != null)
					p.CheckProgress(q);

			}

			LastUpdateTime = DateTime.Now;
			OnProgressChanged();

		}


		void BattleFinished(string apiname, dynamic data)
		{

			var bm = KCDatabase.Instance.Battle;
			var battle = bm.SecondBattle ?? bm.FirstBattle;

			var hps = battle.ResultHPs;
			if (hps == null)
				return;


			#region Slaughter

			var slaughterList = Progresses.Values.OfType<ProgressSlaughter>();

			for (int i = 0; i < 6; i++)
			{
				if (hps[Battle.BattleIndex.Get(Battle.BattleSides.EnemyMain, i)] <= 0)
				{
					var ship = battle.Initial.EnemyMembersInstance[i];
					if (ship == null)
						continue;

					foreach (var p in slaughterList)
						p.Increment(ship.ShipType);
				}

				if (bm.IsEnemyCombined && hps[Battle.BattleIndex.Get(Battle.BattleSides.EnemyEscort, i)] <= 0)
				{
					var ship = battle.Initial.EnemyMembersEscortInstance[i];
					if (ship == null)
						continue;

					foreach (var p in slaughterList)
						p.Increment(ship.ShipType);
				}
			}

			#endregion


			#region Battle

			foreach (var p in Progresses.Values.OfType<ProgressBattle>())
			{
				p.Increment(bm.Result.Rank, bm.Compass.MapAreaID * 10 + bm.Compass.MapInfoID, bm.Compass.EventID == 5);
			}

			foreach (var p in Progresses.Values.OfType<ProgressMultiBattle>())
			{
				p.Increment(bm.Result.Rank, bm.Compass.MapAreaID * 10 + bm.Compass.MapInfoID, bm.Compass.EventID == 5);
			}

			#endregion


			var pago = Progresses.Values.OfType<ProgressAGo>().FirstOrDefault();
			if (pago != null)
				pago.IncrementBattle(bm.Result.Rank, bm.Compass.EventID == 5);


			OnProgressChanged();
		}

		void PracticeFinished(string apiname, dynamic data)
		{

			foreach (var p in Progresses.Values.OfType<ProgressPractice>())
			{
				p.Increment(data.api_win_rank);
			}

			OnProgressChanged();
		}

		void ExpeditionCompleted(string apiname, dynamic data)
		{

			if ((int)data.api_clear_result == 0)
				return;     //遠征失敗

			FleetData fleet = KCDatabase.Instance.Fleet.Fleets.Values.FirstOrDefault(f => f.Members.Contains((int)data.api_ship_id[1]));

			int areaID = fleet.ExpeditionDestination;

			foreach (var p in Progresses.Values.OfType<ProgressExpedition>())
			{
				p.Increment(areaID);
			}
			foreach (var p in Progresses.Values.OfType<ProgressMultiExpedition>())
			{
				p.Increment(areaID);
			}

			OnProgressChanged();
		}


		void StartRepair(string apiname, dynamic data)
		{

			foreach (var p in Progresses.Values.OfType<ProgressDocking>())
			{
				p.Increment();
			}

			OnProgressChanged();
		}

		void Supplied(string apiname, dynamic data)
		{

			foreach (var p in Progresses.Values.OfType<ProgressSupply>())
			{
				p.Increment();
			}

			OnProgressChanged();
		}

		void EquipmentRemodeled(string apiname, dynamic data)
		{

			foreach (var p in Progresses.Values.OfType<ProgressImprovement>())
			{
				p.Increment();
			}

			OnProgressChanged();
		}



		void Modernized(string apiname, dynamic data)
		{

			if ((int)data.api_powerup_flag == 0) return;    //近代化改修失敗

			foreach (var p in Progresses.Values.OfType<ProgressModernization>())
			{
				p.Increment();
			}

			OnProgressChanged();
		}

		public void EquipmentDiscarded(string apiname, Dictionary<string, string> data)
		{

			var ids = data["api_slotitem_ids"].Split(",".ToCharArray()).Select(s => int.Parse(s));

			foreach (var p in Progresses.Values.OfType<ProgressDiscard>())
			{
				p.Increment(ids);
			}
			foreach (var p in Progresses.Values.OfType<ProgressMultiDiscard>())
			{
				p.Increment(ids);
			}

			OnProgressChanged();
		}

		void ShipDestructed(string apiname, dynamic data)
		{
			int amount = (data["api_ship_id"] as string).Split(",".ToCharArray()).Count();

			foreach (var p in Progresses.Values.OfType<ProgressDestruction>())
			{
				p.Increment(amount);
			}

			OnProgressChanged();
		}

		void ShipConstructed(string apiname, dynamic data)
		{
			foreach (var p in Progresses.Values.OfType<ProgressConstruction>())
			{
				p.Increment();
			}

			OnProgressChanged();
		}

		void EquipmentDeveloped(string apiname, dynamic data)
		{
			int trials = KCDatabase.Instance.Development.DevelopmentTrials;

			foreach (var p in Progresses.Values.OfType<ProgressDevelopment>())
			{
				for (int i = 0; i < trials; i++)
					p.Increment();
			}

			OnProgressChanged();
		}

		void StartSortie(string apiname, dynamic data)
		{
			foreach (var p in Progresses.Values.OfType<ProgressAGo>())
			{
				p.IncrementSortie();
			}

			OnProgressChanged();
		}

		private void NextSortie(string apiname, dynamic data)
		{
			var compass = KCDatabase.Instance.Battle.Compass;

			// 船団護衛成功イベント
			if (compass?.EventID == 8)
			{
				foreach (var p in Progresses.Values.OfType<ProgressBattle>())
				{
					p.Increment("x", compass.MapAreaID * 10 + compass.MapInfoID, compass.IsEndPoint);
				}

				foreach (var p in Progresses.Values.OfType<ProgressMultiBattle>())
				{
					p.Increment("x", compass.MapAreaID * 10 + compass.MapInfoID, compass.IsEndPoint);
				}

				OnProgressChanged();
			}
		}


		public void Clear()
		{
			Progresses.Clear();
			LastUpdateTime = DateTime.Now;
		}


		public QuestProgressManager Load()
		{
			return (QuestProgressManager)Load(DefaultFilePath);
		}

		public void Save()
		{
			Save(DefaultFilePath);
		}

		private void OnProgressChanged()
		{
			KCDatabase.Instance.Quest.OnQuestUpdated();
		}
	}

}

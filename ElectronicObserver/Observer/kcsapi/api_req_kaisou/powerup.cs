using ElectronicObserver.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectronicObserver.Observer.kcsapi.api_req_kaisou
{

	public class powerup : APIBase
	{

		public override void OnRequestReceived(Dictionary<string, string> data)
		{

			KCDatabase db = KCDatabase.Instance;


			db.Fleet.LoadFromRequest(APIName, data);

			bool destroysEquipments = data.ContainsKey("api_slot_dest_flag") ? (data["api_slot_dest_flag"] != "0") : true;
			bool usePumpkin = data.ContainsKey("api_limited_feed_type") && data["api_limited_feed_type"] != "0";

			// api_id_items の存在と内容をチェック
			if (!data.ContainsKey("api_id_items") || string.IsNullOrWhiteSpace(data["api_id_items"]))
			{
				Utility.ErrorReporter.SendErrorReport(new ArgumentException("api_id_items is missing or empty"), "Request の受信中にエラーが発生しました。 (powerup.OnRequestReceived: missing api_id_items)", APIName, "");
				try
				{
					base.OnRequestReceived(data);
				}
				catch (Exception)
				{
					//Utility.ErrorReporter.SendErrorReport(ex, "Request の受信中にエラーが発生しました。 (powerup.base.OnRequestReceived)", APIName, "");
				}
				return;
			}

			foreach (string idRaw in data["api_id_items"].Split(",".ToCharArray()))
			{
				if (string.IsNullOrWhiteSpace(idRaw))
					continue;

				if (!int.TryParse(idRaw, out int shipID))
				{
					//Utility.Logger.Add(3, $"除籍対象 ID の解析に失敗しました: '{idRaw}'");
					continue;
				}

				ShipData ship = null;
				try
				{
					ship = db.Ships[shipID];
				}
				catch (Exception)
				{
					// IDDictionary の実装により例外が出る可能性があるため守る
					ship = null;
				}

				if (ship == null)
				{
					//Utility.Logger.Add(3, $"除籍対象の艦船が見つかりませんでした。ID: {shipID}");
					// 見つからなければスキップ
					continue;
				}

				if (destroysEquipments)
				{
					// Slot が null の可能性も防ぐ
					if (ship.Slot != null)
					{
						for (int i = 0; i < ship.Slot.Count; i++)
						{
							if (ship.Slot[i] != -1)
								db.Equipments.Remove(ship.Slot[i]);
						}
					}
				}

				Utility.Logger.Add(2, ship.NameWithLevel + " を除籍しました。");
				db.Ships.Remove(shipID);
				db.UpdateEquipmentSnapshotForDestroy();

			}

			if (usePumpkin)
			{
				if (db.UseItems != null && db.UseItems.ContainsKey(96) && db.UseItems[96] != null)
				{
					db.UseItems[96].Count--;
				}
			}

			try
			{
				base.OnRequestReceived(data);
			}
			catch (Exception)
			{
				// 稀に出るエラーを何もせず素通り(エラーリポートのみ出力）
				//Utility.ErrorReporter.SendErrorReport(ex, "Request の受信中にエラーが発生しました。 (powerup.base.OnRequestReceived)", APIName, data.ContainsKey("api_id_items") ? data["api_id_items"] : "");
			}
		
		}


		public override void OnResponseReceived(dynamic data)
		{

			KCDatabase db = KCDatabase.Instance;

			var ship = db.Ships[(int)data.api_ship.api_id];


			if (ship != null)
			{

				if (Utility.Configuration.Config.Log.ShowSpoiler)
				{
					if ((int)data.api_powerup_flag == 0)
					{
						Utility.Logger.Add(2, ship.NameWithLevel + " の近代化改修に失敗しました。");

					}
					else
					{
						var updated_ship = new ShipData();
						updated_ship.LoadFromResponse(APIName, data.api_ship);

						StringBuilder sb = new StringBuilder();
						sb.Append(ship.NameWithLevel + " の近代化改修に成功しました。( ");

						var contents = new LinkedList<string>();


						int hp = updated_ship.HPMax - ship.HPMax;
						if (hp > 0)
							//ShipDataMasterに最大値がないパラメータだが、海防艦による改修で限界突破可能なので現在値+改修残りを表示する
							contents.AddLast(string.Format("耐久+{0}→{1}/{2}", hp, updated_ship.HPMax, updated_ship.HPMax + updated_ship.HPMaxRemain));

						int firepower = updated_ship.FirepowerBase - ship.FirepowerBase;
						if (firepower > 0)
							contents.AddLast(string.Format("火力+{0}→{1}/{2}", firepower, updated_ship.FirepowerBase, updated_ship.MasterShip.FirepowerMax));

						int torpedo = updated_ship.TorpedoBase - ship.TorpedoBase;
						if (torpedo > 0)
							contents.AddLast(string.Format("雷装+{0}→{1}/{2}", torpedo, updated_ship.TorpedoBase, updated_ship.MasterShip.TorpedoMax));

						int aa = updated_ship.AABase - ship.AABase;
						if (aa > 0)
							contents.AddLast(string.Format("対空+{0}→{1}/{2}", aa, updated_ship.AABase, updated_ship.MasterShip.AAMax));

						int armor = updated_ship.ArmorBase - ship.ArmorBase;
						if (armor > 0)
							contents.AddLast(string.Format("装甲+{0}→{1}/{2}", armor, updated_ship.ArmorBase, updated_ship.MasterShip.ArmorMax));

						int asw = updated_ship.ASWBase - ship.ASWBase;
						if (asw > 0)
							//Lv99以降も上がり続けるステータスかつ海防艦による改修で限界突破可能なので現在値+改修残りを表示する
							contents.AddLast(string.Format("対潜+{0}→{1}/{2}", asw, updated_ship.ASWBase, updated_ship.ASWBase + updated_ship.ASWRemain));

						int luck = updated_ship.LuckBase - ship.LuckBase;
						if (luck > 0)
							contents.AddLast(string.Format("運+{0}→{1}/{2}", luck, updated_ship.LuckBase, updated_ship.MasterShip.LuckMax));


						sb.Append(string.Join(", ", contents)).Append(" )");
						Utility.Logger.Add(2, sb.ToString());
					}
				}
				ship.LoadFromResponse(APIName, data.api_ship);
			}

			db.Fleet.LoadFromResponse(APIName, data.api_deck);


			base.OnResponseReceived((object)data);
		}



		public override bool IsRequestSupported => true;
		public override bool IsResponseSupported => true;


		public override string APIName => "api_req_kaisou/powerup";
	}



}

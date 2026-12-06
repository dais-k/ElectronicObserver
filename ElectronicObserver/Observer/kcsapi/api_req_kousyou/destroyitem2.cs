using ElectronicObserver.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectronicObserver.Observer.kcsapi.api_req_kousyou
{

	public class destroyitem2 : APIBase
	{


		public override void OnRequestReceived(Dictionary<string, string> data)
		{

			KCDatabase db = KCDatabase.Instance;

			// 削除処理が終わってからだと装備データが取れないため
			db.QuestProgress.EquipmentDiscarded(APIName, data);

			Dictionary<string, int> itemsDestroyed = new Dictionary<string, int>();

			foreach (int id in data["api_slotitem_ids"].Split(",".ToCharArray()).Select(str => int.Parse(str)))
			{
				EquipmentData equipment = db.Equipments[id];

				if (equipment == null)
					db.EquipmentSnapshotForDestroy.TryGetValue(id, out equipment);

				string name;

				if (equipment == null)
				{
					name = string.Format("不明な装備(ID: {0})", id);
					Utility.Logger.Add(3, string.Format("廃棄対象の装備情報が存在しません。ID: {0}", id));
				}
				else if (equipment.MasterEquipment == null)
				{
					name = string.Format("不明な装備(ID: {0})", id);
					Utility.Logger.Add(3, string.Format("装備マスターデータが存在しません。ID: {0}", id));
				}
				else
				{
					name = equipment.NameWithLevel;
				}

				itemsDestroyed.TryGetValue(name, out int amount);
				itemsDestroyed[name] = amount + 1;

				db.Equipments.Remove(id);
			}

			foreach (var item in itemsDestroyed)
			{
				Utility.Logger.Add(2, String.Format("{0}{1} を廃棄しました。", item.Key, item.Value > 1 ? " x " + item.Value : ""));
			}

			db.UpdateEquipmentSnapshotForDestroy();
			base.OnRequestReceived(data);
		}

		public override void OnResponseReceived(dynamic data)
		{

			KCDatabase.Instance.Material.LoadFromResponse(APIName, data);

			base.OnResponseReceived((object)data);
		}


		public override bool IsRequestSupported => true;
		public override bool IsResponseSupported => true;

		public override string APIName => "api_req_kousyou/destroyitem2";
	}

}

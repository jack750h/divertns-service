using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class DepotRepo
    {
        private readonly DataAccess db;

        public DepotRepo()
        {
            db = new DataAccess();
        }

        public List<Depot> GetDepotLocations()
        {
            List<Depot> info = new List<Depot>();

            DataTable dt = db.GetData("spGetDepots");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateDepotObj(row));
            }

            return info;
        }

        public Depot GetDepot(int depotID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@DepotID", SqlDbType.Int, 0, depotID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetDepot", parms);

            return PopulateDepotObj(dt.Rows[0]);
        }

        public List<QCInterval> GetQCIntervals()
        {
            List<QCInterval> info = new List<QCInterval>();

            DataTable dt = db.GetData("spGetQCIntervals");

            foreach(DataRow row in dt.Rows)
            {
                info.Add(new QCInterval{ QCIntervalID = Convert.ToInt32(row["QCIntervalID"]), QCIntervalName = row["QCIntervalName"].ToString() });
            }

            return info;
        }

        public bool EditDepot(Depot info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@DepotID", SqlDbType.Int, 0, info.DepotID, ParameterDirection.Input),
                new ParmStruct("@DepotCard", SqlDbType.VarChar, 0, info.DepotCard, ParameterDirection.Input),
                new ParmStruct("@DepotName", SqlDbType.VarChar, 0, info.DepotName, ParameterDirection.Input),
                new ParmStruct("@DepotAddress", SqlDbType.VarChar, 0, info.DepotAddress, ParameterDirection.Input),
                new ParmStruct("@DepotPhoneNumber", SqlDbType.VarChar, 0, info.DepotPhoneNumber, ParameterDirection.Input),
                new ParmStruct("@QCIntervalID", SqlDbType.Int, 0, info.QCIntervalID, ParameterDirection.Input)
            };

            return db.SendData("spEditDepot", parms) > 0;
        }

        public bool AddDepot(Depot info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@DepotCard", SqlDbType.VarChar, 0, info.DepotCard, ParameterDirection.Input),
                new ParmStruct("@DepotName", SqlDbType.VarChar, 0, info.DepotName, ParameterDirection.Input),
                new ParmStruct("@DepotAddress", SqlDbType.VarChar, 0, info.DepotAddress, ParameterDirection.Input),
                new ParmStruct("@DepotPhoneNumber", SqlDbType.VarChar, 0, info.DepotPhoneNumber, ParameterDirection.Input),
                new ParmStruct("@QCIntervalID", SqlDbType.Int, 0, info.QCIntervalID, ParameterDirection.Input)
            };

            return db.SendData("spAddDepot", parms) > 0;
        }

        public bool EnableDisableDepot(int depotID, bool value)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@DepotID", SqlDbType.Int, 0, depotID, ParameterDirection.Input),
                new ParmStruct("@Value", SqlDbType.Bit, 0, value, ParameterDirection.Input)
            };

            return db.SendData("spEnableDisableDepot", parms) > 0;
        }

        public bool DoesDepotCardExist(string depotCard)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@DepotCard", SqlDbType.VarChar, 0, depotCard, ParameterDirection.Input)
            };

            return Convert.ToInt32(db.GetValue("spDoesDepotCardExist", parms)) == 1;
        }

        private static Depot PopulateDepotObj(DataRow row)
        {
            return new Depot
            {
                DepotID = Convert.ToInt32(row["DepotID"]),
                DepotCard = row["DepotCard"].ToString(),
                DepotName = row["DepotName"].ToString(),
                DepotAddress = row["DepotAddress"].ToString(),
                DepotPhoneNumber = row["DepotPhoneNumber"].ToString(),
                QCIntervalID = Convert.ToInt32(row["QCIntervalID"]),
                QCIntervalName = row["QCIntervalName"].ToString(),
                Enabled = Convert.ToBoolean(row["Enabled"])
            };
        }
    }
}

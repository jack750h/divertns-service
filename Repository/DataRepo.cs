using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class DataRepo
    {
        private readonly DataAccess db;

        public DataRepo()
        {
            db = new DataAccess();
        }

        public List<Scanline> GetUnsentScanlines()
        {
            List<Scanline> info = new List<Scanline>();

            DataTable dt = db.GetData("spGetUnsentScanlines");

            foreach(DataRow row in dt.Rows)
            {
                info.Add(PopulateScanlineObj(row));
            }

            return info;
        }

        public List<QualityControl> GetUnsetQCScanlines()
        {
            List<QualityControl> info = new List<QualityControl>();

            DataTable dt = db.GetData("spGetUnsentQCScanlines");

            foreach(DataRow row in dt.Rows)
            {
                info.Add(PopulateQCScanlineObj(row));
            }

            return info;
        }

        public List<QCE> GetUnsetQCEScanlines()
        {
            List<QCE> info = new List<QCE>();

            DataTable dt = db.GetData("spGetUnsentQCEScanlines");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateQCEScanlineObj(row));
            }

            return info;
        }

        public List<Receiving> GetUnsentReceivingScanlines()
        {
            List<Receiving> info = new List<Receiving>();

            DataTable dt = db.GetData("spGetUnsentReceivingScanlines");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateReceivingObj(row));
            }

            return info;
        }

        public List<Shipping> GetUnsentShippingScanlines()
        {
            List<Shipping> info = new List<Shipping>();

            DataTable dt = db.GetData("spGetUnsentShippingScanlines");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateShippingObj(row));
            }

            return info;
        }

        public bool UpdateScanlineStatus(string tagNumber)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@TagNumber", SqlDbType.VarChar, 0, tagNumber, ParameterDirection.Input)
            };

            return db.SendData("spUpdateScanlineStatus", parms) > 0;
        }

        public bool UpdateReceivingScanlineStatus(string tagNumber)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@TagNumber", SqlDbType.VarChar, 0, tagNumber, ParameterDirection.Input)
            };

            return db.SendData("spUpdateReceivingScanlineStatus", parms) > 0;
        }

        public bool UpdateShippingScanlineStatus(string tagNumber)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@TagNumber", SqlDbType.VarChar, 0, tagNumber, ParameterDirection.Input)
            };

            return db.SendData("spUpdateShippingScanlineStatus", parms) > 0;
        }

        public bool UpdateQCScanlineStatus(string qcSeal)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@QCSeal", SqlDbType.VarChar, 0, qcSeal, ParameterDirection.Input)
            };

            return db.SendData("spUpdateQCScanlineStatus", parms) > 0;
        }

        public bool UpdateQCEScanlineStatus(string tagNumber)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@TagNumber", SqlDbType.VarChar, 0, tagNumber, ParameterDirection.Input)
            };

            return db.SendData("spUpdateQCEScanlineStatus", parms) > 0;
        }

        public void ArchiveSentRecords()
        {
            db.SendData("spArchiveSentRecords");
        }

        private static QualityControl PopulateQCScanlineObj(DataRow row)
        {
            return new QualityControl
            {
                ContainerNumber = row["Container"].ToString(),
                TagNumber = row["TagNumber"].ToString(),
                ProductID = row["ProductID"].ToString(),
                DepotCard = row["DepotCard"].ToString(),
                Date = row["Date"].ToString(),
                QCSeal = row["QCSeal"].ToString(),
                IDCard = row["IDCard"].ToString(),
                Quantity = row["Quantity"].ToString(),
                Time = row["Time"].ToString()
            };
        }

        private static Scanline PopulateScanlineObj(DataRow row)
        {
            return new Scanline
            {
                TagNumber = row["TagNumber"].ToString(),
                QCTagNumber = row["QCTagNumber"].ToString(),
                Prefix = row["Prefix"].ToString(),
                IDCode = row["IDCode"].ToString(),
                DriverInitials = row["DriverInitials"].ToString(),
                TrailerNumber = row["TrailerNumber"].ToString(),
                DepotCard = row["DepotCard"].ToString(),
                ProductID = row["ProductID"].ToString(),
                Quantity = row["Quantity"].ToString(),
                Container = row["Container"].ToString(),
                Date = row["Date"].ToString(),
                Time = row["Time"].ToString(),
                Type = row["Type"].ToString(),
                Rejected = Convert.ToBoolean(row["Rejected"]),
                Printed = Convert.ToBoolean(row["Printed"]),
                IsQC = Convert.ToBoolean(row["IsQC"])
            };
        }

        private static QCE PopulateQCEScanlineObj(DataRow row)
        {
            return new QCE
            {
                TagNumber = row["TagNumber"].ToString(),
                Prefix = row["Prefix"].ToString(),
                GoodCount = row["GoodCount"].ToString(),
                WrongProduct = row["WrongProduct"].ToString(),
                RejectCount = row["RejectCount"].ToString(),
                Product = row["Product"].ToString(),
                Date = row["Date"].ToString(),
                Time = row["Time"].ToString()
            };
        }

        private static Receiving PopulateReceivingObj(DataRow row)
        {
            return new Receiving
            {
                ID = Convert.ToInt32(row["ID"]),
                TagNumber = row["TagNumber"].ToString(),
                Prefix = row["Prefix"].ToString(),
                IDCode = row["IDCode"].ToString(),
                TrailerNumber = row["TrailerNumber"].ToString(),
                Container = row["Container"].ToString(),
                Date = row["Date"].ToString(),
                Time = row["Time"].ToString(),
                Printed = Convert.ToBoolean(row["Printed"])
            };
        }

        private static Shipping PopulateShippingObj(DataRow row)
        {
            return new Shipping
            {
                ID = Convert.ToInt32(row["ID"]),
                TagNumber = row["TagNumber"].ToString(),
                Prefix = row["Prefix"].ToString(),
                IDCode = row["IDCode"].ToString(),
                LCNumber = row["LCNumber"].ToString(),
                BOLNumber = row["BOLNumber"].ToString(),
                TrailerNumber = row["TrailerNumber"].ToString(),
                Container = row["Container"].ToString(),
                Date = row["Date"].ToString(),
                Time = row["Time"].ToString(),
                Printed = Convert.ToBoolean(row["Printed"])
            };
        }
    }
}

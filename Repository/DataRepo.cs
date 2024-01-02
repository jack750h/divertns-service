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

        public bool InsertScanline(Scanline info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@TagNumber", SqlDbType.VarChar, 50, info.TagNumber, ParameterDirection.Input),
                new ParmStruct("@QCTagNumber", SqlDbType.VarChar, 50, info.QCTagNumber, ParameterDirection.Input),
                new ParmStruct("@Prefix", SqlDbType.VarChar, 50, info.Prefix, ParameterDirection.Input),
                new ParmStruct("@IDCode", SqlDbType.VarChar, 50, info.IDCode, ParameterDirection.Input),
                new ParmStruct("@DriverInitials", SqlDbType.VarChar, 50, info.DriverInitials, ParameterDirection.Input),
                new ParmStruct("@TrailerNumber", SqlDbType.VarChar, 50, info.TrailerNumber, ParameterDirection.Input),
                new ParmStruct("@DepotCard", SqlDbType.VarChar, 50, info.DepotCard, ParameterDirection.Input),
                new ParmStruct("@ProductID", SqlDbType.VarChar, 50, info.ProductID, ParameterDirection.Input),
                new ParmStruct("@Quantity", SqlDbType.VarChar, 50, info.Quantity, ParameterDirection.Input),
                new ParmStruct("@Container", SqlDbType.VarChar, 50, info.Container, ParameterDirection.Input),
                new ParmStruct("@Date", SqlDbType.VarChar, 50, info.Date, ParameterDirection.Input),
                new ParmStruct("@Time", SqlDbType.VarChar, 50, info.Time, ParameterDirection.Input),
                new ParmStruct("@Type", SqlDbType.VarChar, 50, info.Type, ParameterDirection.Input),
                new ParmStruct("@Rejected", SqlDbType.Bit, 0, info.Rejected, ParameterDirection.Input),
                new ParmStruct("@Printed", SqlDbType.Bit, 0, info.Printed, ParameterDirection.Input),
                new ParmStruct("@IsQc", SqlDbType.Bit, 0, info.IsQC, ParameterDirection.Input)
            };

            return db.SendData("spInsertScanline", parms) > 0;
        }

        public bool InsertQC(QualityControl info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@Container", SqlDbType.VarChar, 50, info.ContainerNumber, ParameterDirection.Input),
                new ParmStruct("@TagNumber", SqlDbType.VarChar, 50, info.TagNumber, ParameterDirection.Input),
                new ParmStruct("@ProductID", SqlDbType.VarChar, 50, info.ProductID, ParameterDirection.Input),
                new ParmStruct("@DepotCard", SqlDbType.VarChar, 50, info.DepotCard, ParameterDirection.Input),
                new ParmStruct("@Date", SqlDbType.VarChar, 50, info.Date, ParameterDirection.Input),
                new ParmStruct("@QCSeal", SqlDbType.VarChar, 50, info.QCSeal, ParameterDirection.Input),
                new ParmStruct("@IDCard", SqlDbType.VarChar, 50, info.IDCard, ParameterDirection.Input),
                new ParmStruct("@Quantity", SqlDbType.VarChar, 50, info.Quantity, ParameterDirection.Input),
                new ParmStruct("@Time", SqlDbType.VarChar, 50, info.Time, ParameterDirection.Input)
            };

            return db.SendData("spInsertQCRecord", parms) > 0;
        }

        public List<Scanline> GetTodaysScanlines()
        {
            List<Scanline> info = new List<Scanline>();

            DataTable dt = db.GetData("spGetTodaysPickups");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateScanlineObj(row));
            }

            return info;
        }

        public List<Scanline> GetScanlinesByDriver(string idCard)
        {
            List<Scanline> info = new List<Scanline>();

            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@DriverID", SqlDbType.VarChar, 50, idCard, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetPickupsByDriver", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateScanlineObj(row));
            }

            return info;
        }

        public List<Scanline> GetScanlinesByDepot(string depotCard)
        {
            List<Scanline> info = new List<Scanline>();

            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@DepotCard", SqlDbType.VarChar, 50, depotCard, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetPickupsByDepot", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateScanlineObj(row));
            }

            return info;
        }

        public List<Scanline> GetScanlinesByDates(DateTime start, DateTime end)
        {
            List<Scanline> info = new List<Scanline>();

            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@Start", SqlDbType.DateTime, 0, start, ParameterDirection.Input),
                new ParmStruct("@End", SqlDbType.DateTime, 0, end, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetPickupsByDates", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateScanlineObj(row));
            }

            return info;
        }

        public List<Scanline> GetScanlinesByTagNumber(string tagNumber)
        {
            List<Scanline> info = new List<Scanline>();

            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@TagNumber", SqlDbType.VarChar, 50, tagNumber, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetPickupsByTagNumber", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateScanlineObj(row));
            }

            return info;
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
    }
}

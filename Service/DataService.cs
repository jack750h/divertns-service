using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Service
{
    public class DataService
    {
        private readonly DataRepo repo;

        public DataService()
        {
            repo = new DataRepo();
        }

        public bool InsertScanline(Scanline info)
        {
            return repo.InsertScanline(info);
        }

        public bool InsertQC(QualityControl info)
        {
            return repo.InsertQC(info);
        }

        public List<Scanline> GetTodaysScanlines()
        {
            return repo.GetTodaysScanlines();
        }

        public List<Scanline> GetScanlinesByDriver(string idCard)
        {
            return repo.GetScanlinesByDriver(idCard);
        }

        public List<Scanline> GetScanlinesByDepot(string depotCard)
        {
            return repo.GetScanlinesByDepot(depotCard);
        }

        public List<Scanline> GetScanlinesByDates(DateTime start, DateTime end)
        {
            return repo.GetScanlinesByDates(start, end);
        }

        public List<Scanline> GetScanlinesByTagNumber(string tagNumber)
        {
            return repo.GetScanlinesByTagNumber(tagNumber);
        }
    }
}

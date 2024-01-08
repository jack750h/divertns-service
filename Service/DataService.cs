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

        public List<Scanline> GetUnsentScanlines()
        {
            return repo.GetUnsentScanlines();
        }

        public List<QualityControl> GetUnsetQCScanlines()
        {
            return repo.GetUnsetQCScanlines();
        }

        public bool UpdateScanlineStatus(string tagNumber)
        {
            return repo.UpdateScanlineStatus(tagNumber);
        }

        public bool UpdateQCScanlineStatus(string qcSeal)
        {
            return repo.UpdateQCScanlineStatus(qcSeal);
        }

        public void ArchiveSentRecords()
        {
            repo.ArchiveSentRecords();
        }
    }
}

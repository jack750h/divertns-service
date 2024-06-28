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

        public List<Receiving> GetUnsentReceivingScanlines()
        {
            return repo.GetUnsentReceivingScanlines();
        }

        public List<Shipping> GetUnsentShippingScanlines()
        {
            return repo.GetUnsentShippingScanlines();
        }

        public List<QualityControl> GetUnsetQCScanlines()
        {
            return repo.GetUnsetQCScanlines();
        }

        public List<QCE> GetUnsetQCEScanlines()
        {
            return repo.GetUnsetQCEScanlines();
        }

        public bool UpdateScanlineStatus(string tagNumber)
        {
            return repo.UpdateScanlineStatus(tagNumber);
        }

        public bool UpdateReceivingScanlineStatus(string tagNumber)
        {
            return repo.UpdateReceivingScanlineStatus(tagNumber);
        }

        public bool UpdateShippingScanlineStatus(string tagNumber)
        {
            return repo.UpdateShippingScanlineStatus(tagNumber);
        }

        public bool UpdateQCScanlineStatus(string qcSeal)
        {
            return repo.UpdateQCScanlineStatus(qcSeal);
        }

        public bool UpdateQCEScanlineStatus(string tagNumber)
        {
            return repo.UpdateQCEScanlineStatus(tagNumber);
        }

        public void ArchiveSentRecords()
        {
            repo.ArchiveSentRecords();
        }
    }
}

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
    public class DepotService
    {
        private readonly DepotRepo repo;

        public DepotService()
        {
            repo = new DepotRepo();
        }

        public List<Depot> GetDepotLocations()
        {
            return repo.GetDepotLocations();
        }

        public Depot GetDepot(int depotID)
        {
            return repo.GetDepot(depotID);
        }

        public List<QCInterval> GetQCIntervals()
        {
            return repo.GetQCIntervals();
        }

        public bool EditDepot(Depot info)
        {
            return repo.EditDepot(info);
        }

        public bool AddDepot(Depot info)
        {
            return repo.AddDepot(info);
        }

        public bool EnableDisableDepot(int depotID, bool value)
        {
            return repo.EnableDisableDepot(depotID, value);
        }

        public bool DoesDepotCardExist(string depotCard)
        {
            return repo.DoesDepotCardExist(depotCard);
        }
    }
}

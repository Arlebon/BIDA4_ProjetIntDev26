using EntityToolbox;
using PIDJunior.DAL.Database;
using PIDJunior.DL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.DAL.Repositories
{
    public class GoodieTypeRepository: BaseRepository<GoodieType>
    {
        public GoodieTypeRepository(PIDJuniorContext context): base(context) { }
    }
}

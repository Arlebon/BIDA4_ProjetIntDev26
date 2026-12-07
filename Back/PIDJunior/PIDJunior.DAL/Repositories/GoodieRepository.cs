using EntityToolbox;
using PIDJunior.DAL.Database;
using PIDJunior.DL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.DAL.Repositories
{
    public class GoodieRepository: BaseRepository<Goodie>
    {
        public GoodieRepository(PIDJuniorContext context): base(context) { }
    }
}

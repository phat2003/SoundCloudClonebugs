using SoundCloudClone.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoundCloudClone.DataAccess.Repository.IRepository
{
    public interface ITrackRepository : IRepository<Track>
    {
        void Update(Track track);
    }
}

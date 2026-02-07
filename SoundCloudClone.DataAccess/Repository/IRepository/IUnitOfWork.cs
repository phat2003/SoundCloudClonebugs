using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoundCloudClone.DataAccess.Repository.IRepository
{
    public interface IUnitOfWork
    {
        ITrackRepository Track { get; }

        void Save();
    }
}

using SoundCloudClone.DataAccess.Data;
using SoundCloudClone.DataAccess.Repository.IRepository;
using SoundCloudClone.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoundCloudClone.DataAccess.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        public ITrackRepository Track { get; private set; } //thuộc tính Track kiểu ITrackRepository, chỉ có thể truy cập từ bên ngoài lớp này (chỉ đọc).

        private readonly ApplicationDbContext _db;//biến này chỉ được đọc(không được ghi hay làm gì khác).

        public UnitOfWork(ApplicationDbContext db) //gọi đến constructor của lớp cha Repository<T> để khởi tạo DbSet.
        {
            _db = db;// gán giá trị cho biến _db.
            Track = new TrackRepository(_db); //khởi tạo thuộc tính Track với một TrackRepository mới, truyền vào _db.
        }
        public void Save()
        {
            _db.SaveChanges(); //lưu các thay đổi vào cơ sở dữ liệu.
        }
    }
}

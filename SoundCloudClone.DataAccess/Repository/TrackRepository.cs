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
    public class TrackRepository : Repository<Track>, ITrackRepository
    {
        private readonly ApplicationDbContext _db;//biến này chỉ được đọc(không được ghi hay làm gì khác).

        public TrackRepository(ApplicationDbContext db) : base(db) //gọi đến constructor của lớp cha Repository<T> để khởi tạo DbSet.
        {
            _db = db;// gán giá trị cho biến _db.
        }
        public void Update(Track track)
        {
            var objFromDb = _db.Tracks.SingleOrDefault(a => a.Id == track.Id);//tìm một đối tượng Category trong cơ sở dữ liệu dựa trên Id của nó.
            if (objFromDb != null)//nếu tìm thấy đối tượng có Id trùng(ở đây ám chỉ có giá trị khác null(not null)) với Id của đối tượng product được truyền vào.
            {
                objFromDb.Title = track.Title;//cập nhật các thuộc tính của đối tượng objFromDb với các giá trị từ đối tượng product được truyền vào.
                objFromDb.ArtistName = track.ArtistName;
                objFromDb.Description = track.Description;
                objFromDb.UploadedAt = track.UploadedAt;
                if (track.FileUrl != null)//nếu ImageUrl của đối tượng product không phải là null(thông tin hình ảnh có thay đổi).
                {
                    objFromDb.FileUrl = track.FileUrl;//cập nhật ImageUrl của objFromDb với giá trị mới từ product.
                }
                if (track.CoverArtUrl != null)//nếu ImageUrl của đối tượng product không phải là null(thông tin hình ảnh có thay đổi).
                {
                    objFromDb.CoverArtUrl = track.CoverArtUrl;//cập nhật ImageUrl của objFromDb với giá trị mới từ product.
                }
            }
        }
    }
}

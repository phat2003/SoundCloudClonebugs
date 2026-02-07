using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NuGet.Packaging.Signing;
using SoundCloudClone.DataAccess.Data;
using SoundCloudClone.DataAccess.Repository.IRepository;
using SoundCloudClone.Models;
using SoundCloudClone.Models.ViewModel;

namespace SoundCloudClone.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TrackController : Controller
    {
        public readonly IUnitOfWork _unitOfWork;
        private IWebHostEnvironment _webHostEnvironment;
        public TrackController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
        }
        public IActionResult Index()
        {
            IEnumerable<Track> objTrackList = _unitOfWork.Track.GetAll();
            return View(objTrackList);
        }

        public IActionResult Upsert(int? id)
        {
            TrackVM trackVM = new TrackVM();
            trackVM.track = new Track();
            

            if (id == null || id == 0)//nếu id null hoặc = 0 thì trả về notfound (không tìm thấy).
            {
                //Create product
                return View(trackVM);//mỗi lần tạo sản phẩm xong là return về View là product
            }
            else
            {
                //Update product
                trackVM.track = _unitOfWork.Track.GetFirstOrDefault(u => u.Id ==id);

            }


            return View(trackVM);//trả về view dù cho có đáp ứng 2 điều kiện trên hay không.
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(TrackVM trackobj, IFormFile? fileurl,IFormFile? imageurl)
        {
            if (ModelState.IsValid)
            {
                //upload images
                string wwwRootPath = _webHostEnvironment.WebRootPath;
                if (fileurl != null)
                {
                    string audiofileName = Guid.NewGuid().ToString();
                    var audiouploads = Path.Combine(wwwRootPath, @"audios\tracks\");
                    
                    
                    var extension = Path.GetExtension(fileurl.FileName);
                    if (trackobj.track.FileUrl != null)
                    {
                        //this is an edit and we need to remove old image
                        var oldImagePath = Path.Combine(wwwRootPath, trackobj.track.FileUrl.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }
                    using (var fileStreams = new FileStream(Path.Combine(audiouploads, audiofileName + extension), FileMode.Create))
                    {
                        fileurl.CopyTo(fileStreams);
                    }
                    trackobj.track.FileUrl = @"audios\tracks\" + audiofileName + extension;

                    

                }

                if (imageurl != null)
                {
                    string imgfileName = Guid.NewGuid().ToString();
                    var imgextension = Path.GetExtension(imageurl.FileName);
                    var coverartuploads = Path.Combine(wwwRootPath, @"images\coverarts\");
                    if (trackobj.track.CoverArtUrl != null)
                    {
                        //this is an edit and we need to remove old image
                        var oldImagePath = Path.Combine(wwwRootPath, trackobj.track.CoverArtUrl.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }
                    using (var fileStreams = new FileStream(Path.Combine(coverartuploads, imgfileName + imgextension), FileMode.Create))
                    {
                        imageurl.CopyTo(fileStreams);
                    }
                    trackobj.track.CoverArtUrl = @"images\coverarts\" + imgfileName + imgextension;
                }    
                if (trackobj.track.Id == 0)
                {
                    _unitOfWork.Track.Add(trackobj.track);
                }
                else
                {
                    _unitOfWork.Track.Update(trackobj.track);
                }

                _unitOfWork.Save();
                TempData["Sucess"] = "Product create sucessfully";
                return RedirectToAction("index");
            }
            return View(trackobj);
        }
        #region API_CALLS
        [HttpGet]
        public IActionResult GetAll()
        {
            var productList = _unitOfWork.Track.GetAll();
            return Json(new { data = productList });
        }
        //[HttpDelete]
        //[ValidateAntiForgeryToken]//lệnh này dùng để chống giả mạo về method này
        //public IActionResult DeletePost(int? id)
        //{
        //    var obj = _unitOfWork.Track.GetFirstOrDefault(u => u.Id == id);

        //    if (obj == null)
        //    {
        //        return NotFound();
        //    }
        //    else
        //    {
        //        if (obj.CoverArtUrl != null)
        //        {
        //            string wwwRootPath = _webHostEnvironment.WebRootPath;
        //            //this is an edit and we need to remove old image
        //            var oldImagePath = Path.Combine(wwwRootPath, obj.CoverArtUrl.TrimStart('\\'));
        //            if (System.IO.File.Exists(oldImagePath))
        //            {
        //                System.IO.File.Delete(oldImagePath);
        //            }
        //        }
        //        _unitOfWork.Track.Remove(obj);
        //        _unitOfWork.Save();

        //        return Json(new { sucess = true, message = "Delete Successful" });
        //    }


        //    return View(obj);
        //}
        #endregion
    }
}

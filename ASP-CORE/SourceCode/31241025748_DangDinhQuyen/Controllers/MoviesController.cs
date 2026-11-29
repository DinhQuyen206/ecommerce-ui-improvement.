using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _31241025748_DangDinhQuyen.Data;
using _31241025748_DangDinhQuyen.Extension;
using _31241025748_DangDinhQuyen.Models;
using System.Text;

namespace _31241025748_DangDinhQuyen.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        public MoviesController(
            ApplicationDbContext context,
            IWebHostEnvironment env,
            IConfiguration config)
        {
            _context = context;
            _env = env;
            _config = config;
        }


        private async Task<string> SaveImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return null;

            var ext = Path.GetExtension(file.FileName)
                .ToLowerInvariant();

            if (!new[] {
        ".jpg", ".jpeg", ".png", ".gif", ".webp"
    }.Contains(ext))
                return null;

            var folder = Path.Combine(
                _env.WebRootPath, "images"
            );

            Directory.CreateDirectory(folder);

            var fileName =
                Guid.NewGuid().ToString("N") + ext;

            using var stream = System.IO.File.Create(
                Path.Combine(folder, fileName)
            );

            await file.CopyToAsync(stream);

            return "/images/" + fileName;
        }

        // GET: Movies
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Movies.Include(m => m.GenreObj);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name");
            return View();
        }

        // POST: Movies/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie)
        {
            if (ModelState.IsValid)
            {
                // Lưu ảnh, nếu không có thì dùng ảnh mặc định
                movie.PicturePath =
                    await SaveImageAsync(movie.PictureUpload)
                    ?? "/images/no-image.jpg";

                _context.Add(movie);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["GenreID"] = new SelectList(
                _context.Genres,
                "ID",
                "Name",
                movie.GenreID
            );

            return View(movie);
        }


        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // POST: Movies/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movie movie)
        {
            if (id != movie.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var newPath =
                        await SaveImageAsync(movie.PictureUpload);

                    if (newPath != null)
                    {
                        movie.PicturePath = newPath;
                    }
                    else if (string.IsNullOrEmpty(movie.PicturePath))
                    {
                        movie.PicturePath = "/images/no-image.jpg";
                    }

                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovieExists(movie.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["GenreID"] = new SelectList(
                _context.Genres,
                "ID",
                "Name",
                movie.GenreID
            );

            return View(movie);
        }


        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.ID == id);
        }

        public ActionResult AddToCart(int id)
        {
            // Kiểm tra phim có tồn tại không
            var movie = _context.Movies
                .Where(x => x.ID == id)
                .FirstOrDefault();

            if (movie == null)
            {
                return RedirectToAction("Index");
            }

            // Lấy giỏ hàng từ Session
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

            // Kiểm tra phim đã có trong giỏ chưa
            var chiTietHoaDon = hoaDon.ChiTietHoaDons
                .Where(x => x.MaMovie == id)
                .FirstOrDefault();

            if (chiTietHoaDon == null)
            {
                // Chưa có thì thêm phim mới
                chiTietHoaDon = new ChiTietHoaDon();

                chiTietHoaDon.MaMovie = id;
                chiTietHoaDon.MovieObj = movie;
                chiTietHoaDon.SoLuong = 1;

                hoaDon.ChiTietHoaDons.Add(chiTietHoaDon);
            }
            else
            {
                // Đã có thì tăng số lượng
                chiTietHoaDon.SoLuong++;
            }

            // Tính tổng tiền
            hoaDon.TongTien = hoaDon.ChiTietHoaDons
                .Sum(x => x.SoLuong * x.MovieObj.Price);

            // Lưu giỏ hàng vào Session
            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);

            return View(hoaDon);
        }

        public ActionResult RemoveFromCart(int maMovies)
        {
            // Lấy giỏ hàng từ Session
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

            // Tìm phim cần xóa
            var chiTietHoaDon = hoaDon.ChiTietHoaDons
                .Where(x => x.MaMovie == maMovies)
                .FirstOrDefault();

            // Nếu tồn tại thì xóa khỏi giỏ hàng
            if (chiTietHoaDon != null)
            {
                hoaDon.ChiTietHoaDons.Remove(chiTietHoaDon);
            }

            // Tính lại tổng tiền
            hoaDon.TongTien = hoaDon.ChiTietHoaDons
                .Sum(x => x.SoLuong * x.MovieObj.Price);

            // Cập nhật Session
            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);

            // Quay về trang giỏ hàng
            return View("AddToCart", hoaDon);
        }

        [HttpGet]
        public IActionResult Checkout()
        {
            return View(new ShippingDetail());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(ShippingDetail detail)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

            if (hoaDon.ChiTietHoaDons.Count == 0)
            {
                ModelState.AddModelError("", "Giỏ hàng đang trống!");
            }

            if (!ModelState.IsValid)
            {
                return View(detail);
            }

            // Đọc giá sản phẩm hiện tại từ database
            var ids = hoaDon.ChiTietHoaDons
                .Select(x => x.MaMovie)
                .Distinct()
                .ToList();

            var movies = await _context.Movies
                .Where(x => ids.Contains(x.ID))
                .ToDictionaryAsync(x => x.ID);

            if (movies.Count != ids.Count)
            {
                ModelState.AddModelError(
                    "", "Có sản phẩm không còn tồn tại.");
                return View(detail);
            }

            var order = new HoaDon
            {
                NgayLap = DateTime.Now,
                TongTien = 0
            };

            foreach (var item in hoaDon.ChiTietHoaDons)
            {
                order.ChiTietHoaDons.Add(new ChiTietHoaDon
                {
                    MaMovie = item.MaMovie,
                    SoLuong = item.SoLuong
                });

                order.TongTien +=
                    movies[item.MaMovie].Price * item.SoLuong;
            }

            // Lưu hóa đơn và thông tin người nhận
            _context.HoaDons.Add(order);
            _context.ShippingDetails.Add(detail);

            await _context.SaveChangesAsync();

            // Tạo nội dung email
            var body = new StringBuilder();

            body.AppendLine("<h2>Xác nhận đơn hàng</h2>");
            body.AppendLine("<p>Cảm ơn bạn đã đặt hàng!</p>");
            body.AppendLine("<ul>");

            foreach (var item in hoaDon.ChiTietHoaDons)
            {
                var movie = movies[item.MaMovie];

                body.AppendLine(
                    $"<li>{item.SoLuong} x " +
                    $"{System.Net.WebUtility.HtmlEncode(movie.Title)} " +
                    $"- {movie.Price:N0} VNĐ</li>");
            }

            body.AppendLine("</ul>");

            body.AppendLine(
                $"<p><b>Tổng tiền:</b> {order.TongTien:N0} VNĐ</p>");

            body.AppendLine(
                $"<p>Người nhận: " +
                $"{System.Net.WebUtility.HtmlEncode(detail.Name)}</p>");

            body.AppendLine(
                $"<p>Địa chỉ: " +
                $"{System.Net.WebUtility.HtmlEncode(detail.Address)}</p>");

            // Lấy cấu hình email
            var gmail = _config["Email:Address"];
            var appPassword = _config["Email:AppPassword"];

            // Gửi email xác nhận
            if (!string.IsNullOrWhiteSpace(gmail) &&
                !string.IsNullOrWhiteSpace(appPassword))
            {
                var sent = await EmailServiceNew.SendMailGoogleSmtp(
                    gmail,
                    detail.Email,
                    "Xác nhận đơn hàng",
                    body.ToString(),
                    gmail,
                    appPassword
                );

                if (!sent)
                {
                    Console.WriteLine(
                        "Đơn hàng đã lưu nhưng gửi email thất bại.");
                }
            }

            // Xóa giỏ hàng sau khi đặt hàng
            HttpContext.Session.Remove("HoaDon");

            return View("CheckoutCompleted");
        }

    }

}

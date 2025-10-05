using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using QRCoder;
using GradeX.Application.Common.Interfaces;

namespace GradeX.Infrastructure.Services
{
    public class QRCodeService : IQRCodeService
    {
        private readonly IWebHostEnvironment _env;

        public QRCodeService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public string GenerateQRCodeUrl(string text, string licenseType, string name)
        {
            using var qrGenerator = new QRCodeGenerator();
            using var qrData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);

            PngByteQRCode qrCode = new PngByteQRCode(qrData);
            byte[] qrCodeAsPngByteArr = qrCode.GetGraphic(20);

            var stream = new MemoryStream(qrCodeAsPngByteArr);

            IFormFile file = new FormFile(stream, 0, qrCodeAsPngByteArr.Length, name, "png");

            string path = Path.Combine(_env.WebRootPath, "QRcodes", licenseType, name);

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            var newFileName = file.Name + "." + file.FileName.Split(".").Last();

            using (FileStream fileStream = new FileStream(Path.Combine(path, newFileName), FileMode.Create))
            {
                file.CopyTo(fileStream);
            }

            // Return the public URL
            return ("QRcodes/" + licenseType + "/" + name + "/" + newFileName);
        }
    }
}
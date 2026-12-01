using Application.Interfaces.ImageProcessor;
using Domain.Model.Common;
using Microsoft.Extensions.Logging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Processing;

namespace Infrastructure.Services.ImageProcessor;

public class ImageProcessor(ILogger<ImageProcessor> logger): IImageProcessor
{
    private const int _imageWidth = 512;
    private const int _imageHeight = 512;
    private const int _imageQuality = 90;

    public async Task<Result<Stream>> ProcessAsync(Stream stream, CancellationToken cancellationToken)
    {
        try
        {
            using Image image = await Image.LoadAsync(stream, cancellationToken);

            if (image.Width > _imageWidth || image.Height > _imageHeight)
            {
                image.Mutate(x => x.Resize(
                    new ResizeOptions
                    {
                        Mode = ResizeMode.Max,
                        Size = new Size(_imageWidth, _imageHeight)
                    }));
            }
            
            var jpegStream = new MemoryStream();
            await image.SaveAsJpegAsync(jpegStream, new JpegEncoder
            {
                Quality = _imageQuality
            }, cancellationToken);

            jpegStream.Position = 0;
            
            return Result<Stream>.Success(jpegStream);
        }
        catch (UnknownImageFormatException ex)
        {
            logger.LogError(ex, "Неподдерживаемый формат изображения");
            return Result<Stream>.Failure("Неподдерживаемый формат изображения");
        }
        catch (InvalidImageContentException ex)
        {
            logger.LogError(ex, "Файл изображения поврежден");
            return Result<Stream>.Failure("Файл изображения поврежден");
        }
    }
}
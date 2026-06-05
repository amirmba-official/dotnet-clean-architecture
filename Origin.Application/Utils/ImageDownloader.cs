using System;
using System.Collections.Generic;
using System.Text;

namespace Origin.Application.Utils;

public static class ImageDownloader
{
    public static async Task<byte[]> DownloadImageAsBytes(string url)
    {
        using (HttpClient client = new HttpClient())
        {
            return await client.GetByteArrayAsync(url);
        }
    }
}

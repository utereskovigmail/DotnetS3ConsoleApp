using Amazon.S3;
using Amazon.S3.Model;

class Program
{
    static async Task Main(string[] args)
    {
        var s3Client = new AmazonS3Client(Amazon.RegionEndpoint.EUCentral1);

        while (true)
        {
            Console.WriteLine("\n1. Create Bucket");
            Console.WriteLine("2. List Buckets");
            Console.WriteLine("3. Upload File");
            Console.WriteLine("4. Download File");
            Console.WriteLine("5. List Files in Bucket");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an option: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    await CreateBucket(s3Client);
                    break;
                case "2":
                    await ListBuckets(s3Client);
                    break;
                case "3":
                    await UploadFile(s3Client);
                    break;
                case "4":
                    await DownloadFile(s3Client);
                    break;
                case "5":
                    await ShowFiles(s3Client);
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    static async Task CreateBucket(AmazonS3Client client)
    {
        Console.Write("Enter bucket name: ");
        string bucketName = Console.ReadLine();
        try
        {
            var response = await client.PutBucketAsync(new PutBucketRequest
            {
                BucketName = bucketName
            });
            Console.WriteLine($"Bucket '{bucketName}' created successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static async Task ListBuckets(AmazonS3Client client)
    {
        var response = await client.ListBucketsAsync();
        Console.WriteLine("Buckets:");
        foreach (var bucket in response.Buckets)
        {
            Console.WriteLine($"- {bucket.BucketName}");
        }
    }

    static async Task UploadFile(AmazonS3Client client)
    {
        Console.Write("Enter bucket name: ");
        string bucketName = Console.ReadLine();
        Console.Write("Enter local file path: ");
        string filePath = Console.ReadLine();
        Console.Write("Enter key name in S3: ");
        string key = Console.ReadLine();

        try
        {
            var putRequest = new PutObjectRequest
            {
                BucketName = bucketName,
                Key = key,
                FilePath = filePath
            };
            await client.PutObjectAsync(putRequest);
            Console.WriteLine("File uploaded successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static async Task DownloadFile(AmazonS3Client client)
    {
        Console.Write("Enter bucket name: ");
        string bucketName = Console.ReadLine();
        Console.Write("Enter key name in S3: ");
        string key = Console.ReadLine();
        Console.Write("Enter local path to save file: ");
        string savePath = Console.ReadLine();

        try
        {
            var response = await client.GetObjectAsync(bucketName, key);
            await response.WriteResponseStreamToFileAsync(savePath, false, CancellationToken.None);
            Console.WriteLine("File downloaded successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static async Task ShowFiles(AmazonS3Client client)
    {
        Console.Write("Enter bucket name: ");
        string bucketName = Console.ReadLine();
        try
        {
            var request = new ListObjectsV2Request
            {
                BucketName = bucketName
            };

            var response = await client.ListObjectsV2Async(request);

            if (response.S3Objects.Count == 0)
            {
                Console.WriteLine("Bucket is empty.");
                return;
            }

            Console.WriteLine("\nFiles in bucket:");
            foreach (var obj in response.S3Objects)
            {
                Console.WriteLine($"- {obj.Key} ({obj.Size} bytes)");
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}
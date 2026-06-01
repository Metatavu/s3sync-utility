using CommandLine;
using System;
using System.Net.Http;
using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.Runtime;
using System.Threading.Tasks;

namespace S3Sync
{
    class Program
    {
        const string DefaultSharedBucketName = "etra-cloud-user-imports-prod";

        public class Options
        {
            [Option('r', "region", Default = "eu-central-1", HelpText = "AWS Region to use, defaults to eu-central-1")]
            public string Region { get; set; }

            [Option('d', "destination", Required = true, HelpText = "Destination key inside customer folder. Without leading /")]
            public string Destination { get; set; }

            [Option('b', "bucket", Required = true, HelpText = "Customer folder in shared S3 bucket. Without leading /")]
            public string Bucket { get; set; }

            [Option("shared-bucket", Default = DefaultSharedBucketName, HelpText = "Shared S3 bucket name")]
            public string SharedBucket { get; set; }

            [Option('s', "source", Required = true, HelpText = "Source file path")]
            public string Source { get; set; }

            [Option('i', "id", Required = true, HelpText = "AWS access key id")]
            public string AccessKey { get; set; }

            [Option('p', "secret", Required = true, HelpText = "AWS access key secret")]
            public string AccessSecret { get; set; }
        }
        static async Task Main(string[] args)
        {
            await Parser.Default.ParseArguments<Options>(args)
                .WithParsedAsync(async options =>
                {
                    try
                    {
                        RegionEndpoint region = RegionEndpoint.GetBySystemName(options.Region);
                        AWSCredentials credentials = new BasicAWSCredentials(options.AccessKey, options.AccessSecret);
                        AmazonS3Client client = new AmazonS3Client(credentials, region);
                        PutObjectRequest request = new PutObjectRequest
                        {
                            BucketName = options.SharedBucket,
                            Key = BuildObjectKey(options.Bucket, options.Destination),
                            FilePath = options.Source
                        };

                        PutObjectResponse response = await client.PutObjectAsync(request);
                        if (!new HttpResponseMessage(response.HttpStatusCode).IsSuccessStatusCode)
                        {
                            throw new Exception($"Error during s3 upload, received status {response.HttpStatusCode}");
                        }
                        Console.WriteLine("File uploaded successfully.");
                    } 
                    catch (AmazonS3Exception e)
                    {
                        Console.WriteLine($"S3 upload failed: {e.Message}");
                        Console.WriteLine(e.StackTrace);
                    }
                });
        }

        static string BuildObjectKey(string bucket, string destination)
        {
            string normalizedBucket = bucket.Trim('/');
            string normalizedDestination = destination.TrimStart('/');

            if (string.IsNullOrWhiteSpace(normalizedBucket))
            {
                throw new Exception("Bucket cannot be empty");
            }

            if (string.IsNullOrWhiteSpace(normalizedDestination))
            {
                throw new Exception("Destination cannot be empty");
            }

            return $"{normalizedBucket}/{normalizedDestination}";
        }
    }
}
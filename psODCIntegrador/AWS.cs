using System.IO;
using Amazon;
using Amazon.S3;
using Amazon.S3.Model;

namespace psODCIntegrador;

public class AWS
{
	public PutObjectResponse AddObject(string bucketName, string fileName, Stream fileStream)
	{
		AmazonS3Config clientConfig = new AmazonS3Config
		{
			RegionEndpoint = RegionEndpoint.SAEast1
		};
		AmazonS3Client amazonS3Client = new AmazonS3Client("REDACTED_AWS_KEY", "REDACTED_AWS_SECRET", clientConfig);
		PutObjectRequest request = new PutObjectRequest
		{
			BucketName = bucketName,
			Key = fileName,
			InputStream = fileStream,
			CannedACL = S3CannedACL.NoACL
		};
		return amazonS3Client.PutObjectAsync(request).Result;
	}

	public GetObjectResponse GetObject(string bucketName, string fileName)
	{
		AmazonS3Config clientConfig = new AmazonS3Config
		{
			RegionEndpoint = RegionEndpoint.SAEast1
		};
		AmazonS3Client amazonS3Client = new AmazonS3Client("REDACTED_AWS_KEY", "REDACTED_AWS_SECRET", clientConfig);
		return amazonS3Client.GetObject(bucketName, fileName);
	}

	public ListObjectsResponse ListObject(string bucketName, string prefix)
	{
		AmazonS3Config clientConfig = new AmazonS3Config
		{
			RegionEndpoint = RegionEndpoint.SAEast1
		};
		AmazonS3Client amazonS3Client = new AmazonS3Client("REDACTED_AWS_KEY", "REDACTED_AWS_SECRET", clientConfig);
		return amazonS3Client.ListObjects(bucketName);
	}
}

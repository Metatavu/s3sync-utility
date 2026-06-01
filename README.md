# S3 Upload utility

Uploads a local file to the shared ETRA Cloud user import bucket under a customer specific folder

### Usage:

```
S3Sync.exe

-r, --region         (Default: eu-central-1) AWS Region to use, defaults to eu-central-1

-d, --destination    Required. Destination key inside customer folder. Without leading /

-b, --bucket         Required. Customer folder in shared S3 bucket. Without leading /

--shared-bucket      (Default: etra-cloud-user-imports-prod) Shared S3 bucket name

-s, --source         Required. Source file path

-i, --id             Required. AWS access key id

-p, --secret         Required. AWS access key secret

--help               Display this help screen.

--version            Display version information
```
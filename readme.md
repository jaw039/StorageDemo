# ASP.NET Core Razor Pages - Azure Blob Storage Demo

This project is an ASP.NET Core Razor Pages application that demonstrates how to upload files to Azure Blob Storage. It's a simple example showcasing best practices for configuration and security when working with Azure Storage in a web application.

## Features

- File uploads using a standard HTML form in a Razor Page.
- Integration with Azure Blob Storage using the `Azure.Storage.Blobs` SDK.
- Secure configuration using the .NET Options pattern (`BlobStorageOptions`) and User Secrets to store the connection string.
- Dynamically creates the blob container if it doesn't already exist.
- Sets the container access policy to private (`PublicAccessType.None`) for enhanced security.
- Generates a unique blob name for each uploaded file to prevent overwrites.
- Returns the public URI of the uploaded blob upon successful upload.

## Core Logic: The `UploadFileAsync` Method

The heart of the file upload functionality is the `UploadFileAsync` method in the `DataAccess/BlobStorage.cs` file. Here’s a step-by-step breakdown of what it does:

1.  **Connect to the Container**: It creates a `BlobContainerClient` to establish a connection to the specific blob container in your Azure Storage account, using the connection string and container name from the configuration.

2.  **Ensure Container Exists**: It calls `CreateIfNotExistsAsync()` to safely create the container if it's not already there. This prevents runtime errors.

3.  **Set Access Policy**: It sets the container's access policy to `PublicAccessType.None`, making it private. This is a critical security measure to ensure blobs are not publicly accessible by default.

4.  **Get Blob Reference**: It gets a `BlobClient` object representing the blob to be created. It uses the uploaded file's original name for the blob.

5.  **Stream the File**: It opens a readable stream to the uploaded file's content (`IFormFile`).

6.  **Upload the Data**: The `UploadAsync` method sends the file stream to Azure, creating the blob with the specified content.

7.  **Return the URI**: Finally, it returns the unique URI of the newly created blob. This URI can be stored in a database to reference the file later.



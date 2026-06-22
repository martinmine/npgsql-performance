using System.Text.Json.Serialization;

namespace PgSQLPerformanceTesting;

[JsonSerializable(typeof(DummyDocument))]
public partial class DummyDocumentJsonContext : JsonSerializerContext
{
    
}

public class DummyDocument
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int Version { get; set; }
    public bool IsActive { get; set; }
    public double Rating { get; set; }
    public long ViewCount { get; set; }

    public Metadata Metadata { get; set; } = new();
    public Author Author { get; set; } = new();
    public List<Tag> Tags { get; set; } = new();
    public List<Comment> Comments { get; set; } = new();
    public List<Attachment> Attachments { get; set; } = new();
    public Dictionary<string, string> CustomFields { get; set; } = new();
    
    public static DummyDocument Create() => DocumentGenerator.Generate();
}

public class Metadata
{
    public string Category { get; set; } = string.Empty;
    public string Subcategory { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public List<string> Keywords { get; set; } = new();
    public int Priority { get; set; }
    public AccessControl AccessControl { get; set; } = new();
}

public class AccessControl
{
    public string Visibility { get; set; } = string.Empty;
    public List<string> AllowedUsers { get; set; } = new();
    public List<string> AllowedGroups { get; set; } = new();
    public Dictionary<string, string> Permissions { get; set; } = new();
}

public class Author
{
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public int Age { get; set; }
    public Address Address { get; set; } = new();
    public SocialMedia SocialMedia { get; set; } = new();
}

public class Address
{
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public Coordinates Coordinates { get; set; } = new();
}

public class Coordinates
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}

public class SocialMedia
{
    public string Twitter { get; set; } = string.Empty;
    public string LinkedIn { get; set; } = string.Empty;
    public string GitHub { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
}

public class Tag
{
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public int Weight { get; set; }
}

public class Comment
{
    public string CommentId { get; set; } = string.Empty;
    public string AuthorId { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int Likes { get; set; }
    public bool IsEdited { get; set; }
    public List<Reply> Replies { get; set; } = new();
}

public class Reply
{
    public string ReplyId { get; set; } = string.Empty;
    public string AuthorId { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int Likes { get; set; }
}

public class Attachment
{
    public string AttachmentId { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string Url { get; set; } = string.Empty;
    public string ThumbnailUrl { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; }
    public FileMetadata FileMetadata { get; set; } = new();
}

public class FileMetadata
{
    public int Width { get; set; }
    public int Height { get; set; }
    public int DurationSeconds { get; set; }
    public string Format { get; set; } = string.Empty;
    public Dictionary<string, string> ExifData { get; set; } = new();
}

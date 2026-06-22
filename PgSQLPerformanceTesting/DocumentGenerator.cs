namespace PgSQLPerformanceTesting;


public class DocumentGenerator
{
    private static readonly string[] Categories = { "Technology", "Science", "Business", "Entertainment", "Sports", "Health", "Education", "Travel" };
    private static readonly string[] Subcategories = { "Software", "Hardware", "AI", "Research", "Finance", "Marketing", "Movies", "Music", "Football", "Basketball" };
    private static readonly string[] Languages = { "en", "es", "fr", "de", "it", "pt", "zh", "ja", "ko", "ru" };
    private static readonly string[] Regions = { "North America", "Europe", "Asia", "South America", "Africa", "Oceania" };
    private static readonly string[] Visibilities = { "public", "private", "restricted", "internal" };
    private static readonly string[] Colors = { "#FF5733", "#33FF57", "#3357FF", "#FF33F5", "#F5FF33", "#33FFF5" };
    private static readonly string[] FileTypes = { "image/jpeg", "image/png", "video/mp4", "application/pdf", "text/plain", "application/json" };
    private static readonly string[] FileExtensions = { ".jpg", ".png", ".mp4", ".pdf", ".txt", ".json" };
    private static readonly string[] FirstNames = { "John", "Jane", "Alice", "Bob", "Charlie", "Diana", "Eve", "Frank", "Grace", "Henry" };
    private static readonly string[] LastNames = { "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis", "Rodriguez", "Martinez" };
    private static readonly string[] Streets = { "Main St", "Oak Ave", "Maple Dr", "Cedar Ln", "Pine Rd", "Elm St", "Washington Blvd" };
    private static readonly string[] Cities = { "New York", "Los Angeles", "Chicago", "Houston", "Phoenix", "Philadelphia", "San Antonio", "San Diego" };
    private static readonly string[] States = { "NY", "CA", "IL", "TX", "AZ", "PA", "FL", "OH" };
    private static readonly string[] Countries = { "USA", "Canada", "Mexico", "UK", "Germany", "France", "Spain", "Italy" };

    public static DummyDocument Generate(int complexity = 5)
    {
        var doc = new DummyDocument
        {
            Id = GenerateId(),
            Title = GenerateTitle(),
            Description = GenerateDescription(),
            CreatedAt = GenerateDateTime(-365, 0),
            UpdatedAt = GenerateDateTime(-30, 0),
            Version = Random.Shared.Next(1, 100),
            IsActive = Random.Shared.Next(0, 2) == 1,
            Rating = Math.Round(Random.Shared.NextDouble() * 5, 2),
            ViewCount = Random.Shared.Next(0, 1000000),
            Metadata = GenerateMetadata(complexity),
            Author = GenerateAuthor(),
            Tags = GenerateTags(Random.Shared.Next(3, 10)),
            Comments = GenerateComments(Random.Shared.Next(5, complexity * 3)),
            Attachments = GenerateAttachments(Random.Shared.Next(2, complexity * 2)),
            CustomFields = GenerateCustomFields(Random.Shared.Next(5, 15))
        };

        return doc;
    }

    private static string GenerateId()
    {
        return Guid.NewGuid().ToString();
    }

    private static string GenerateTitle()
    {
        return $"{GetRandom(Categories)} Article {Random.Shared.Next(1000, 9999)}";
    }

    private static string GenerateDescription()
    {
        var length = Random.Shared.Next(100, 500);
        var words = new List<string>();
        for (int i = 0; i < length / 5; i++)
        {
            words.Add(GenerateWord(Random.Shared.Next(3, 12)));
        }
        return string.Join(" ", words);
    }

    private static string GenerateWord(int length)
    {
        const string chars = "abcdefghijklmnopqrstuvwxyz";
        var word = new char[length];
        for (int i = 0; i < length; i++)
        {
            word[i] = chars[Random.Shared.Next(chars.Length)];
        }
        return new string(word);
    }

    private static DateTime GenerateDateTime(int minDays, int maxDays)
    {
        var days = Random.Shared.Next(minDays, maxDays);
        return DateTime.UtcNow.AddDays(days);
    }

    private static Metadata GenerateMetadata(int complexity)
    {
        return new Metadata
        {
            Category = GetRandom(Categories),
            Subcategory = GetRandom(Subcategories),
            Language = GetRandom(Languages),
            Region = GetRandom(Regions),
            Keywords = GenerateKeywords(Random.Shared.Next(5, 20)),
            Priority = Random.Shared.Next(1, 10),
            AccessControl = GenerateAccessControl(complexity)
        };
    }

    private static AccessControl GenerateAccessControl(int complexity)
    {
        return new AccessControl
        {
            Visibility = GetRandom(Visibilities),
            AllowedUsers = GenerateStringList(Random.Shared.Next(2, complexity * 2)),
            AllowedGroups = GenerateStringList(Random.Shared.Next(2, complexity)),
            Permissions = GeneratePermissions(Random.Shared.Next(3, 10))
        };
    }

    private static Author GenerateAuthor()
    {
        var firstName = GetRandom(FirstNames);
        var lastName = GetRandom(LastNames);
        var username = $"{firstName.ToLower()}.{lastName.ToLower()}{Random.Shared.Next(10, 99)}";

        return new Author
        {
            UserId = GenerateId(),
            Username = username,
            Email = $"{username}@example.com",
            FullName = $"{firstName} {lastName}",
            Bio = GenerateDescription(),
            Age = Random.Shared.Next(18, 80),
            Address = GenerateAddress(),
            SocialMedia = GenerateSocialMedia(username)
        };
    }

    private static Address GenerateAddress()
    {
        return new Address
        {
            Street = $"{Random.Shared.Next(1, 9999)} {GetRandom(Streets)}",
            City = GetRandom(Cities),
            State = GetRandom(States),
            PostalCode = Random.Shared.Next(10000, 99999).ToString(),
            Country = GetRandom(Countries),
            Coordinates = new Coordinates
            {
                Latitude = Math.Round(Random.Shared.NextDouble() * 180 - 90, 6),
                Longitude = Math.Round(Random.Shared.NextDouble() * 360 - 180, 6)
            }
        };
    }

    private static SocialMedia GenerateSocialMedia(string username)
    {
        return new SocialMedia
        {
            Twitter = $"@{username}",
            LinkedIn = $"linkedin.com/in/{username}",
            GitHub = $"github.com/{username}",
            Website = $"https://{username}.com"
        };
    }

    private static List<Tag> GenerateTags(int count)
    {
        var tags = new List<Tag>();
        for (int i = 0; i < count; i++)
        {
            tags.Add(new Tag
            {
                Name = GenerateWord(Random.Shared.Next(5, 15)),
                Color = GetRandom(Colors),
                Weight = Random.Shared.Next(1, 100)
            });
        }
        return tags;
    }

    private static List<Comment> GenerateComments(int count)
    {
        var comments = new List<Comment>();
        for (int i = 0; i < count; i++)
        {
            comments.Add(new Comment
            {
                CommentId = GenerateId(),
                AuthorId = GenerateId(),
                AuthorName = $"{GetRandom(FirstNames)} {GetRandom(LastNames)}",
                Content = GenerateDescription(),
                CreatedAt = GenerateDateTime(-180, 0),
                Likes = Random.Shared.Next(0, 1000),
                IsEdited = Random.Shared.Next(0, 2) == 1,
                Replies = GenerateReplies(Random.Shared.Next(0, 5))
            });
        }
        return comments;
    }

    private static List<Reply> GenerateReplies(int count)
    {
        var replies = new List<Reply>();
        for (int i = 0; i < count; i++)
        {
            replies.Add(new Reply
            {
                ReplyId = GenerateId(),
                AuthorId = GenerateId(),
                AuthorName = $"{GetRandom(FirstNames)} {GetRandom(LastNames)}",
                Content = GenerateDescription(),
                CreatedAt = GenerateDateTime(-90, 0),
                Likes = Random.Shared.Next(0, 500)
            });
        }
        return replies;
    }

    private static List<Attachment> GenerateAttachments(int count)
    {
        var attachments = new List<Attachment>();
        for (int i = 0; i < count; i++)
        {
            var fileType = GetRandom(FileTypes);
            var extension = GetRandom(FileExtensions);

            attachments.Add(new Attachment
            {
                AttachmentId = GenerateId(),
                FileName = $"file_{Random.Shared.Next(1000, 9999)}{extension}",
                FileType = fileType,
                FileSize = Random.Shared.Next(1024, 10485760),
                Url = $"https://cdn.example.com/files/{GenerateId()}{extension}",
                ThumbnailUrl = $"https://cdn.example.com/thumbnails/{GenerateId()}.jpg",
                UploadedAt = GenerateDateTime(-365, 0),
                FileMetadata = GenerateFileMetadata()
            });
        }
        return attachments;
    }

    private static FileMetadata GenerateFileMetadata()
    {
        return new FileMetadata
        {
            Width = Random.Shared.Next(640, 3840),
            Height = Random.Shared.Next(480, 2160),
            DurationSeconds = Random.Shared.Next(0, 3600),
            Format = GetRandom(new[] { "H.264", "H.265", "VP9", "AV1", "JPEG", "PNG" }),
            ExifData = GenerateDictionary(Random.Shared.Next(3, 10))
        };
    }

    private static List<string> GenerateKeywords(int count)
    {
        var keywords = new List<string>();
        for (int i = 0; i < count; i++)
        {
            keywords.Add(GenerateWord(Random.Shared.Next(4, 12)));
        }
        return keywords;
    }

    private static List<string> GenerateStringList(int count)
    {
        var list = new List<string>();
        for (int i = 0; i < count; i++)
        {
            list.Add($"user_{Random.Shared.Next(1000, 9999)}");
        }
        return list;
    }

    private static Dictionary<string, string> GenerateCustomFields(int count)
    {
        return GenerateDictionary(count);
    }

    private static Dictionary<string, string> GeneratePermissions(int count)
    {
        var dict = new Dictionary<string, string>();
        var permissions = new[] { "read", "write", "delete", "admin", "execute", "share" };

        for (int i = 0; i < count; i++)
        {
            var key = $"resource_{Random.Shared.Next(100, 999)}";
            var value = GetRandom(permissions);
            dict[key] = value;
        }
        return dict;
    }

    private static Dictionary<string, string> GenerateDictionary(int count)
    {
        var dict = new Dictionary<string, string>();
        for (int i = 0; i < count; i++)
        {
            var key = GenerateWord(Random.Shared.Next(5, 15));
            var value = GenerateWord(Random.Shared.Next(5, 20));
            dict[key] = value;
        }
        return dict;
    }

    private static T GetRandom<T>(T[] array)
    {
        return array[Random.Shared.Next(array.Length)];
    }
}

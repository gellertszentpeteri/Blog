using System;
using System.Collections.Generic;

namespace BlogAPI.Models;

public partial class Post
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public string? Post1 { get; set; }

    public DateTime? RegTime { get; set; }

    public DateTime? ModTime { get; set; }

    public int? Blogger { get; set; }

    public virtual Blogger? BloggerNavigation { get; set; }
}

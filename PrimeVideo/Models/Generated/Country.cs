using System;
using System.Collections.Generic;

namespace PrimeVideo.Models.Generated;

public partial class Country
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Content> Contents { get; set; } = new List<Content>();
}

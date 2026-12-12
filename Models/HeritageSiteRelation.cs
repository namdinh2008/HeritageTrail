namespace HeritageTrail.Models;

// Bang trung gian luu quan he N-N giua cac di san lien quan (SiteAssociations)
public class HeritageSiteRelation
{
    public int SourceSiteId { get; set; }
    public HeritageSite? SourceSite { get; set; }

    public int RelatedSiteId { get; set; }
    public HeritageSite? RelatedSite { get; set; }
}

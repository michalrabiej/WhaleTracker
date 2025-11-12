namespace WhaleTracker.Infrastructure.Sec.Utils;

public class SecUrlBuilder
{
    public static string BuildSubmissionsUrl(string cik)
    {
        var paddedCik = cik.PadLeft(10, '0');
        return $"https://data.sec.gov/submissions/CIK{paddedCik}.json";
    }

    public static string BuildForm4XmlUrl(string cik, string accessionNumber)
    {
        var accessionPath = accessionNumber.Replace("-", "");
        var cikNumber = cik.TrimStart('0');
        return $"https://www.sec.gov/Archives/edgar/data/{cikNumber}/{accessionPath}.txt";
    }

    public static string BuildViewerUrl(string cik, string accessionNumber)
    {
        return $"https://www.sec.gov/cgi-bin/viewer?action=view&cik={cik}&accession_number={accessionNumber}&xbrl_type=v";
    }
}
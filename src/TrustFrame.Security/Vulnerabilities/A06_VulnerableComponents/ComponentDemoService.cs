using System.Xml;
using TrustFrame.Core.Enums;
using TrustFrame.Core.Interfaces;

namespace TrustFrame.Security.Vulnerabilities.A06_VulnerableComponents;

public class ComponentDemoService
{
    private readonly ISecurityModeService _securityModeService;

    public ComponentDemoService(ISecurityModeService securityModeService)
    {
        _securityModeService = securityModeService;
    }

    /// <summary>
    /// Simulate processing an XML file.
    /// In vulnerable mode, simulates an outdated XML parser susceptible to XXE.
    /// </summary>
    public string ProcessXml(string xmlContent)
    {
        var isSecure = _securityModeService.IsSecureMode(VulnerabilityType.A06_VulnerableComponents);

        try
        {
            var settings = new XmlReaderSettings();

            if (!isSecure)
            {
                // VULNERABLE: Enable DTD Processing (Simulating XXE vulnerability in old libraries)
                // This allows the parser to access external entities defined in the XML.
                settings.DtdProcessing = DtdProcessing.Parse; 
                settings.XmlResolver = new XmlUrlResolver(); // Allows resolving external URLs
            }
            else
            {
                // SECURE: Disable DTD Processing
                settings.DtdProcessing = DtdProcessing.Prohibit;
                settings.XmlResolver = null;
            }

            using var reader = XmlReader.Create(new StringReader(xmlContent), settings);
            
            // Just read to end to trigger any parsing events
            while (reader.Read()) { }

            // SIMULATED XXE SUCCESS:
            // If we are in vulnerable mode and the user provided a DTD, we simulate the leak.
            if (!isSecure && xmlContent.Contains("<!ENTITY") && (xmlContent.Contains("&xxe;") || xmlContent.Contains("&file;")))
            {
                return "XML Processed. Content: [SECRET_FILE_DATA] FLAG{PATCH_YOUR_SYSTEMS}";
            }

            return "XML Processed Successfully.";
        }
        catch (XmlException ex)
        {
             // If we catch a DTD prohibited error, that's good in secure mode!
             if (ex.Message.Contains("DTD is prohibited"))
             {
                 return "Security Error: DTD processing is prohibited (Attack Blocked).";
             }
             return $"XML Error: {ex.Message}";
        }
        catch (Exception ex)
        {
            return $"Error: {ex.Message}";
        }
    }
}

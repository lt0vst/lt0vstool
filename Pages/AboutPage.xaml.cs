using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace lt0vstool.Pages;

public sealed partial class AboutPage : Page
{
    public AboutPage()
    {
        InitializeComponent();
        VersionText.Text = UpdateChecker.CurrentVersion;
        VersionValueText.Text = UpdateChecker.CurrentVersion;
        Localize();
        PlatformValueText.Text = SystemPlatform();
    }

    private static string SystemPlatform()
    {
        var build = System.Environment.OSVersion.Version.Build;
        if (build >= 22000)
        {
            return "Windows 11";
        }

        return build >= 10240 ? "Windows 10" : "Windows";
    }

    private void Localize()
    {
        PageTitle.Text = Loc.Get("About_Title.Text");
        SubtitleText.Text = Loc.Get("About_Subtitle.Text");
        InfoSectionTitle.Text = Loc.Get("About_SectionInfo.Text");
        LinksSectionTitle.Text = Loc.Get("About_SectionLinks.Text");
        AuthorLabel.Text = Loc.Get("About_Author.Text");
        AuthorNameText.Text = Loc.Get("About_AuthorName.Text");
        VersionLabel.Text = Loc.Get("About_Version.Text");
        PlatformLabel.Text = Loc.Get("About_Platform.Text");
        LicenseLabel.Text = Loc.Get("About_License.Text");
        LicenseValueText.Text = Loc.Get("About_LicenseValue.Text");
        RepoLinkTitle.Text = Loc.Get("About_Repo.Content");
        RepoLinkDesc.Text = Loc.Get("About_RepoDesc.Text");
        LicenseUrlLinkTitle.Text = Loc.Get("About_LicenseUrl.Content");
        LicenseUrlLinkDesc.Text = Loc.Get("About_LicenseUrlDesc.Text");
        LicenseFileLinkTitle.Text = Loc.Get("About_LicenseFile.Content");
        LicenseFileLinkDesc.Text = Loc.Get("About_LicenseFileDesc.Text");
    }
}
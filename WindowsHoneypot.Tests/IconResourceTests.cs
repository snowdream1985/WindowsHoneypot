using System.Drawing;
using WindowsHoneypot.Services;
using Xunit;

namespace WindowsHoneypot.Tests
{
    public sealed class IconResourceTests
    {
        [Fact]
        public void ApplicationIconIsEmbeddedAndReadable()
        {
            const string resourceName = "WindowsHoneypot.Assets.app.ico";
            var assembly = typeof(HoneypotEngine).Assembly;

            Assert.Contains(resourceName, assembly.GetManifestResourceNames());
            using (var stream = assembly.GetManifestResourceStream(resourceName))
            {
                Assert.NotNull(stream);
                using (var icon = new Icon(stream))
                {
                    Assert.True(icon.Width > 0);
                    Assert.True(icon.Height > 0);
                }
            }
        }
    }
}

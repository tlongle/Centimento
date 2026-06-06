using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Centimento.Startup))]
namespace Centimento
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}

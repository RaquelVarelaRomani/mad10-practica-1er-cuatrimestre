using Es.Udc.DotNet.PracticaMAD.HTTP.Util.IoC;
using Es.Udc.DotNet.PracticaMAD.Web.HTTP.Session;
using Es.Udc.DotNet.ModelUtil.IoC;
using Es.Udc.DotNet.ModelUtil.Log;
using System;

namespace Es.Udc.DotNet.PracticaMAD.Web
{
    public class Global : System.Web.HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            Application.Lock();

            IIoCManager IoCManager = new IoCManagerNinject();
            IoCManager.Configure();

            Application["managerIoC"] = IoCManager;
            LogManager.RecordMessage("NInject kernel container started", MessageType.Info);

            Application.UnLock();
        }

        protected void Session_Start(object sender, EventArgs e)
        {
            SessionManager.TouchSession(Context);
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
        }

        //Esto permite liberar el contexto cuando termina cada petición HTTP.
        protected void Application_EndRequest(object sender, EventArgs e)
        {
            IoCManagerNinject manager =
                Application["managerIoC"] as IoCManagerNinject;

            if (manager != null)
            {
                manager.ReleaseRequest(Context);
            }
        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {
        }

        protected void Application_Error(object sender, EventArgs e)
        {
        }

        protected void Session_End(object sender, EventArgs e)
        {
        }

        protected void Application_End(object sender, EventArgs e)
        {
            IoCManagerNinject manager =
                Application["managerIoC"] as IoCManagerNinject;

            if (manager != null)
            {
                manager.Dispose();

                LogManager.RecordMessage(
                    "NInject kernel container disposed",
                    MessageType.Info);
            }
        }
    }
}
using System;

namespace VideoRental
{
    public partial class Orders : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Redirect("Catalog.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}

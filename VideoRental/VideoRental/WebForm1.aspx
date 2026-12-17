<%@ Page Language="C#" %>
<script runat="server">
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        int movieId;
        string target = Int32.TryParse(Request.QueryString["id"], out movieId) && movieId > 0
            ? "Movie.aspx?id=" + movieId.ToString(System.Globalization.CultureInfo.InvariantCulture)
            : "Catalog.aspx";
        Response.Redirect(target, false);
        Context.ApplicationInstance.CompleteRequest();
    }
</script>

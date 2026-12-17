using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using VideoRentLib.Core.Data;
using VideoRentLib.Core.Models;
using VideoRentLib.Core.Services;

namespace VideoRental
{
    public partial class Catalog : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
                return;

            string query = NormalizeSearch(Request.QueryString["q"]);
            SearchBox.Text = query;

            List<CatalogMovie> movies;
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["MovieLib"].ConnectionString;
                CatalogService catalog = new CatalogService(new DatabaseConnection(connectionString));
                movies = catalog.SearchMovies(query);
            }
            catch (SqlException error)
            {
                System.Diagnostics.Trace.TraceError("MovieLib catalog SQL error {0}.", error.Number);
                ShowUnavailable();
                return;
            }
            catch (TypeInitializationException error)
            {
                if (error.TypeName != typeof(SqlConnection).FullName)
                    throw;
                System.Diagnostics.Trace.TraceError("MovieLib catalog provider unavailable: {0}", error.GetBaseException().Message);
                ShowUnavailable();
                return;
            }

            if (movies.Count == 0)
            {
                CatalogMessage.Visible = true;
                CatalogMessage.Text = query.Length == 0
                    ? "В каталоге пока нет фильмов."
                    : "Фильмы не найдены. Попробуйте сократить запрос или нажмите «Показать все».";
                return;
            }

            MovieGrid.DataSource = movies;
            MovieGrid.DataBind();
            MovieGrid.HeaderRow.TableSection = TableRowSection.TableHeader;
        }

        private void ShowUnavailable()
        {
            Response.StatusCode = 503;
            Response.TrySkipIisCustomErrors = true;
            Response.Cache.SetNoStore();
            CatalogMessage.Visible = true;
            CatalogMessage.Text = "Каталог временно недоступен. Попробуйте обновить страницу чуть позже.";
        }

        protected void SearchButton_Click(object sender, EventArgs e)
        {
            string query = NormalizeSearch(SearchBox.Text);
            string target = query.Length == 0 ? "Catalog.aspx" : "Catalog.aspx?q=" + Server.UrlEncode(query);
            Response.Redirect(target, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private static string NormalizeSearch(string value)
        {
            string query = (value ?? String.Empty).Trim();
            return query.Length <= 120 ? query : query.Substring(0, 120);
        }
    }
}

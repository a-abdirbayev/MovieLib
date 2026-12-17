using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web.UI.WebControls;
using VideoRentLib.Core.Data;
using VideoRentLib.Core.Models;
using VideoRentLib.Core.Repositories;
using VideoRentLib.Core.Services;

namespace VideoRental
{
    public partial class Movie : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetNoStore();
            AvailabilityPanel.Visible = false;

            int movieId;
            if (!Int32.TryParse(Request.QueryString["id"], out movieId) || movieId <= 0)
            {
                ShowMessage("Фильм не найден", "Выберите фильм в каталоге.", 404);
                return;
            }

            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["MovieLib"].ConnectionString;
                DatabaseConnection database = new DatabaseConnection(connectionString);
                CatalogMovie movie = new CatalogService(database).GetMovieDetails(movieId);
                if (movie == null)
                {
                    ShowMessage("Фильм не найден", "В каталоге нет фильма с таким номером.", 404);
                    return;
                }

                MovieTitle.Text = Server.HtmlEncode(movie.Title);

                List<CassetteAvailability> cassettes = new AvailabilityRepository(database).GetByMovieId(movieId);
                if (cassettes.Count == 0)
                {
                    MovieMessage.Visible = true;
                    MovieMessage.Text = "Для этого фильма в каталоге пока нет кассет.";
                    return;
                }

                ShowAvailability(cassettes);
            }
            catch (SqlException error)
            {
                System.Diagnostics.Trace.TraceError("MovieLib availability SQL error {0}.", error.Number);
                ShowUnavailable();
            }
            catch (TypeInitializationException error)
            {
                if (error.TypeName != typeof(SqlConnection).FullName)
                    throw;
                System.Diagnostics.Trace.TraceError("MovieLib availability provider unavailable: {0}", error.GetBaseException().Message);
                ShowUnavailable();
            }
        }

        private void ShowUnavailable()
        {
            AvailabilityPanel.Visible = false;
            ShowMessage("Сведения о наличии недоступны",
                "Не удалось загрузить сведения о кассетах. Попробуйте обновить страницу чуть позже.", 503);
        }

        private void ShowMessage(string heading, string message, int statusCode)
        {
            Title = heading;
            MovieTitle.Text = heading;
            MovieMessage.Visible = true;
            MovieMessage.Text = message;
            Response.StatusCode = statusCode;
            Response.TrySkipIisCustomErrors = true;
        }

        protected string CassetteStatus(object item)
        {
            CassetteAvailability cassette = (CassetteAvailability)item;
            if (!HasKnownStock(cassette))
                return "Наличие неизвестно";

            return cassette.AvailableCopies.Value > 0 ? "В наличии" : "Нет в наличии";
        }

        private static bool HasKnownStock(CassetteAvailability cassette)
        {
            return cassette.TotalCopies.HasValue && cassette.AvailableCopies.HasValue &&
                cassette.AvailableCopies.Value >= 0 &&
                cassette.AvailableCopies.Value <= cassette.TotalCopies.Value;
        }

        private void ShowAvailability(List<CassetteAvailability> cassettes)
        {
            AvailabilityPanel.Visible = true;
            CassetteGrid.DataSource = cassettes;
            CassetteGrid.DataBind();
            CassetteGrid.HeaderRow.TableSection = TableRowSection.TableHeader;

            if (!cassettes.All(HasKnownStock))
            {
                AvailabilityLabel.Text = "Данные об остатках неполные.";
                StatusLabel.Text = "Уточните наличие в пункте проката.";
                return;
            }

            long total = cassettes.Sum(c => (long)c.TotalCopies.Value);
            long available = cassettes.Sum(c => (long)c.AvailableCopies.Value);
            double percentage = total > 0 ? (double)available / total * 100 : 0;
            AvailabilityLabel.Text = String.Format("В наличии: {0} из {1}", available, total);
            AvailabilityFill.Style["width"] = percentage.ToString("F2", CultureInfo.InvariantCulture) + "%";
            StatusLabel.Text = available > 0 ? "Можно взять напрокат." : "Свободных кассет сейчас нет.";
            StatusLabel.CssClass = available > 0 ? "status-available" : "status-unavailable";
        }
    }
}

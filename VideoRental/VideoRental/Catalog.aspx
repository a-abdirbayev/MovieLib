<%@ Page Language="C#"
    MasterPageFile="~/master.Master"
    AutoEventWireup="true"
    CodeBehind="Catalog.aspx.cs"
    Inherits="VideoRental.Catalog"
    Title="Каталог фильмов" %>

<asp:Content ID="CatalogContent" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Каталог фильмов</h1>
    <asp:Panel ID="CatalogSearch" runat="server" CssClass="catalog-search"
        DefaultButton="SearchButton">
        <asp:Label runat="server" AssociatedControlID="SearchBox" Text="Название фильма" />
        <asp:TextBox ID="SearchBox" runat="server" MaxLength="120" />
        <asp:Button ID="SearchButton" runat="server" Text="Найти" OnClick="SearchButton_Click" />
        <a href="Catalog.aspx">Показать все</a>
    </asp:Panel>

    <asp:Label ID="CatalogMessage" runat="server" CssClass="notice" Visible="false" />
    <div class="table-wrap">
        <asp:GridView ID="MovieGrid" runat="server" AutoGenerateColumns="False"
            EnableViewState="False" GridLines="None" CssClass="movie-table">
            <Columns>
                <asp:TemplateField HeaderText="Название">
                    <ItemTemplate>
                        <asp:HyperLink runat="server"
                            Text='<%# Server.HtmlEncode(Convert.ToString(Eval("Title"))) %>'
                            NavigateUrl='<%# Eval("MovieId", "Movie.aspx?id={0}") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="Genre" HeaderText="Жанр" />
                <asp:BoundField DataField="Director" HeaderText="Режиссёр" />
                <asp:BoundField DataField="Country" HeaderText="Страна" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>

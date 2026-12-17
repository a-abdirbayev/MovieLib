<%@ Page Language="C#"
    MasterPageFile="~/master.Master"
    AutoEventWireup="true"
    CodeBehind="Movie.aspx.cs"
    Inherits="VideoRental.Movie"
    Title="Карточка фильма" %>

<asp:Content ID="MovieContent"
    ContentPlaceHolderID="MainContent" runat="server">

    <p><a href="Catalog.aspx">Вернуться в каталог</a></p>
    <h1><asp:Label ID="MovieTitle" runat="server" /></h1>
    <asp:Label ID="MovieMessage" runat="server" CssClass="notice" Visible="false" />

    <asp:Panel ID="AvailabilityPanel" runat="server">

        <h2>Наличие кассет</h2>

        <asp:Label ID="AvailabilityLabel" runat="server" />

        <div class="availability-bar">
            <div id="AvailabilityFill"
                class="availability-fill" runat="server">
            </div>
        </div>

        <div class="table-wrap">
        <asp:GridView ID="CassetteGrid" runat="server"
            EnableViewState="False"
            AutoGenerateColumns="False"
            CssClass="cassette-table"
            GridLines="None">

            <Columns>
                <asp:BoundField DataField="CassetteNumber"
                    HeaderText="№ кассеты" />

                <asp:BoundField DataField="TotalCopies"
                    HeaderText="Всего копий" />

                <asp:BoundField DataField="AvailableCopies"
                    HeaderText="В наличии" />

                <asp:BoundField DataField="DepositAmount"
                    HeaderText="Залог"
                    DataFormatString="{0:F2}" />

                <asp:BoundField DataField="DailyRentalPrice"
                    HeaderText="Цена за сутки"
                    DataFormatString="{0:F2}" />

                <asp:TemplateField HeaderText="Статус">
                    <ItemTemplate>
                        <%# CassetteStatus(Container.DataItem) %>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>

        </asp:GridView>
        </div>

        <p>
            <asp:Label ID="StatusLabel" runat="server" />
        </p>

        <p>Выдача и возврат кассет оформляются в пункте проката.</p>
    </asp:Panel>

</asp:Content>
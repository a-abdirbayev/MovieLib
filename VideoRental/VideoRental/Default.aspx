<%@ Page Language="C#"
    MasterPageFile="~/master.Master"
    AutoEventWireup="true"
    CodeBehind="Default.aspx.cs"
    Inherits="VideoRental._Default"
    Title="Главная" %>

<asp:Content
    ID="HomeContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="welcome">
        <h1>Прокат видеокассет</h1>
        <p>Найдите фильм в каталоге и узнайте, есть ли кассета в наличии, сколько стоит день проката и какой залог потребуется.</p>
        <p><a class="action" href="Catalog.aspx">Открыть каталог</a></p>
    </div>

</asp:Content>
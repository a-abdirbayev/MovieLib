<%@ Page Title="О видеопрокате" Language="C#" MasterPageFile="~/master.Master"
    AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="VideoRental.About" %>

<asp:Content ID="AboutContent" ContentPlaceHolderID="MainContent" runat="server">
    <h1>О видеопрокате MovieLib</h1>
    <p>В MovieLib можно взять напрокат фильмы на видеокассетах.</p>

    <h2>Как взять фильм напрокат</h2>
    <p>Найдите фильм в каталоге и откройте его страницу. Там указано, сколько кассет сейчас доступно, какой залог потребуется и сколько стоит день проката.</p>
    <p>Выдача и возврат кассет оформляются в пункте проката. Стоимость зависит от срока проката.</p>
    <p><a href="Catalog.aspx">Открыть каталог</a></p>
</asp:Content>

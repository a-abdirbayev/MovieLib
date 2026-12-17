<%@ Page Title="Контакты" Language="C#" MasterPageFile="~/master.Master"
    AutoEventWireup="true" CodeBehind="Contacts.aspx.cs" Inherits="VideoRental.Contacts" %>

<asp:Content ID="ContactsContent" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Контакты</h1>
    <p>По вопросам наличия фильмов, условий проката и оплаты обращайтесь в пункт проката.</p>

    <h2>Пункт проката</h2>
    <table class="movie-details">
        <tr><th scope="row">Название</th><td>Видеопрокат MovieLib</td></tr>
        <tr><th scope="row">Адрес</th><td>Караганда, Казахстан</td></tr>
    </table>

    <h2>Часы работы</h2>
    <table class="movie-details">
        <tr><th scope="row">Понедельник — пятница</th><td>09:00–20:00</td></tr>
        <tr><th scope="row">Суббота</th><td>10:00–18:00</td></tr>
        <tr><th scope="row">Воскресенье</th><td>Выходной</td></tr>
    </table>
</asp:Content>

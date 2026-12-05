<%@ Page Title="Home Page" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="false"
    CodeFile="Default.aspx.vb" Inherits="_Default" %>

<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
<script type="text/javascript">
    $(function () {
        $('.scroll-pane').jScrollPane();
        $('.title a.add').click(function () {
            var CatID = $(this).attr("catid");
            var CatName = $(this).attr("catid");
            var LocationID = <%=GetCurrentLocationID() %>
            var LocationName = <%=GetCurrentLocationName() %>
        });

    });


</script>
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
<style type="text/css">
.divAds{position:absolute;top:10px;left:20px;right:20px;z-index:1000;}
.addAds{border-bottom:solid 1px $cccccc;height:92px;position:relative;border:solid 4px #333333;background:#ffffff;}
.addAds div.postanad{background:#cc0000 url(images/postanad.png) no-repeat top right;position:absolute;top:0px;left:0px;bottom:0px;width:30px;}
.addAds textarea,.addAds input{border:solid 1px #cccccc;padding:5px;margin:0px;line-height:1;outline:none;font-family:Arial;resize: none;font-size:12px;overflow:hidden;}

.addAds input.txtCategory{width:200px;height:20px;position:absolute;top:0px;left:30px;}
.addAds input.txtLocation{width:200px;height:20px;position:absolute;top:30px;left:30px;}
.addAds span.info{border-bottom:solid 1px #cccccc;padding:5px;margin:0px;line-height:1;outline:none;
width:200px;height:20px;position:absolute;top:61px;left:30px;}

.addAds textarea.txtAdtext{width:200px;height:80px;position:absolute;top:0px;left:230px;}

.addAds input.txtPhone{width:200px;height:20px;position:absolute;top:0px;left:430px;}
.addAds input.txtEmail{width:200px;height:20px;position:absolute;top:30px;left:430px;}
.addAds input.txtFax{width:200px;height:20px;position:absolute;top:60px;left:430px;}
</style>
<div class="divAds">
<div class="addAds">
<div class="postanad"></div>
<input type="text" class="txtCategory" id="txtCategory" placeholder="category" />
<input type="text" class="txtLocation" id="txtLocation" placeholder="location" />
<span class="info">some info</span>
<textarea id="txtAdtext" class="txtAdtext" placeholder="ad text" rows="2" ></textarea>
<input type="text" class="txtPhone" id="txtPhone" placeholder="phone" />
<input type="text" class="txtEmail" id="txtEmail" placeholder="email" />
<input type="text" class="txtFax" id="txtFax" placeholder="fax" />
<input type="button" id="btnAdd" value="post" />
</div>
</div>
    <div id="ads" class="ads">

<table style="background:#ffffff;" id="mainContent"><tr>
    <asp:Repeater ID="rptMenu" runat="server">
                <ItemTemplate>
                    <td class="col">
                        
                        <h1 class="title"><a  class="add" href="javascript:void(0);" catid='<%#Container.DataItem("ID")%>' catname='<%#Container.DataItem("Name") %>' title="place an ad" >+</a><%#Container.DataItem("Name") %></h1>
                        <div class="scroll-pane">
                        <div class="lastupd">Last Updated: June 21, 2011</div>
                        <p>Nokia E71 Black With box excellent condtion of sale.Warranty Just completed in april. <strong>0345-5129811</strong></p>
                        <p>Warranty Just completed in april. Nokia E71 Black With box and all accessories in excellent condtion of sale. e.Warranty Just completed in april. <strong>0345-5129811</strong></p>
                        <p>Loriarranty Just completed in april. Nokia E71 Black With box and all accessories in in the memory of late captain excellent condtion of sale.Warranty Just completed in april. <strong>0345-5129811</strong></p>
                        <p>Apmikia w7 Black With box and all accessories in excellent condtion of sale.Warranty Just completed in april. <strong>0345-5129811</strong></p>
                        <p>Nego Black With box and all accessories in excellent condtion of sale.Warranty Just completed in april. <strong>0345-5129811</strong></p>
                        <div class="lastupd">Last Updated: June 21, 2011</div>
                        <p>Nego Black With box and all accessories in excellent condtion of sale.Warranty Just completed in april. <strong>0345-5129811</strong></p>
                        <p>Nokia E71 Black With box and all accessories in excellent condtion of sale.Warranty Just completed in april. <strong>0345-5129811</strong></p>
                        <p>Warranty Just completed in april. Nokia E71 Black With box and all accessories in excellent condtion of sale. e.Warranty Just completed in april. <strong>0345-5129811</strong></p>
                        <p>Loriarranty Just completed in april. Nokia E71 Black With box and all accessories in in the memory of late captain excellent condtion of sale.Warranty Just completed in april. <strong>0345-5129811</strong></p>
                        </div>
                   </td>
                </ItemTemplate>
            </asp:Repeater> 
            </tr></table>



</div>

</asp:Content>
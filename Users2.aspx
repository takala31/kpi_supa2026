<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Users2.aspx.vb" Inherits="appro_kpi.Users2" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>User Details</title>
    <style>
        .two-column {
            display: flex;
            gap: 40px;
            justify-content: center;
        }

        .left-column {flex: 1.2;}
        .right-column {flex: 1;}

        /*.column {flex: 1;}*/

        .inline-row {
            display: flex;
            align-items: center;
            margin-bottom: 10px;
        }

            .inline-row label {
                width: 120px;
                font-size: 12px;
                font-family: Calibri;
                font-weight: 600;
                text-align: right;
                color: #3b4ebb;
            }

            .inline-row input,
            .inline-row select,
            .inline-row textarea {
                flex: 1;
                padding: 6px 8px;
                font-size: 12px;
                border: 1px solid #ccc;
                border-radius: 4px;
            }

        .form-title {
            text-align: center;
            font-size: 22px;
            font-weight: 700;
            margin-bottom: 20px;
            color: #333;
        }
    </style>


    <%-- <style>
        .page-wrapper {
            max-width: 400px;
            margin: 0 auto;
            background: #fff;
            padding: 25px;
            border-radius: 10px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.08);
        }

        .inline-row {
            display: flex;
            align-items: center;
            margin-bottom: 10px;
        }

            .inline-row label {
                width: 100px;
                font-size: 12px;
                font-weight: 600;
                color: #333;
            }

            .inline-row input,
            .inline-row select,
            .inline-row textarea {
                flex: 1;
                padding: 6px 8px;
                font-size: 10px;
                border: 1px solid #ccc;
                border-radius: 4px;
            }
    </style>--%>
</head>

<body>
    <br />
    <br />
    <form id="form1" runat="server">
        <h2 class="form-title">User Details</h2>
        <div class="page-wrapper">

            <div class="two-column">

                <!-- LEFT COLUMN -->
                <div class="left-column">

                    <div class="inline-row">
                        <label>Emp ID</label>
                        <asp:TextBox ID="txtEmpID" runat="server"></asp:TextBox>
                    </div>

                    <div class="inline-row">
                        <label>User Name</label>
                        <asp:TextBox ID="txtUserName" runat="server"></asp:TextBox>
                    </div>

                    <div class="inline-row">
                        <label>Door Access</label>
                        <asp:TextBox ID="txtDoorAccess" runat="server"></asp:TextBox>
                    </div>

                    <div class="inline-row">
                        <label>Email</label>
                        <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>
                    </div>

                    <div class="inline-row">
                        <label>Date of Birth</label>
                        <asp:TextBox ID="txtDOB" runat="server" TextMode="Date"></asp:TextBox>
                    </div>

                    <div class="inline-row">
                        <label>Team</label>
                        <asp:DropDownList ID="drpTeam" runat="server"></asp:DropDownList>
                    </div>

                    <div class="inline-row">
                        <label>Remarks</label>
                        <asp:TextBox ID="txtRemarks" runat="server"></asp:TextBox>
                    </div>

                </div>


                <!-- RIGHT COLUMN -->
                <div class="right-column">

                    <div class="inline-row">
                        <label>Windows ID</label>
                        <asp:TextBox ID="txtWindowsID" runat="server"></asp:TextBox>
                    </div>

                    <div class="inline-row">
                        <label>UHRS #</label>
                        <asp:TextBox ID="txtUHRS" runat="server"></asp:TextBox>
                    </div>

                    <div class="inline-row">
                        <label>Gender</label>
                        <asp:DropDownList ID="drpGender" runat="server"></asp:DropDownList>
                    </div>

                    <div class="inline-row">
                        <label>Product</label>
                        <asp:DropDownList ID="drpProduct" runat="server"></asp:DropDownList>
                    </div>

                    <div class="inline-row">
                        <label>User Level</label>
                        <asp:DropDownList ID="drpUserLevel" runat="server"></asp:DropDownList>
                    </div>

                    <div class="inline-row">
                        <label>Mobile No</label>
                        <asp:TextBox ID="txtMobile" runat="server"></asp:TextBox>
                    </div>
                    <div class="inline-row">
                        <label>Salary</label>
                        <asp:TextBox ID="txtSalary" runat="server"></asp:TextBox>
                    </div>
                    <div class="inline-row">
                        <label>Exit Date</label>
                        <asp:TextBox ID="txtExitDate" runat="server"></asp:TextBox>
                    </div>
                </div>
            </div>
        </div>
        <%--    <div class="page-wrapper">

            <div class="inline-row">
                <label>Emp ID:</label>
                <asp:TextBox ID="txtEmpID" runat="server"></asp:TextBox>
            </div>

            <div class="inline-row">
                <label>User Name:</label>
                <asp:TextBox ID="txtUserName" runat="server"></asp:TextBox>
            </div>

            <div class="inline-row">
                <label>Door Access:</label>
                <asp:TextBox ID="txtDoorAccess" runat="server"></asp:TextBox>
            </div>

            <div class="inline-row">
                <label>Email:</label>
                <asp:TextBox ID="txtEmail" runat="server" TextMode="Email"></asp:TextBox>
            </div>

            <div class="inline-row">
                <label>Date of Birth:</label>
                <asp:TextBox ID="txtDOB" runat="server" TextMode="Date"></asp:TextBox>
            </div>

            <div class="inline-row">
                <label>Team:</label>
                <asp:DropDownList ID="drpTeam" runat="server"></asp:DropDownList>
            </div>

            <div class="inline-row">
                <label>Profession:</label>
                <asp:DropDownList ID="drpProfession" runat="server"></asp:DropDownList>
            </div>

            <div class="inline-row">
                <label>Manager:</label>
                <asp:DropDownList ID="drpManager" runat="server"></asp:DropDownList>
            </div>

            <div class="inline-row">
                <label>Status:</label>
                <asp:DropDownList ID="drpStatus" runat="server"></asp:DropDownList>
            </div>

            <div class="inline-row">
                <label>Remarks:</label>
                <asp:TextBox ID="txtRemarks" runat="server" TextMode="MultiLine" Rows="2"></asp:TextBox>
            </div>

            <div class="inline-row">
                <label>Windows ID:</label>
                <asp:TextBox ID="txtWindowsID" runat="server"></asp:TextBox>
            </div>

            <div class="inline-row">
                <label>UHRS #:</label>
                <asp:TextBox ID="txtUHRS" runat="server"></asp:TextBox>
            </div>

            <div class="inline-row">
                <label>Gender:</label>
                <asp:DropDownList ID="drpGender" runat="server"></asp:DropDownList>
            </div>

            <div class="inline-row">
                <label>Product:</label>
                <asp:DropDownList ID="drpProduct" runat="server"></asp:DropDownList>
            </div>

            <div class="inline-row">
                <label>User Level:</label>
                <asp:DropDownList ID="drpUserLevel" runat="server"></asp:DropDownList>
            </div>

            <div class="inline-row">
                <label>Mobile No:</label>
                <asp:TextBox ID="txtMobile" runat="server"></asp:TextBox>
            </div>

            <div class="inline-row">
                <label>Salary:</label>
                <asp:TextBox ID="txtSalary" runat="server" TextMode="Number"></asp:TextBox>
            </div>

            <div class="inline-row">
                <label>Exit Date:</label>
                <asp:TextBox ID="txtExitDate" runat="server" TextMode="Date"></asp:TextBox>
            </div>

            <div class="inline-row" style="justify-content: center; margin-top: 20px;">
                <asp:Button ID="btnNew" runat="server" Text="New" CssClass="btn new" />
                <asp:Button ID="btnSave" runat="server" Text="Save New" CssClass="btn save" />
                <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn update" />
                <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn delete" />
            </div>

        </div>*/--%>
    </form>
</body>
</html>

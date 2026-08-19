<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StockDetails.aspx.cs" Inherits="Myproj.StockDetails" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Stock Details</title>

    <!-- jQuery -->
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>

    <style>
        body {
            font-family: 'Segoe UI';
            background: linear-gradient(rgba(0,0,0,0.6), rgba(0,0,0,0.6)),
                        url('Images/Datacenter.jpg') no-repeat center center fixed;
            background-size: cover;
        }

        .container {
            width: 95%;
            margin: 30px auto;
            background: rgba(255,255,255,0.95);
            padding: 20px;
            border-radius: 12px;
        }

        table {
            width: 100%;
            border-collapse: collapse;
        }

        th {
            background: #007bff;
            color: white;
            padding: 10px;
        }

        td {
            padding: 8px;
            border-bottom: 1px solid #ddd;
            text-align: center;
        }

        tr:hover {
            background: #f1f1f1;
        }

        .btn-delete {
            background: red;
            color: white;
            border: none;
            padding: 5px 10px;
            cursor: pointer;
            border-radius: 4px;
        }

        .btn-delete:hover {
            background: darkred;
        }
    </style>
</head>

<body>

<form id="form1" runat="server">

    <div class="container">

        <h2>Stock Details</h2>

        <asp:HiddenField ID="hdnData" runat="server" />

        <table id="stockTable">
            <thead>
                <tr>
                    <th>ID</th>
                    <th>Product</th>
                    <th>Warehouse</th>
                    <th>Qty</th>
                    <th>Production</th>
                    <th>Expiry</th>
                    <th>Action</th>
                </tr>
            </thead>

            <tbody>
            </tbody>
        </table>

    </div>

</form>

<script>

    // ==========================================
    // LOAD STOCK DATA
    // ==========================================

    $(document).ready(function () {

        var raw = $('#<%= hdnData.ClientID %>').val();

        if (raw) {

            try {

                var data = JSON.parse(raw);
                var tbody = "";

                data.forEach(function (item) {

                    tbody += `
                        <tr>
                            <td>${item.StockId}</td>
                            <td>${item.ProductName}</td>
                            <td>${item.WarehouseName}</td>
                            <td>${item.Quantity}</td>
                            <td>${item.ProductionDate}</td>
                            <td>${item.ExpiryDate}</td>
                            <td>
                                <button
                                    type="button"
                                    class="btn-delete"
                                    onclick="deleteStock(${item.StockId}, this)">
                                    Delete
                                </button>
                            </td>
                        </tr>
                    `;
                });

                $('#stockTable tbody').html(tbody);

            }
            catch (error) {

                console.error("Data loading error:", error);

                alert("Stock data load nahi ho pa raha hai.");
            }
        }
    });


    // ==========================================
    // DELETE STOCK
    // ==========================================

    function deleteStock(id, btn) {

        if (!confirm("Are you sure you want to delete this stock?")) {
            return;
        }

        var row = $(btn).closest("tr");

        $.ajax({

            type: "POST",

            url: "StockDetails.aspx/DeleteStock",

            data: JSON.stringify({
                stockId: id
            }),

            contentType: "application/json; charset=utf-8",

            dataType: "json",

            success: function (res) {

                console.log("Server response:", res);

                var result = res.d;

                // ------------------------------------------
                // DELETE SUCCESS
                // ------------------------------------------

                if (result === "success") {

                    row.fadeOut(300, function () {
                        $(this).remove();
                    });

                    alert("Deleted successfully.");

                }

                // ------------------------------------------
                // DELETE FAILED
                // ------------------------------------------

                else if (result === "fail") {

                    alert(
                        "Stock delete nahi hua.\n\n" +
                        "Possible reason: Stock already in transfer use."
                    );

                }

                // ------------------------------------------
                // SERVER EXCEPTION
                // ------------------------------------------

                else if (result && result.indexOf("ERROR:") === 0) {

                    alert(
                        "SERVER ERROR:\n\n" +
                        result
                    );

                }

                // ------------------------------------------
                // UNKNOWN RESPONSE
                // ------------------------------------------

                else {

                    alert(
                        "Unexpected server response:\n\n" +
                        result
                    );
                }
            },

            // ==========================================
            // AJAX ERROR
            // ==========================================

            error: function (xhr, status, error) {

                console.error("AJAX Error:", xhr);
                console.error("Status:", status);
                console.error("Error:", error);

                var message = "Server error occurred.";

                if (xhr.responseText) {

                    message +=
                        "\n\nServer response:\n" +
                        xhr.responseText;
                }

                alert(message);
            }
        });
    }

</script>

</body>
</html>
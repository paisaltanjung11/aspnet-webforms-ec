using ProjectPSD.Controller;
using ProjectPSD.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProjectPSD.View
{
    public partial class TransactionHistory : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["username"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                GridLoad();
            }
        }

        protected void GridLoad()
        {
            string UserName = Session["username"] as string;
            User user = UsersController.getUserByName(UserName);
            int UserID = user.UserID;

            if(user.UserRole == "Admin")
            {
                TransactionHistoryGridView.Columns[2].Visible = true;
                TransactionHistoryGridView.DataSource = TransactionHeaderController.getTransactionHeaders();
            }
            else
            {
                TransactionHistoryGridView.Columns[2].Visible = false;
                TransactionHistoryGridView.DataSource = TransactionHeaderController.getTransactionHeadersByUserID(UserID);
            }

            TransactionHistoryGridView.DataBind();
        }

        protected void TransactionDetailButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            GridViewRow row = (GridViewRow)button.NamingContainer;

            int TransactionID = int.Parse(row.Cells[0].Text);

            Response.Redirect("TransactionDetail.aspx?TransactionID=" + TransactionID);
        }
    }
}
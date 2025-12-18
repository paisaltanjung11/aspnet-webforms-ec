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
    public partial class HandleTransaction : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GridLoad();
            }
        }

        protected void GridLoad()
        {
            HandleTransactionGridView.DataSource = TransactionHeaderController.getTransactionHeadersByStatus("Unhandled");
            HandleTransactionGridView.DataBind();
        }

        protected void HandleTransactionButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            GridViewRow row = (GridViewRow)button.NamingContainer;

            int TransactionID = int.Parse(row.Cells[0].Text);

            TransactionHeaderController.HandleTransaction(TransactionID);

            GridLoad();
        }
    }
}
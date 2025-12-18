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
    public partial class TransactionDetail : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                LoadDetail();
            }
        }

        public void LoadDetail()
        {
            int TransactionID = int.Parse(Request.QueryString["TransactionID"]);

            ProjectPSD.Model.TransactionDetail transactionDetail = TransactionDetailController.getTransactionDetailByTransactionID(TransactionID);

            TransactionIDCell.Text = transactionDetail.TransactionID.ToString();
            CardIDCell.Text = transactionDetail.CardID.ToString();
            QuantityCell.Text = transactionDetail.Quantity.ToString();

            return;
        }

        protected void BackButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("TransactionHistory.aspx");
        }
    }
}
using ProjectPSD.Controller;
using ProjectPSD.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProjectPSD.View
{
    public partial class CheckOut : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["username"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            if(!IsPostBack)
            {
                GridLoad();
            }
        }

        protected void GridLoad()
        {
            List<Data> data = new List<Data>();

            string userName = Session["username"] as string;
            int UserID = UsersController.getUserByName(userName).UserID;

            List<ProjectPSD.Model.Cart> carts = CartController.getUsersCarts(UserID);

            foreach(ProjectPSD.Model.Cart cart in carts)
            {
                Data temp = new Data();
                temp.CartID = cart.CartID;
                temp.CardID = cart.CardID;
                temp.Quantity = cart.Quantity;
                temp.CardPrice = CardController.getCardByID(cart.CardID).CardPrice;
                temp.TotalPrice = temp.CardPrice * temp.Quantity;

                data.Add(temp);
            }

            CheckOutGridView.DataSource = data;
            CheckOutGridView.DataBind();
        }

        protected void CheckOutButton_Click(object sender, EventArgs e)
        {
            string userName = Session["username"] as string;
            int UserID = UsersController.getUserByName(userName).UserID;

            List<ProjectPSD.Model.Cart> carts = CartController.getUsersCarts(UserID);

            foreach(ProjectPSD.Model.Cart cart in carts)
            {
                DateTime TransactionDate = DateTime.Now;
                TransactionHeaderController.insertTranscationHeader(TransactionDate, UserID, "Unhandled");
                int TransactionID = TransactionHeaderController.getLastIndex();
                TransactionDetailController.insertTransactionDetail(TransactionID, cart.CardID, cart.Quantity);
            }

            CartController.clearUsersCarts(UserID);

            GridLoad();
        }
    }

    public class Data
    {
        public int CartID { get; set; }
        public int CardID { get; set; }
        public double CardPrice { get; set; }
        public int Quantity { get; set; }
        public double TotalPrice { get; set; }
    }
}
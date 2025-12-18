using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectPSD.Controller;
using ProjectPSD.CrystalReport;
using ProjectPSD.Dataset;
using ProjectPSD.Model;

namespace ProjectPSD.View
{
    public partial class TransactionReport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            CrystalReport1 report = new CrystalReport1();
            CrystalReportViewer1.ReportSource = report;
            DataSet1 data = getDataset(TransactionHeaderController.getTransactionHeaders());
            report.SetDataSource(data);
        }

        protected DataSet1 getDataset(List<TransactionHeader> th)
        {
            DataSet1 data = new DataSet1();
            var tableHeader = data.TransactionHeaders;
            var tableDetail = data.TransactionDetails;

            foreach (TransactionHeader t in th)
            {
                var hrow = tableHeader.NewRow();
                hrow["TransactionID"] = t.TransactionID;
                hrow["TransactionDate"] = t.TransactionDate;
                hrow["CustomerID"] = t.CustomerID;
                hrow["Status"] = t.Status;

                tableHeader.Rows.Add(hrow);

                ProjectPSD.Model.TransactionDetail d = t.TransactionDetail;

                var drow = tableDetail.NewRow();
                drow["TransactionID"] = d.TransactionID;
                drow["CardID"] = d.Card.CardID;
                drow["Quantity"] = d.Quantity;
                drow["CardPrice"] = d.Card.CardPrice;
                drow["SubTotal"] = d.Card.CardPrice * d.Quantity;

                tableDetail.Rows.Add(drow);
            }

            return data;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace _1113410008 // 確保此命名空間為你的學號 
{
   
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

           // cbNation.SelectedIndex = 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
           // if (!string.IsNullOrWhiteSpace(txtAddInterest.Text))
            {
                //籃球.Items.Add(txtAddInterest.Text);
               // txtAddInterest.Clear();
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(請輸入姓名.Text)) { MessageBox.Show("請輸入姓名！"); return; }
            if (!rbMale.Checked && !rbFemale.Checked) { MessageBox.Show("請選擇性別！"); return; }
            if (籃球.CheckedItems.Count == 0) { MessageBox.Show("請至少勾選一項興趣！"); return; }
            if (string.IsNullOrWhiteSpace(請輸入通訊地址.Text)) { MessageBox.Show("請輸入通訊地址！"); return; }
            if (string.IsNullOrWhiteSpace(請輸入電話號碼.Text)) { MessageBox.Show("請輸入電話號碼！"); return; }
            if (string.IsNullOrWhiteSpace(請輸入電子郵件.Text)) { MessageBox.Show("請輸入電子郵件！"); return; }

 
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"【姓名】：{請輸入姓名.Text}");
            sb.AppendLine($"【性別】：{(rbMale.Checked ? "男" : "女")}");
           // sb.AppendLine($"【出生年月日】：{dtpBirth.Value.ToShortDateString()}");
           // sb.AppendLine($"【入職日期】：{dtpJoin.Value.ToShortDateString()}");

 
            List<string> interestList = new List<string>();
            //foreach (var item in 籃球.CheckedItems) { interestList.Add(item.ToString()); }
            sb.AppendLine($"【興趣】：{string.Join(", ", interestList)}");

           // sb.AppendLine($"【國籍】：{cbNation.SelectedItem}");
            sb.AppendLine($"【通訊地址】：{請輸入通訊地址.Text}");
            sb.AppendLine($"【電話】：{請輸入電話號碼.Text}");
            sb.AppendLine($"【電子郵件】：{請輸入電子郵件.Text}");
            sb.AppendLine($"【備註】：{備註.Text}");


           // txtResult.Text = sb.ToString();
        }
    }
}

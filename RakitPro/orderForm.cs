using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.Objects;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RakitPro
{
    public partial class orderForm : Form
    {
        private RakitProEntities db = new RakitProEntities();
        private BindingList<OrderBuildsDto> orderdto = new BindingList<OrderBuildsDto>();
        private BindingList<BuildComponentDto> componentdto = new BindingList<BuildComponentDto>();
        private static Random random = new Random();
        private decimal hasilAkh = 0;
        private bool isSubmit = false;
        private int nextbuildId = 1;



        private bool notclosing = false;
        public orderForm()
        {
            InitializeComponent();
            this.FormClosing += OrderForm_FormClosing;
            this.CenterToScreen();
            dataGridView1.CellFormatting += DataGridView1_CellFormatting;
            dataGridView2.CellFormatting += DataGridView2_CellFormatting;
            dataGridView2.CellContentClick += DataGridView2_CellContentClick;
            
        }

        private void DataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (isSubmit || e.RowIndex < 0 || e.ColumnIndex != colremove.Index) return;

            if (dataGridView2.Rows[e.RowIndex].DataBoundItem is BuildComponentDto com && com.Category != "Service")
            {
                componentdto.Remove(com);
                ShowSelectedComponents();
                UpdatePrice();
            }

        }


        //private void button1_Click(object sender, EventArgs e) => AddBuil

        private void AddBuild(string buildType, string serviceName)
        {
            int newid = nextbuildId++;
            orderdto.Add(new OrderBuildsDto
            {
                BuildId = newid,
                No = orderdto.Count + 1,
                Type = buildType,
                Quantity = 1
            });

            var service = db.Component.FirstOrDefault(x => x.componentName == serviceName && x.Category.categoryName == "Service");
            if (service != null)
            {
                componentdto.Add(new BuildComponentDto
                {
                    BuildId = newid,
                    ComponentId = service.componentID,
                    CategoryId = service.categoryID,
                    Name = service.componentName,
                    IsSingleUnit = service.Category.isSingleUnit,
                    Quantity = 1,
                    Price = service.price,
                    SubTotal = service.price
                });

                dataGridView1.ClearSelection();
                dataGridView1.Rows[orderdto.Count - 1].Selected = true;
                dataGridView1.CurrentCell = dataGridView1.Rows[orderdto.Count - 1].Cells[0];

                ShowSelectedComponents();

            }
        }


        private void UpdatePrice()
        {
            foreach (var c in componentdto)
            {
                if (c.Quantity <= 0) c.Quantity = 1;
                c.SubTotal = c.Price * c.Quantity;
            }

            foreach (var b in orderdto)
            {
                if (b.Quantity <= 0) b.Quantity = 1;
                decimal unitbuild = componentdto.Where(x => x.BuildId == x.BuildId).Sum(x => x.SubTotal);
                b.Price = unitbuild * b.Quantity;
            }

            hasilAkh = orderdto.Sum(b => b.Price);

            orderdto.ResetBindings();
            dataGridView2.Refresh();

            lblTotal.Text = "Total: Rp" + hasilAkh.ToString("N0", new CultureInfo("id-ID"));
        }

        private void datagridview2_SelectionChanged(object sender, EventArgs e) => ShowSelectedComponents();
        private void datagridview2_CellValueChanged(object sender, EventArgs e) => UpdatePrice();
        private void datagridview1_CellvalueChanged(object sender, EventArgs e) => UpdatePrice();
        private void ShowSelectedComponents()
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is OrderBuildsDto current)
            {
                dataGridView2.DataSource = componentdto.Where(x => x.BuildId == current.BuildId).ToList();

            }
            else
            {
                dataGridView2.DataSource = null;
            }
        }

        private void DataGridView2_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !(dataGridView2.Rows[e.RowIndex].DataBoundItem is BuildComponentDto com)) return;

            if (e.ColumnIndex == colremove.Index)
            {
                e.Value = "Remove";
                if(com.Category == "Service")
                {
                    e.CellStyle.ForeColor = Color.Gray;
                    e.CellStyle.SelectionForeColor = Color.Gray;
                }
                
            }
            else if (e.ColumnIndex == colQuantity.Index)
            {
                bool editable = !isSubmit && !com.IsSingleUnit && com.Category != "Service";
                e.CellStyle.BackColor = editable ? Color.Yellow : Color.White;
                dataGridView2.Rows[e.RowIndex].Cells[e.ColumnIndex].ReadOnly = !editable;
            }
        }

        private void DataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (e.ColumnIndex == colremove.Index)
            {
                e.Value = "Remove";
            } else if (e.ColumnIndex == colQuantity.Index)
            {
                e.CellStyle.BackColor = isSubmit ? Color.White : Color.Yellow;
                dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].ReadOnly = isSubmit;
            }
        }


        private void OrderForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (notclosing)
            {
                return;
            }

            var confirm = MessageBox.Show("any unsaved progres will be lose, are you sure?","WARNING",MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Cancel || confirm == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

       
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("please fill the field");
                return;
            }

            if (textBox2.Text.Length < 10 || textBox2.Text.Length > 13 || textBox2.Text.StartsWith("08") || !new PhoneAttribute().IsValid(textBox2.Text))
            {
                MessageBox.Show("phone number must be lengt 8-13, and start with 08");
                return;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("please fill the field");
                return;
            }

            if (textBox2.Text.Length < 10 || textBox2.Text.Length > 13 || textBox2.Text.StartsWith("08") || !new PhoneAttribute().IsValid(textBox2.Text))
            {
                MessageBox.Show("phone number must be lengt 8-13, and start with 08");
                return;
            }
        }
    }
}

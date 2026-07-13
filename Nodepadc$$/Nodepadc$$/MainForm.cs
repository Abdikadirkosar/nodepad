using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nodepadc__
{
    public partial class MainForm : Form
    {
        private bool fileAleadysaved;
        private bool fileupdated;
        private string currentfilename;

        public object OpenFileDialogyyy { get; private set; }

        // Change the field to readonly and assign it in the constructor to fix IDE0044 and CS0649
        private readonly ToolStripMenuItem undotoolstriptmenuitem;

        public MainForm()
        {
            InitializeComponent();
            // Assign the actual undo ToolStripMenuItem from your designer here.
            // For example, if your designer has a ToolStripMenuItem named endoToolStripMenuItem:
            undotoolstriptmenuitem = this.endoToolStripMenuItem;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fileupdated)
            {
                DialogResult result = MessageBox.Show("do you want to save changes?", " file save", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
                switch (result)
                {
                    case DialogResult.Yes:
                        savefile();
                        MainrichTextBox1.Clear();
                        fileAleadysaved = false;
                        fileupdated = false;
                        currentfilename = "";
                        this.Text = "notepad";
                        break;
                    case DialogResult.No:
                        MainrichTextBox1.Clear();
                        fileAleadysaved = false;
                        fileupdated = false;
                        currentfilename = "";
                        this.Text = "notepad";
                        break;
                    case DialogResult.Cancel:
                        // Do nothing, user cancelled
                        break;
                }
            }else
            {
                Clearscreen();
            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "text file (*.txt)|*.txt|Rich text files (*.rtf)|*.rtf";

            DialogResult result = openFileDialog.ShowDialog();

            if (result == DialogResult.OK)
            {
                if (Path.GetExtension(openFileDialog.FileName) == ".txt")
                {
                    MainrichTextBox1.LoadFile(openFileDialog.FileName, RichTextBoxStreamType.PlainText);


                }
                if (Path.GetExtension(openFileDialog.FileName) == ".rtf")
                {
                    MainrichTextBox1.LoadFile(openFileDialog.FileName, RichTextBoxStreamType.RichText);


                }
                this.Text = Path.GetFileName(openFileDialog.FileName) + "  - notepad .";

            }

        }

        private void saveAssToolStripMenuItem_Click(object sender, EventArgs e)
        {
            savefile();
        }

        private void savefile()
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();

            saveFileDialog.Filter = "text file (*.txt)|*.txt|Rich text files (*.rtf)|*.rtf";

            DialogResult savefileresult = saveFileDialog.ShowDialog();

            if (savefileresult == DialogResult.OK)
            {
                if (Path.GetExtension(saveFileDialog.FileName) == ".txt")
                {
                    MainrichTextBox1.SaveFile(saveFileDialog.FileName, RichTextBoxStreamType.PlainText);


                }
                if (Path.GetExtension(saveFileDialog.FileName) == ".rtf")
                {
                    MainrichTextBox1.SaveFile(saveFileDialog.FileName, RichTextBoxStreamType.RichText);


                }
                this.Text = Path.GetFileName(saveFileDialog.FileName) + "  - notepad";

                fileAleadysaved = true;
                fileupdated = false;
                currentfilename = saveFileDialog.FileName;

            }
        }

        private void Mainform_load(object sender, EventArgs e)
        {
            fileAleadysaved = false;
            fileupdated = false;
            currentfilename = "";
        }

        private void MainrichTextBox1_TextChanged(object sender, EventArgs e)
        {
            savefileupdated();
        }

        private void savefileupdated()
        {
            fileupdated = true;
            endoToolStripMenuItem.Enabled = true;
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (!fileAleadysaved)
            {
                if (fileupdated)
                {
                    savefile();
                }
                else
                {
                    Clearscreen();
                }
            }
            else
            {

                if (Path.GetExtension(currentfilename) == ".txt")
                {
                    MainrichTextBox1.SaveFile(currentfilename, RichTextBoxStreamType.PlainText);


                }
                if (Path.GetExtension(currentfilename) == ".rtf")
                {
                    MainrichTextBox1.SaveFile(currentfilename, RichTextBoxStreamType.RichText);
                }

                fileupdated = false;

            }
        }

        private void Clearscreen()
        {
            MainrichTextBox1.Clear();
            fileupdated = false;
            this.Text = "notepad";
        }

        private void endoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MainrichTextBox1.Undo();
            undotoolstriptmenuitem.Enabled = false;
            redoToolStripMenuItem.Enabled = true;
        }

        private void redoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MainrichTextBox1.Redo();
            undotoolstriptmenuitem.Enabled = true;
            redoToolStripMenuItem.Enabled = false;
        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MainrichTextBox1.Cut();
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MainrichTextBox1.Copy();
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MainrichTextBox1.Paste();
        }

        private void selectAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MainrichTextBox1.SelectAll();
        }

        private RichTextBox GetMainrichTextBox1()
        {
            return MainrichTextBox1;
        }

        private void DaledeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Example delete logic: remove selected text from MainrichTextBox1
            if (MainrichTextBox1 != null && MainrichTextBox1.SelectedText.Length > 0)
            {
                MainrichTextBox1.SelectedText = string.Empty;
            }
        }

        private void Delete()
        {
            throw new NotImplementedException();
        }

        private void zoomToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void zoomINToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MainrichTextBox1.ZoomFactor < 64.0f) 
            {
                MainrichTextBox1.ZoomFactor += 0.2f;
            }
        }

        private void zoomToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (MainrichTextBox1.ZoomFactor > 0.5f) 
            {
                MainrichTextBox1.ZoomFactor = 0.2f;
            }
        }
    }
 }
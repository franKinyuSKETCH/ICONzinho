using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Iconzinho
{
    /// <summary>Pergunta qual ícone da biblioteca trocar, mostrando o atual e o novo.</summary>
    class ReplaceForm : Form
    {
        readonly List<byte[]> icons;
        readonly TextBox number = new TextBox();
        readonly PictureBox current = new PictureBox(), replacement = new PictureBox();
        readonly Button ok = new Button(), cancel = new Button();

        /// <summary>Posição escolhida, ou -1 enquanto o texto não for um número válido.</summary>
        public int Index { get; private set; }

        public ReplaceForm(string library, List<byte[]> icons, byte[] newIcon)
        {
            this.icons = icons;
            AutoScaleDimensions = new SizeF(96, 96);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = new Font("Segoe UI", 9.75f);
            Text = App.Name + " - " + library;
            ClientSize = new Size(400, 232);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            TopMost = true; // aberta pelo Explorer, poderia nascer atrás dele
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

            Label ask = new Label { Bounds = new Rectangle(20, 18, 360, 22), Text = App.T("Which icon number do you want to replace?", "Qual é o número do ícone a substituir?") };
            number.Bounds = new Rectangle(22, 46, 90, 26);
            Label hint = new Label { Bounds = new Rectangle(20, 80, 360, 40), ForeColor = Color.DimGray };
            hint.Text = App.T("Counting starts at 0: the first icon is 0. This library goes from 0 to ", "A contagem começa em 0: o primeiro ícone é o 0. Esta biblioteca vai de 0 a ") + (icons.Count - 1) + ".";

            current.Bounds = new Rectangle(22, 126, 48, 48);
            Label arrow = new Label { Bounds = new Rectangle(80, 138, 30, 24), Text = "→", TextAlign = ContentAlignment.MiddleCenter };
            replacement.Bounds = new Rectangle(120, 126, 48, 48);
            current.SizeMode = replacement.SizeMode = PictureBoxSizeMode.Zoom;
            replacement.Image = Preview(newIcon);

            Panel bar = new Panel { Bounds = new Rectangle(0, 184, 400, 48), BackColor = Color.FromArgb(243, 243, 243), Dock = DockStyle.Bottom };
            ok.Bounds = new Rectangle(176, 9, 100, 30);
            cancel.Bounds = new Rectangle(284, 9, 100, 30);
            ok.Text = App.T("Replace", "Substituir");
            cancel.Text = App.T("Cancel", "Cancelar");
            ok.UseVisualStyleBackColor = cancel.UseVisualStyleBackColor = true;
            ok.DialogResult = DialogResult.OK;
            cancel.DialogResult = DialogResult.Cancel;
            bar.Controls.AddRange(new Control[] { ok, cancel });
            Controls.AddRange(new Control[] { ask, number, hint, current, arrow, replacement, bar });
            AcceptButton = ok;
            CancelButton = cancel;

            number.TextChanged += delegate { Changed(); };
            Shown += delegate { Activate(); number.Focus(); };
            Changed();
        }

        // Um campo de texto, e não o seletor numérico do Windows: ele trocaria 500 pelo último válido
        // em silêncio, e o ícone errado seria substituído.
        void Changed()
        {
            int n;
            Index = int.TryParse(number.Text.Trim(), out n) && n >= 0 && n < icons.Count ? n : -1;
            ok.Enabled = Index >= 0;
            number.ForeColor = Index >= 0 || number.Text == "" ? SystemColors.WindowText : Color.Firebrick;
            current.Image = Index >= 0 ? Preview(icons[Index]) : null;
        }

        static Image Preview(byte[] ico)
        {
            try
            {
                using (MemoryStream ms = new MemoryStream(ico))
                using (Icon i = new Icon(ms, 48, 48)) return i.ToBitmap();
            }
            catch (Exception) { return null; } // só a prévia; a troca não depende dela
        }
    }
}

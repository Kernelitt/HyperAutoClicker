using System;
using System.Windows.Forms;

namespace HyperAutoClicker
{
    public class ActionParametersDialog : Form
    {
        private MacroAction action;
        private TextBox x1Entry, y1Entry, x2Entry, y2Entry, durationEntry;

        public ActionParametersDialog(MacroAction action)
        {
            this.action = action;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Action settings";
            this.Size = new System.Drawing.Size(250, 300);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                AutoScroll = true
            };

            if (action.Type != ActionType.Wait)
            {
                // Координаты X1, Y1
                panel.Controls.Add(new Label { Text = "X1:", AutoSize = true });
                x1Entry = new TextBox { Width = 200, Text = action.X1.ToString() };
                panel.Controls.Add(x1Entry);

                panel.Controls.Add(new Label { Text = "Y1:", AutoSize = true });
                y1Entry = new TextBox { Width = 200, Text = action.Y1.ToString() };
                panel.Controls.Add(y1Entry);
            }
            // Координаты X2, Y2 (для свайпа)
            if (action.Type == ActionType.Swipe)
            {
                panel.Controls.Add(new Label { Text = "X2:", AutoSize = true });
                x2Entry = new TextBox { Width = 200, Text = action.X2.ToString() };
                panel.Controls.Add(x2Entry);

                panel.Controls.Add(new Label { Text = "Y2:", AutoSize = true });
                y2Entry = new TextBox { Width = 200, Text = action.Y2.ToString() };
                panel.Controls.Add(y2Entry);
            }
            if (action.Type != ActionType.Click)
            {
                // Длительность
                panel.Controls.Add(new Label { Text = "Time (sec):", AutoSize = true });
                durationEntry = new TextBox { Width = 200, Text = action.Duration.ToString("F2") };
                panel.Controls.Add(durationEntry);
            }
            // Кнопки
            var btnPanel = new Panel { Height = 40 };
            var btnOK = new Button { Text = "OK", Location = new System.Drawing.Point(20, 5), Width = 80 };
            btnOK.Click += (s, e) =>
            {
                if (ParseParameters())
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            };

            var btnCancel = new Button { Text = "Cancel", Location = new System.Drawing.Point(120, 5), Width = 80 };
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            btnPanel.Controls.Add(btnOK);
            btnPanel.Controls.Add(btnCancel);
            panel.Controls.Add(btnPanel);

            this.Controls.Add(panel);
        }

        private bool ParseParameters()
        {
            // Для Wait - только длительность
            if (action.Type != ActionType.Click)
            {
                if (!double.TryParse(durationEntry.Text.Replace('.', ','), out double duration))
                {
                    MessageBox.Show("Неверный формат длительности!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                action.Duration = duration > 0 ? duration : 0.1;
                return true;
            }

            // Для Click, Swipe, Hold - нужны X1, Y1
            if (!int.TryParse(x1Entry.Text, out int x1) ||
                !int.TryParse(y1Entry.Text, out int y1))
            {
                MessageBox.Show("Неверный формат координат X1/Y1!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            action.X1 = x1;
            action.Y1 = y1;

            // Для Swipe - нужны X2, Y2
            if (action.Type == ActionType.Swipe)
            {
                if (!int.TryParse(x2Entry.Text, out int x2) ||
                    !int.TryParse(y2Entry.Text, out int y2))
                {
                    MessageBox.Show("Неверный формат координат X2/Y2!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                action.X2 = x2;
                action.Y2 = y2;
            }

            // Для Swipe и Hold - нужна длительность
            if (action.Type == ActionType.Swipe || action.Type == ActionType.Hold)
            {
                if (!double.TryParse(durationEntry.Text.Replace('.', ','), out double duration))
                {
                    MessageBox.Show("Неверный формат длительности!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                action.Duration = duration > 0 ? duration : 0.1;
            }

            return true;
        }
    }
}
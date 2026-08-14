using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace HyperAutoClicker
{
    // Типы действий
    public enum ActionType
    {
        Click,      // Клик
        Swipe,      // Свайп (перетаскивание)
        Hold,        // Зажатие
        Wait,       // Ожидание

    }



    public partial class Form1 : Form
    {
        // WinAPI константы
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_LBUTTONUP = 0x0202;
        private const int MK_LBUTTON = 0x0001;

        // WinAPI функции
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowTextLength(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        // Делегат для EnumWindows
        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        private IntPtr targetHwnd = IntPtr.Zero;
        private Thread macroThread = null;
        private volatile bool running = false;
        private List<MacroAction> actions = new List<MacroAction>();

        // Элементы управления

        public Form1()
        {
            InitializeComponent();
        }

        private void FindButton_Click(object sender, EventArgs e)
        {
            FindWindow(titleEntry.Text);
        }

        private void AddActionButton_Click(object sender, EventArgs e)
        {
            var action = new MacroAction
            {
                Type = (ActionType)actionTypeComboBox.SelectedIndex
            };

            // Запрос параметров у пользователя
            var dialog = new ActionParametersDialog(action);
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                actions.Add(action);
                UpdateActionsPanel();
            }
        }

        private void UpdateActionsPanel()
        {
            actionsPanel.Controls.Clear();

            for (int i = 0; i < actions.Count; i++)
            {
                var actionBlock = CreateActionBlock(i, actions[i]);
                actionsPanel.Controls.Add(actionBlock);
            }
        }

        private Panel CreateActionBlock(int index, MacroAction action)
        {
            var panel = new Panel
            {
                Size = new Size(460, 30),
                Margin = new Padding(1)
            };

            // Номер и название
            var labelInfo = new Label
            {
                Text = $"{index + 1}. {action.ToString()}",
                Location = new Point(5, 5),
                AutoSize = true,
                Width = 300
            };

            // Кнопка вверх
            var btnUp = new Button
            {
                Text = "↑",
                Location = new Point(350, 5),
                Size = new Size(20, 25),
                Enabled = index > 0
            };
            btnUp.Click += (s, e) => MoveActionUp(index);

            // Кнопка вниз
            var btnDown = new Button
            {
                Text = "↓",
                Location = new Point(375, 5),
                Size = new Size(20, 25),
                Enabled = index < actions.Count - 1
            };
            btnDown.Click += (s, e) => MoveActionDown(index);

            // Кнопка удалить
            var btnDelete = new Button
            {
                Text = "✕",
                Location = new Point(400, 5),
                Size = new Size(35, 25),
                ForeColor = Color.Red
            };
            btnDelete.Click += (s, e) => DeleteAction(index);

            panel.Controls.Add(labelInfo);
            panel.Controls.Add(btnUp);
            panel.Controls.Add(btnDown);
            panel.Controls.Add(btnDelete);

            return panel;
        }

        private void MoveActionUp(int index)
        {
            if (index > 0)
            {
                var temp = actions[index];
                actions[index] = actions[index - 1];
                actions[index - 1] = temp;
                UpdateActionsPanel();
            }
        }

        private void MoveActionDown(int index)
        {
            if (index < actions.Count - 1)
            {
                var temp = actions[index];
                actions[index] = actions[index + 1];
                actions[index + 1] = temp;
                UpdateActionsPanel();
            }
        }

        private void DeleteAction(int index)
        {
            actions.RemoveAt(index);
            UpdateActionsPanel();
        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            if (targetHwnd == IntPtr.Zero)
            {
                MessageBox.Show("Window not chosen!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (actions.Count == 0)
            {
                MessageBox.Show("Add at least 1 action!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            running = true;
            startButton.Enabled = false;
            stopButton.Enabled = true;
            statusLabel.Text = "Macros running...";
            statusLabel.ForeColor = Color.Blue;

            macroThread = new Thread(ExecuteMacro) { IsBackground = true };
            macroThread.Start();
        }

        private void StopButton_Click(object sender, EventArgs e)
        {
            StopMacro();
        }

        private void FindWindow(string titlePart)
        {
            targetHwnd = IntPtr.Zero;
            if (string.IsNullOrWhiteSpace(titlePart))
            {
                MessageBox.Show("Type part of window title!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            EnumWindows((hWnd, _) =>
            {
                if (IsWindowVisible(hWnd))
                {
                    int length = GetWindowTextLength(hWnd);
                    if (length > 0)
                    {
                        var buffer = new StringBuilder(length + 1);
                        GetWindowText(hWnd, buffer, buffer.Capacity);
                        if (buffer.ToString().ToLower().Contains(titlePart.ToLower()))
                        {
                            targetHwnd = hWnd;
                            return false;
                        }
                    }
                }
                return true;
            }, IntPtr.Zero);

            if (targetHwnd != IntPtr.Zero)
            {
                statusLabel.Text = $"Window found (HWND: {targetHwnd})";
                statusLabel.ForeColor = Color.Green;
            }
            else
            {
                statusLabel.Text = "Window not found!";
                statusLabel.ForeColor = Color.Red;
                MessageBox.Show("Window not found! Check title.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ExecuteMacro()
        {
            while (running)
            {
                foreach (var action in actions)
                {

                    switch (action.Type)
                    {
                        case ActionType.Click:
                            EmulateClick(action.X1, action.Y1);
                            break;

                        case ActionType.Swipe:
                            EmulateSwipe(action.X1, action.Y1, action.X2, action.Y2, action.Duration);
                            break;

                        case ActionType.Wait:
                            Thread.Sleep((int)(action.Duration * 1000));
                            break;

                        case ActionType.Hold:
                            EmulateHold(action.X1, action.Y1, action.Duration);
                            break;
                    }
                }

                // Завершение
                if (running && !repeatCheckBox.Checked)
                {
                    running = false;
                    this.Invoke(new Action(() =>
                    {
                        startButton.Enabled = true;
                        stopButton.Enabled = false;
                        statusLabel.Text = "Макрос завершён";
                        statusLabel.ForeColor = Color.Green;
                    }));
                }

                if (!running) break;
            }
        }

        private void StopMacro()
        {
            running = false;
            if (macroThread != null)
            {
                macroThread.Join(1000);
            }
            startButton.Enabled = true;
            stopButton.Enabled = false;
            statusLabel.Text = "Макрос остановлен";
            statusLabel.ForeColor = Color.Orange;
        }

        private void EmulateClick(int x, int y)
        {
            if (targetHwnd == IntPtr.Zero) return;

            IntPtr coord = (IntPtr)((y << 16) | (x & 0xFFFF));
            PostMessage(targetHwnd, WM_LBUTTONDOWN, (IntPtr)MK_LBUTTON, coord);
            PostMessage(targetHwnd, WM_LBUTTONUP, (IntPtr)MK_LBUTTON, coord);
        }

        private void EmulateSwipe(int x1, int y1, int x2, int y2, double duration)
        {
            if (targetHwnd == IntPtr.Zero) return;

            int steps = Math.Max(1, (int)(duration * 60)); // 60 шагов в секунду
            int dx = (x2 - x1) / steps;
            int dy = (y2 - y1) / steps;
            double stepDelay = duration / steps;

            // Нажатие в начальной точке
            IntPtr coord1 = (IntPtr)((y1 << 16) | (x1 & 0xFFFF));
            PostMessage(targetHwnd, WM_LBUTTONDOWN, (IntPtr)MK_LBUTTON, coord1);

            // Перемещение
            for (int i = 1; i <= steps; i++)
            {
                if (!running) break;

                int x = x1 + dx * i;
                int y = y1 + dy * i;
                IntPtr coord = (IntPtr)((y << 16) | (x & 0xFFFF));
                PostMessage(targetHwnd, 0x0200, IntPtr.Zero, coord); // WM_MOUSEMOVE
                Thread.Sleep((int)(stepDelay * 1000));
            }

            // Отпускание в конечной точке
            IntPtr coord2 = (IntPtr)((y2 << 16) | (x2 & 0xFFFF));
            PostMessage(targetHwnd, WM_LBUTTONUP, (IntPtr)MK_LBUTTON, coord2);
        }

        private void EmulateHold(int x, int y, double duration)
        {
            if (targetHwnd == IntPtr.Zero) return;

            IntPtr coord = (IntPtr)((y << 16) | (x & 0xFFFF));
            PostMessage(targetHwnd, WM_LBUTTONDOWN, (IntPtr)MK_LBUTTON, coord);
            Thread.Sleep((int)(duration * 1000));
            PostMessage(targetHwnd, WM_LBUTTONUP, (IntPtr)MK_LBUTTON, coord);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                StopMacro();
            }
            base.Dispose(disposing);
        }

        private void repeatCheckBox_CheckedChanged(object sender, EventArgs e)
        {

        }
    }

    // Класс действия
    public class MacroAction
    {
        public ActionType Type { get; set; }
        public int X1 { get; set; }
        public int Y1 { get; set; }
        public int X2 { get; set; }
        public int Y2 { get; set; }
        public double Duration { get; set; } // Для Wait - время ожидания, для Hold/Swipe - длительность

        public override string ToString()
        {
            switch (Type)
            {
                case ActionType.Click:
                    return $"Click ({X1}, {Y1})";
                case ActionType.Swipe:
                    return $"Swipe ({X1}, {Y1}) -> ({X2}, {Y2}), {Duration:F5}с";
                case ActionType.Wait:
                    return $"Wait {Duration:F5}с";
                case ActionType.Hold:
                    return $"Hold ({X1}, {Y1}), {Duration:F5}с";
                default:
                    return "Unknown";
            }
        }
    }
}
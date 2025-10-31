using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ProjectPrometheus.UI.CustomControls
{
    /// <summary>
    /// A draggable rich text box control that supports drag and drop functionality.
    /// </summary>
    public partial class DraggableRichTextBox : RichTextBox
    {
        private bool _isDragging;
        private Point _dragStartPoint;
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        public DraggableRichTextBox()
        {
            InitializeComponent();
            SetupDragDrop();
        }

        /// <summary>
        /// Initializes the component.
        /// </summary>
        private void InitializeComponent()
        {
            this.AllowDrop = true;
            this.BorderStyle = BorderStyle.FixedSingle;
            this.BackColor = SystemColors.Window;
            this.Font = new Font("Segoe UI", 10F);
            this.SetStyle(ControlStyles.EnableNotifyMessage, true);
        }

        /// <summary>
        /// Sets up drag and drop functionality.
        /// </summary>
        private void SetupDragDrop()
        {
            this.DragEnter += DraggableRichTextBox_DragEnter;
            this.DragDrop += DraggableRichTextBox_DragDrop;
            this.MouseDown += DraggableRichTextBox_MouseDown;
            this.MouseMove += DraggableRichTextBox_MouseMove;
            this.MouseUp += DraggableRichTextBox_MouseUp;
        }

        /// <summary>
        /// Handles drag enter event.
        /// </summary>
        private void DraggableRichTextBox_DragEnter(object? sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Text) || 
                e.Data.GetDataPresent(DataFormats.UnicodeText) ||
                e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
                this.BackColor = System.Drawing.Color.FromArgb(240, 248, 255);
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        /// <summary>
        /// Handles drag drop event.
        /// </summary>
        private void DraggableRichTextBox_DragDrop(object? sender, DragEventArgs e)
        {
            try
            {
                if (e.Data.GetDataPresent(DataFormats.Text))
                {
                    string text = e.Data.GetData(DataFormats.Text)?.ToString() ?? "";
                    InsertTextAtCursor(text);
                }
                else if (e.Data.GetDataPresent(DataFormats.UnicodeText))
                {
                    string text = e.Data.GetData(DataFormats.UnicodeText)?.ToString() ?? "";
                    InsertTextAtCursor(text);
                }
                else if (e.Data.GetDataPresent(DataFormats.FileDrop))
                {
                    var files = (string[])e.Data.GetData(DataFormats.FileDrop);
                    if (files?.Length > 0)
                    {
                        string fileContent = File.ReadAllText(files[0]);
                        InsertTextAtCursor(fileContent);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error dropping content: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.BackColor = SystemColors.Window;
            }
        }

        /// <summary>
        /// Handles mouse down event.
        /// </summary>
        private void DraggableRichTextBox_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _isDragging = true;
                _dragStartPoint = e.Location;
            }
        }

        /// <summary>
        /// Handles mouse move event.
        /// </summary>
        private void DraggableRichTextBox_MouseMove(object? sender, MouseEventArgs e)
        {
            if (_isDragging && e.Button == MouseButtons.Left)
            {
                // Check if we should start dragging
                if (Math.Abs(e.X - _dragStartPoint.X) > 5 || Math.Abs(e.Y - _dragStartPoint.Y) > 5)
                {
                    _isDragging = false;
                    StartDragDrop();
                }
            }
        }

        /// <summary>
        /// Handles mouse up event.
        /// </summary>
        private void DraggableRichTextBox_MouseUp(object? sender, MouseEventArgs e)
        {
            _isDragging = false;
        }

        /// <summary>
        /// Starts drag drop operation.
        /// </summary>
        private void StartDragDrop()
        {
            try
            {
                if (this.SelectionLength > 0)
                {
                    string selectedText = this.SelectedText;
                    var dataObject = new DataObject();
                    dataObject.SetData(DataFormats.Text, selectedText);
                    dataObject.SetData(DataFormats.UnicodeText, selectedText);
                    
                    this.DoDragDrop(dataObject, DragDropEffects.Copy | DragDropEffects.Move);
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error starting drag drop: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Inserts text at the current cursor position.
        /// </summary>
        private void InsertTextAtCursor(string text)
        {
            if (string.IsNullOrEmpty(text)) return;

            int selectionStart = this.SelectionStart;
            this.SelectedText = text;
            this.SelectionStart = selectionStart + text.Length;
            this.ScrollToCaret();
        }

        /// <summary>
        /// Processes Windows messages for custom behavior.
        /// </summary>
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            // Handle custom messages
            if (m.Msg == WM_NCLBUTTONDOWN)
            {
                // Allow dragging from the control area
                if (m.LParam.ToInt32() == HTCAPTION)
                {
                    // Handle caption click
                    return;
                }
            }
        }

        /// <summary>
        /// Gets or sets whether the control supports drag operations.
        /// </summary>
        public bool AllowDrag { get; set; } = true;

        /// <summary>
        /// Gets or sets whether the control supports drop operations.
        /// </summary>
        public bool AllowDrop { get; set; } = true;

        /// <summary>
        /// Highlights the control when dragging over it.
        /// </summary>
        public void HighlightForDrop()
        {
            this.BackColor = System.Drawing.Color.FromArgb(240, 248, 255);
        }

        /// <summary>
        /// Removes the drop highlight.
        /// </summary>
        public void RemoveDropHighlight()
        {
            this.BackColor = SystemColors.Window;
        }

        /// <summary>
        /// Inserts text at a specific position.
        /// </summary>
        public void InsertTextAt(int position, string text)
        {
            if (position < 0 || position > this.TextLength) return;
            if (string.IsNullOrEmpty(text)) return;

            this.SelectionStart = position;
            this.SelectedText = text;
            this.SelectionStart = position + text.Length;
        }

        /// <summary>
        /// Appends text with automatic scrolling.
        /// </summary>
        public void AppendTextAutoScroll(string text)
        {
            this.AppendText(text);
            this.SelectionStart = this.TextLength;
            this.ScrollToCaret();
        }

        /// <summary>
        /// Clears all text and resets formatting.
        /// </summary>
        public void ClearAndReset()
        {
            this.Clear();
            this.SelectionFont = new Font("Segoe UI", 10F);
            this.SelectionColor = SystemColors.WindowText;
        }

        /// <summary>
        /// Sets text color for the entire content.
        /// </summary>
        public void SetTextColor(Color color)
        {
            this.SelectAll();
            this.SelectionColor = color;
            this.SelectionLength = 0;
        }

        /// <summary>
        /// Sets font for the entire content.
        /// </summary>
        public void SetFont(Font font)
        {
            this.SelectAll();
            this.SelectionFont = font;
            this.SelectionLength = 0;
        }

        /// <summary>
        /// Gets the word at the specified position.
        /// </summary>
        public string GetWordAt(int position)
        {
            if (position < 0 || position >= this.TextLength) return string.Empty;

            int start = position;
            int end = position;

            // Find word start
            while (start > 0 && !char.IsWhiteSpace(this.Text[start - 1]))
            {
                start--;
            }

            // Find word end
            while (end < this.TextLength && !char.IsWhiteSpace(this.Text[end]))
            {
                end++;
            }

            return this.Text.Substring(start, end - start);
        }

        /// <summary>
        /// Selects the word at the current cursor position.
        /// </summary>
        public void SelectCurrentWord()
        {
            int position = this.SelectionStart;
            string word = GetWordAt(position);
            
            if (!string.IsNullOrEmpty(word))
            {
                // Find the word boundaries
                int start = position;
                int end = position;

                while (start > 0 && !char.IsWhiteSpace(this.Text[start - 1]))
                {
                    start--;
                }

                while (end < this.TextLength && !char.IsWhiteSpace(this.Text[end]))
                {
                    end++;
                }

                this.SelectionStart = start;
                this.SelectionLength = end - start;
            }
        }

        /// <summary>
        /// Validates the control state.
        /// </summary>
        public void ValidateIntegrity()
        {
            if (this.Text == null)
                throw new InvalidOperationException("Text cannot be null");
            
            if (this.Font == null)
                throw new InvalidOperationException("Font cannot be null");
            
            if (this.SelectionStart < 0 || this.SelectionStart > this.TextLength)
                throw new InvalidOperationException("Invalid selection start position");
            
            if (this.SelectionLength < 0 || this.SelectionStart + this.SelectionLength > this.TextLength)
                throw new InvalidOperationException("Invalid selection length");
        }
    }
}
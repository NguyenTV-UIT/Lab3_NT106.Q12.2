namespace Bai6
{
    partial class Server
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listViewChat = new ListView();
            btn_startsv = new Button();
            SuspendLayout();
            // 
            // listViewChat
            // 
            listViewChat.Location = new Point(12, 12);
            listViewChat.Name = "listViewChat";
            listViewChat.Size = new Size(631, 426);
            listViewChat.TabIndex = 0;
            listViewChat.UseCompatibleStateImageBehavior = false;
            listViewChat.View = View.List;
            // 
            // btn_startsv
            // 
            btn_startsv.Location = new Point(663, 12);
            btn_startsv.Name = "btn_startsv";
            btn_startsv.Size = new Size(112, 34);
            btn_startsv.TabIndex = 4;
            btn_startsv.Text = "Start Server";
            btn_startsv.UseVisualStyleBackColor = true;
            btn_startsv.Click += this.btn_startsv_Click;
            // 
            // Server
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_startsv);
            Controls.Add(listViewChat);
            Name = "Server";
            Text = "Server";
            ResumeLayout(false);
        }

        #endregion

        private ListView listViewChat;
        private Button btn_startsv;
    }
}
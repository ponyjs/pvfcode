namespace PvfUtilityWebApi
{
    partial class MainForm
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.TextOutput = new System.Windows.Forms.TextBox();
            this.Port = new System.Windows.Forms.TextBox();
            this.LabelApi = new System.Windows.Forms.Label();
            this.BtnConn = new System.Windows.Forms.Button();
            this.BtnGetFileList = new System.Windows.Forms.Button();
            this.BtnGetFileText = new System.Windows.Forms.Button();
            this.BtnGetFilesText = new System.Windows.Forms.Button();
            this.BtnGetMainLst = new System.Windows.Forms.Button();
            this.BtnDeleteFile = new System.Windows.Forms.Button();
            this.BtnDeleteFiles = new System.Windows.Forms.Button();
            this.BtnUploadNewFile = new System.Windows.Forms.Button();
            this.BtnUploadNewFiles = new System.Windows.Forms.Button();
            this.BtnGetTreeSelectedFiles = new System.Windows.Forms.Button();
            this.BtnGetFileIsExists = new System.Windows.Forms.Button();
            this.BtnGetFileListToLstRows = new System.Windows.Forms.Button();
            this.BtnGetActiveDocumentFilePath = new System.Windows.Forms.Button();
            this.BtnGetSearchPanelTreeListFocusedFilePath = new System.Windows.Forms.Button();
            this.BtnGetTreeListFocusedFilePath = new System.Windows.Forms.Button();
            this.BtnGetItemsInfo = new System.Windows.Forms.Button();
            this.BtnGetItemInfo = new System.Windows.Forms.Button();
            this.BtnSearchPvf = new System.Windows.Forms.Button();
            this.BtnGetPvfPackFilePath = new System.Windows.Forms.Button();
            this.BtnSaveAsPvfFile = new System.Windows.Forms.Button();
            this.BtnGetSearchPanelSelectedFiles = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // TextOutput
            // 
            this.TextOutput.Location = new System.Drawing.Point(24, 111);
            this.TextOutput.Multiline = true;
            this.TextOutput.Name = "TextOutput";
            this.TextOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.TextOutput.Size = new System.Drawing.Size(1089, 637);
            this.TextOutput.TabIndex = 0;
            // 
            // Port
            // 
            this.Port.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Port.Location = new System.Drawing.Point(134, 36);
            this.Port.Name = "Port";
            this.Port.Size = new System.Drawing.Size(126, 35);
            this.Port.TabIndex = 2;
            this.Port.Text = "27000";
            // 
            // LabelApi
            // 
            this.LabelApi.AutoSize = true;
            this.LabelApi.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LabelApi.Location = new System.Drawing.Point(22, 42);
            this.LabelApi.Name = "LabelApi";
            this.LabelApi.Size = new System.Drawing.Size(118, 24);
            this.LabelApi.TabIndex = 3;
            this.LabelApi.Text = "Api端口：";
            // 
            // BtnConn
            // 
            this.BtnConn.Location = new System.Drawing.Point(288, 35);
            this.BtnConn.Name = "BtnConn";
            this.BtnConn.Size = new System.Drawing.Size(135, 36);
            this.BtnConn.TabIndex = 4;
            this.BtnConn.Text = "测试Api连接";
            this.BtnConn.UseVisualStyleBackColor = true;
            // 
            // BtnGetFileList
            // 
            this.BtnGetFileList.Location = new System.Drawing.Point(1156, 111);
            this.BtnGetFileList.Name = "BtnGetFileList";
            this.BtnGetFileList.Size = new System.Drawing.Size(144, 50);
            this.BtnGetFileList.TabIndex = 5;
            this.BtnGetFileList.Text = "获取文件列表";
            this.BtnGetFileList.UseVisualStyleBackColor = true;
            // 
            // BtnGetFileText
            // 
            this.BtnGetFileText.Location = new System.Drawing.Point(1156, 195);
            this.BtnGetFileText.Name = "BtnGetFileText";
            this.BtnGetFileText.Size = new System.Drawing.Size(144, 50);
            this.BtnGetFileText.TabIndex = 6;
            this.BtnGetFileText.Text = "获取文件内容";
            this.BtnGetFileText.UseVisualStyleBackColor = true;
            // 
            // BtnGetFilesText
            // 
            this.BtnGetFilesText.Location = new System.Drawing.Point(1156, 281);
            this.BtnGetFilesText.Name = "BtnGetFilesText";
            this.BtnGetFilesText.Size = new System.Drawing.Size(144, 50);
            this.BtnGetFilesText.TabIndex = 7;
            this.BtnGetFilesText.Text = "批量获取文件内容";
            this.BtnGetFilesText.UseVisualStyleBackColor = true;
            // 
            // BtnGetMainLst
            // 
            this.BtnGetMainLst.Location = new System.Drawing.Point(1156, 367);
            this.BtnGetMainLst.Name = "BtnGetMainLst";
            this.BtnGetMainLst.Size = new System.Drawing.Size(144, 50);
            this.BtnGetMainLst.TabIndex = 8;
            this.BtnGetMainLst.Text = "获取主要的lst文件列表";
            this.BtnGetMainLst.UseVisualStyleBackColor = true;
            // 
            // BtnDeleteFile
            // 
            this.BtnDeleteFile.Location = new System.Drawing.Point(1156, 449);
            this.BtnDeleteFile.Name = "BtnDeleteFile";
            this.BtnDeleteFile.Size = new System.Drawing.Size(144, 50);
            this.BtnDeleteFile.TabIndex = 9;
            this.BtnDeleteFile.Text = "删除文件";
            this.BtnDeleteFile.UseVisualStyleBackColor = true;
            // 
            // BtnDeleteFiles
            // 
            this.BtnDeleteFiles.Location = new System.Drawing.Point(1156, 532);
            this.BtnDeleteFiles.Name = "BtnDeleteFiles";
            this.BtnDeleteFiles.Size = new System.Drawing.Size(144, 50);
            this.BtnDeleteFiles.TabIndex = 10;
            this.BtnDeleteFiles.Text = "批量删除文件";
            this.BtnDeleteFiles.UseVisualStyleBackColor = true;
            // 
            // BtnUploadNewFile
            // 
            this.BtnUploadNewFile.Location = new System.Drawing.Point(1156, 614);
            this.BtnUploadNewFile.Name = "BtnUploadNewFile";
            this.BtnUploadNewFile.Size = new System.Drawing.Size(144, 50);
            this.BtnUploadNewFile.TabIndex = 11;
            this.BtnUploadNewFile.Text = "上传新的文件内容";
            this.BtnUploadNewFile.UseVisualStyleBackColor = true;
            // 
            // BtnUploadNewFiles
            // 
            this.BtnUploadNewFiles.Location = new System.Drawing.Point(1156, 698);
            this.BtnUploadNewFiles.Name = "BtnUploadNewFiles";
            this.BtnUploadNewFiles.Size = new System.Drawing.Size(144, 50);
            this.BtnUploadNewFiles.TabIndex = 12;
            this.BtnUploadNewFiles.Text = "批量上传新的文件内容";
            this.BtnUploadNewFiles.UseVisualStyleBackColor = true;
            // 
            // BtnGetTreeSelectedFiles
            // 
            this.BtnGetTreeSelectedFiles.Location = new System.Drawing.Point(1333, 698);
            this.BtnGetTreeSelectedFiles.Name = "BtnGetTreeSelectedFiles";
            this.BtnGetTreeSelectedFiles.Size = new System.Drawing.Size(227, 50);
            this.BtnGetTreeSelectedFiles.TabIndex = 20;
            this.BtnGetTreeSelectedFiles.Text = "获取文件资源管理器选中文件集合";
            this.BtnGetTreeSelectedFiles.UseVisualStyleBackColor = true;
            // 
            // BtnGetFileIsExists
            // 
            this.BtnGetFileIsExists.Location = new System.Drawing.Point(1333, 614);
            this.BtnGetFileIsExists.Name = "BtnGetFileIsExists";
            this.BtnGetFileIsExists.Size = new System.Drawing.Size(227, 50);
            this.BtnGetFileIsExists.TabIndex = 19;
            this.BtnGetFileIsExists.Text = "确认文件是否存在";
            this.BtnGetFileIsExists.UseVisualStyleBackColor = true;
            // 
            // BtnGetFileListToLstRows
            // 
            this.BtnGetFileListToLstRows.Location = new System.Drawing.Point(1333, 532);
            this.BtnGetFileListToLstRows.Name = "BtnGetFileListToLstRows";
            this.BtnGetFileListToLstRows.Size = new System.Drawing.Size(227, 50);
            this.BtnGetFileListToLstRows.TabIndex = 18;
            this.BtnGetFileListToLstRows.Text = "文件路径集合";
            this.BtnGetFileListToLstRows.UseVisualStyleBackColor = true;
            // 
            // BtnGetActiveDocumentFilePath
            // 
            this.BtnGetActiveDocumentFilePath.Location = new System.Drawing.Point(1333, 449);
            this.BtnGetActiveDocumentFilePath.Name = "BtnGetActiveDocumentFilePath";
            this.BtnGetActiveDocumentFilePath.Size = new System.Drawing.Size(227, 50);
            this.BtnGetActiveDocumentFilePath.TabIndex = 17;
            this.BtnGetActiveDocumentFilePath.Text = "获取文档组 => 当前正在编辑的文档 => 文件路径";
            this.BtnGetActiveDocumentFilePath.UseVisualStyleBackColor = true;
            // 
            // BtnGetSearchPanelTreeListFocusedFilePath
            // 
            this.BtnGetSearchPanelTreeListFocusedFilePath.Location = new System.Drawing.Point(1333, 367);
            this.BtnGetSearchPanelTreeListFocusedFilePath.Name = "BtnGetSearchPanelTreeListFocusedFilePath";
            this.BtnGetSearchPanelTreeListFocusedFilePath.Size = new System.Drawing.Size(227, 50);
            this.BtnGetSearchPanelTreeListFocusedFilePath.TabIndex = 16;
            this.BtnGetSearchPanelTreeListFocusedFilePath.Text = "获取查找面板文件资源管理器具有焦点的文件路径";
            this.BtnGetSearchPanelTreeListFocusedFilePath.UseVisualStyleBackColor = true;
            // 
            // BtnGetTreeListFocusedFilePath
            // 
            this.BtnGetTreeListFocusedFilePath.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.BtnGetTreeListFocusedFilePath.Location = new System.Drawing.Point(1333, 281);
            this.BtnGetTreeListFocusedFilePath.Name = "BtnGetTreeListFocusedFilePath";
            this.BtnGetTreeListFocusedFilePath.Size = new System.Drawing.Size(227, 50);
            this.BtnGetTreeListFocusedFilePath.TabIndex = 15;
            this.BtnGetTreeListFocusedFilePath.Text = "获取文件资源管理器具有焦点的文件路径";
            this.BtnGetTreeListFocusedFilePath.UseVisualStyleBackColor = true;
            // 
            // BtnGetItemsInfo
            // 
            this.BtnGetItemsInfo.Location = new System.Drawing.Point(1333, 195);
            this.BtnGetItemsInfo.Name = "BtnGetItemsInfo";
            this.BtnGetItemsInfo.Size = new System.Drawing.Size(227, 50);
            this.BtnGetItemsInfo.TabIndex = 14;
            this.BtnGetItemsInfo.Text = "批量获取物品信息";
            this.BtnGetItemsInfo.UseVisualStyleBackColor = true;
            // 
            // BtnGetItemInfo
            // 
            this.BtnGetItemInfo.Location = new System.Drawing.Point(1333, 111);
            this.BtnGetItemInfo.Name = "BtnGetItemInfo";
            this.BtnGetItemInfo.Size = new System.Drawing.Size(227, 50);
            this.BtnGetItemInfo.TabIndex = 13;
            this.BtnGetItemInfo.Text = "获取物品信息";
            this.BtnGetItemInfo.UseVisualStyleBackColor = true;
            // 
            // BtnSearchPvf
            // 
            this.BtnSearchPvf.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.BtnSearchPvf.Location = new System.Drawing.Point(1591, 367);
            this.BtnSearchPvf.Name = "BtnSearchPvf";
            this.BtnSearchPvf.Size = new System.Drawing.Size(227, 50);
            this.BtnSearchPvf.TabIndex = 23;
            this.BtnSearchPvf.Text = "搜索PVF";
            this.BtnSearchPvf.UseVisualStyleBackColor = true;
            // 
            // BtnGetPvfPackFilePath
            // 
            this.BtnGetPvfPackFilePath.Location = new System.Drawing.Point(1591, 281);
            this.BtnGetPvfPackFilePath.Name = "BtnGetPvfPackFilePath";
            this.BtnGetPvfPackFilePath.Size = new System.Drawing.Size(227, 50);
            this.BtnGetPvfPackFilePath.TabIndex = 22;
            this.BtnGetPvfPackFilePath.Text = "获取当前载入的封包文件路径";
            this.BtnGetPvfPackFilePath.UseVisualStyleBackColor = true;
            // 
            // BtnSaveAsPvfFile
            // 
            this.BtnSaveAsPvfFile.Location = new System.Drawing.Point(1591, 195);
            this.BtnSaveAsPvfFile.Name = "BtnSaveAsPvfFile";
            this.BtnSaveAsPvfFile.Size = new System.Drawing.Size(227, 50);
            this.BtnSaveAsPvfFile.TabIndex = 21;
            this.BtnSaveAsPvfFile.Text = "pvf封包另存为";
            this.BtnSaveAsPvfFile.UseVisualStyleBackColor = true;
            // 
            // BtnGetSearchPanelSelectedFiles
            // 
            this.BtnGetSearchPanelSelectedFiles.Location = new System.Drawing.Point(1591, 111);
            this.BtnGetSearchPanelSelectedFiles.Name = "BtnGetSearchPanelSelectedFiles";
            this.BtnGetSearchPanelSelectedFiles.Size = new System.Drawing.Size(227, 50);
            this.BtnGetSearchPanelSelectedFiles.TabIndex = 24;
            this.BtnGetSearchPanelSelectedFiles.Text = "获取查找面板文件资源管理器选中文件集合";
            this.BtnGetSearchPanelSelectedFiles.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1874, 858);
            this.Controls.Add(this.BtnGetSearchPanelSelectedFiles);
            this.Controls.Add(this.Port);
            this.Controls.Add(this.BtnSearchPvf);
            this.Controls.Add(this.BtnGetPvfPackFilePath);
            this.Controls.Add(this.BtnSaveAsPvfFile);
            this.Controls.Add(this.BtnGetTreeSelectedFiles);
            this.Controls.Add(this.BtnGetFileIsExists);
            this.Controls.Add(this.BtnGetFileListToLstRows);
            this.Controls.Add(this.BtnGetActiveDocumentFilePath);
            this.Controls.Add(this.BtnGetSearchPanelTreeListFocusedFilePath);
            this.Controls.Add(this.BtnGetTreeListFocusedFilePath);
            this.Controls.Add(this.BtnGetItemsInfo);
            this.Controls.Add(this.BtnGetItemInfo);
            this.Controls.Add(this.BtnUploadNewFiles);
            this.Controls.Add(this.BtnUploadNewFile);
            this.Controls.Add(this.BtnDeleteFiles);
            this.Controls.Add(this.BtnDeleteFile);
            this.Controls.Add(this.BtnGetMainLst);
            this.Controls.Add(this.BtnGetFilesText);
            this.Controls.Add(this.BtnGetFileText);
            this.Controls.Add(this.BtnGetFileList);
            this.Controls.Add(this.BtnConn);
            this.Controls.Add(this.LabelApi);
            this.Controls.Add(this.TextOutput);
            this.Name = "MainForm";
            this.Text = "PvfUtilityWebApiDemo by.梁月";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TextOutput;
        private System.Windows.Forms.TextBox Port;
        private System.Windows.Forms.Label LabelApi;
        private System.Windows.Forms.Button BtnConn;
        private System.Windows.Forms.Button BtnGetFileList;
        private System.Windows.Forms.Button BtnGetFileText;
        private System.Windows.Forms.Button BtnGetFilesText;
        private System.Windows.Forms.Button BtnGetMainLst;
        private System.Windows.Forms.Button BtnDeleteFile;
        private System.Windows.Forms.Button BtnDeleteFiles;
        private System.Windows.Forms.Button BtnUploadNewFile;
        private System.Windows.Forms.Button BtnUploadNewFiles;
        private System.Windows.Forms.Button BtnGetTreeSelectedFiles;
        private System.Windows.Forms.Button BtnGetFileIsExists;
        private System.Windows.Forms.Button BtnGetFileListToLstRows;
        private System.Windows.Forms.Button BtnGetActiveDocumentFilePath;
        private System.Windows.Forms.Button BtnGetSearchPanelTreeListFocusedFilePath;
        private System.Windows.Forms.Button BtnGetTreeListFocusedFilePath;
        private System.Windows.Forms.Button BtnGetItemsInfo;
        private System.Windows.Forms.Button BtnGetItemInfo;
        private System.Windows.Forms.Button BtnSearchPvf;
        private System.Windows.Forms.Button BtnGetPvfPackFilePath;
        private System.Windows.Forms.Button BtnSaveAsPvfFile;
        private System.Windows.Forms.Button BtnGetSearchPanelSelectedFiles;
    }
}


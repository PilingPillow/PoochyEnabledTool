using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using PoochyEnabledTool.Helpers.Controls;
using PoochyEnabledTool.Managers;
using PoochyEnabledTool.Managers.EditorGroup;
using PoochyEnabledTool.Utilities;

namespace PoochyEnabledTool.Forms
{
    public partial class MainForm : Form
    {
        private EventBinder _eventBinder = new EventBinder();
        private CommonData _commonData = null;
        private EditorGroupManager _editorGroupManager = null;
        private Dictionary<ToolStripMenuItem, Form> _openedTools = new Dictionary<ToolStripMenuItem, Form>();

        private enum SaveMode
        {
            SaveAs,
            SaveOver,
        }

        public MainForm()
        {
            InitializeComponent();
            InitializeControls();
            InitializeEventHandlers();
        }

        private void InitializeControls()
        {
            lstHistory.DrawMode = DrawMode.OwnerDrawFixed;
            ControlHelper.EnableDoubleBuffering(lstHistory);

            tsmiSaveOver.Tag = SaveMode.SaveOver;
            tsmiSaveAs.Tag = SaveMode.SaveAs;
        }

        private void InitializeEventHandlers()
        {
            _eventBinder.BindCtrl(
                h => tsmiLoadRom.Click += h,
                h => tsmiLoadRom.Click -= h,
                (_, __) =>
                {
                    using (var ofd = new OpenFileDialog() { Filter = FilterConstant.RomFile })
                    {
                        // Read the byte array
                        if (ofd.ShowDialog() != DialogResult.OK)
                        {
                            return;
                        }

                        _commonData = new CommonData(
                            ofd.FileName, 
                            Paths.ConfigFile,
                            Paths.CharmapFile);
                        _commonData.Load();

                        UpdateMainFormUI();
                    }
                });
            _eventBinder.BindCtrl(
                h => tsmiClearRom.Click += h,
                h => tsmiClearRom.Click -= h,
                (_, __) =>
                {
                    // Close opened tool forms
                    foreach (var form in _openedTools.Values.ToList())
                    {
                        form.Close();
                    }

                    _commonData.Clear();

                    UpdateMainFormUI();
                });

            _eventBinder.BindCtrl(
                h => tsmiSaveOver.Click += h,
                h => tsmiSaveOver.Click -= h,
                SaveFunc_Click);
            _eventBinder.BindCtrl(
                h => tsmiSaveAs.Click += h,
                h => tsmiSaveAs.Click -= h,
                SaveFunc_Click);

            // Tools
            foreach (ToolStripItem item in tsmiTools.DropDownItems)
            {
                if (item is ToolStripMenuItem menuItem)
                {
                    _eventBinder.BindCtrl(
                        h => menuItem.Click += h,
                        h => menuItem.Click -= h,
                        ToolMenuItem_Click);
                }
            }

            // Editor buttons
            foreach (Button btn in grpEditors.Controls)
            {
                _eventBinder.BindCtrl(
                    h => btn.Click += h,
                    h => btn.Click -= h,
                    EditorButton_Click);
            }

            _eventBinder.BindCtrl(
                h => this.Disposed += h,
                h => this.Disposed -= h);
        }

        private void UpdateMainFormUI()
        {
            bool isRomLoaded = _commonData.IsRomLoaded;
            bool isEditorOpen = _editorGroupManager != null;

            // Before ROM load and editor launch
            bool canLoadRom = !isRomLoaded && !isEditorOpen;
            tsmiLoadRom.Enabled = canLoadRom;

            // After ROM load, before editor launch
            bool canOpenEditor = isRomLoaded && !isEditorOpen;
            tsmiClearRom.Enabled = canOpenEditor;
            ControlHelper.SetControlsEnabled(grpEditors, canOpenEditor);
            tsmiSave.Enabled = canOpenEditor;

            // After ROM load and editor launch
            lstHistory.Enabled = isRomLoaded;
            tsmiHistory.Enabled = isRomLoaded;
            tsmiTools.Enabled = isRomLoaded;
        }
    }
}

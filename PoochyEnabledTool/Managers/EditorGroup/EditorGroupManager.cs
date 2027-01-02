using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace PoochyEnabledTool.Managers.EditorGroup
{
    public sealed class EditorGroupManager
    {
        // Updates the main form state
        public event EventHandler Closed = null;

        private Form _owner = null;
        private List<Form> _editors = null;
        private EditorGroupData _groupData = null; // optional

        public EditorGroupManager(Form owner, EditorGroup group)
        {
            _owner = owner;
            _editors = new List<Form>();

            // Find editors in the group and sort them by order
            var formInfos = Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => typeof(Form).IsAssignableFrom(t))
                .Select(t => new
                {
                    Type = t,
                    Attribute = t.GetCustomAttribute<EditorGroupAttribute>()
                })
                .Where(x => x.Attribute?.Group == group)
                .OrderBy(x => x.Attribute.Order) // sorting
                .ToList();

            // Create group data when the group has multiple editors
            if (formInfos.Any(x => x.Attribute.Order >= 0))
            {
                _groupData = new EditorGroupData();
                _groupData.ReloadRequested += ReloadOthers;
            }

            foreach (var info in formInfos)
            {
                var form = _groupData != null
                    ? (Form)Activator.CreateInstance(info.Type, _groupData)
                    : (Form)Activator.CreateInstance(info.Type);
                form.FormClosed += SingleEditor_FormClosed;
                _editors.Add(form);
            }
        }

        /// <summary>
        /// Reload the UI of each editor, optionally excluding editors.
        /// </summary>
        public void ReloadOthers(object sender = null, IEnumerable<Form> excludeEditors = null)
        {
            var excluded = excludeEditors != null
                ? new HashSet<Form>(excludeEditors)
                : null;

            foreach (var form in _editors)
            {
                // Skip the excluded editor to prevent unnecessary reloads
                if (excluded != null && excluded.Contains(form))
                {
                    continue;
                }

                var reloadable = (IEditorReload)form;
                reloadable.ReloadThis();
            }
        }

        /// <summary>
        /// Close all editors in the group when one closes.
        /// </summary>
        private void SingleEditor_FormClosed(object sender, EventArgs e)
        {
            foreach (var form in _editors)
            {
                if (ReferenceEquals(form, sender))
                {
                    continue; // Skip the closed editor
                }

                if (!form.IsDisposed)
                {
                    form.FormClosed -= SingleEditor_FormClosed;
                    form.Close();
                }
            }
            _editors.Clear();
            _editors = null;
            _groupData?.Clear();
            _groupData = null;

            // Bring the owner form to the front
            _owner.BringToFront();
            Closed.Invoke(this, EventArgs.Empty);
        }

        public void ShowFormGroup()
        {
            foreach (var form in _editors)
            {
                form.Show(_owner);
            }
        }
    }
}

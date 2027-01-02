using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Windows.Forms;

namespace PoochyEnabledTool.Managers.EditorGroup
{
    public sealed class EditorGroupData
    {
        // To reload other editors in the same group
        public event EventHandler<IEnumerable<Form>> ReloadRequested = null;
        public dynamic CommonData = new ExpandoObject();

        public void Clear()
        {
            var dict = (IDictionary<string, object>)CommonData;
            dict.Clear();
        }

        /// <summary>
        /// Request UI reload in other editors.
        /// </summary>
        public void ReloadOtherEditors(IEnumerable<Form> senderForms)
        {
            ReloadRequested?.Invoke(this, senderForms ?? Array.Empty<Form>());
        }
    }
}

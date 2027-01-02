using System;

namespace PoochyEnabledTool.Managers.EditorGroup
{
    /// <summary>
    /// Reloads the UI after undo/redo.
    /// </summary>
    public interface IEditorReload
    {
        void ReloadThis();
    }

    /// <summary>
    /// Defines editor group and display order.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class EditorGroupAttribute : Attribute
    {
        public EditorGroup Group { get; }
        public int Order { get; }

        // Use the default when order is irrelevant
        public EditorGroupAttribute(EditorGroup group, int order = -1)
        {
            Group = group;
            Order = order;
        }
    }

    /// <summary>
    /// Defines editor groups.
    /// </summary>
    public enum EditorGroup
    {
        TrainerClass,
        TrainerSprite,
    }
}

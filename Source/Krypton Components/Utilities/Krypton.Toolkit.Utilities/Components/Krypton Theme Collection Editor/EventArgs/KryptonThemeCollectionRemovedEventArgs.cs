namespace Krypton.Toolkit.Utilities
{
    /// <summary>
    /// Data for <see cref="VisualKryptonThemeCollectionEditorForm.ThemeRemoved"/>.
    /// </summary>
    public class KryptonThemeCollectionRemovedEventArgs : EventArgs
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="KryptonThemeCollectionRemovedEventArgs"/> class.
        /// </summary>
        /// <param name="collectionPath">Collection file the theme was removed from.</param>
        /// <param name="themeName">Removed theme name, or the stored relative path for a directory archive.</param>
        public KryptonThemeCollectionRemovedEventArgs(string? collectionPath, string themeName)
        {
            CollectionPath = collectionPath;
            ThemeName = themeName;
        }

        /// <summary>
        /// Gets the collection file path.
        /// </summary>
        public string? CollectionPath { get; }

        /// <summary>
        /// Gets the removed theme name or stored relative path.
        /// </summary>
        public string ThemeName { get; }
    }
}
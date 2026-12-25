#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Krypton.PDF.Engine
{
    /// <summary>
    /// Represents an in-memory PDF document model.
    /// This type does not parse, serialize, render, print, or access files.
    /// Instances are not thread-safe; callers must externally synchronize concurrent access.
    /// </summary>
    public sealed class PdfDocument : IDisposable
    {
        private readonly List<PdfPage> _pages;
        private readonly ReadOnlyCollection<PdfPage> _readOnlyPages;
        private bool _disposed;

        /// <summary>Creates an empty PDF document.</summary>
        public PdfDocument()
        {
            Id = Guid.NewGuid();
            _pages = new List<PdfPage>();
            _readOnlyPages = _pages.AsReadOnly();
        }

        /// <summary>Gets the stable identity of this in-memory document instance.</summary>
        public Guid Id { get; }

        /// <summary>Gets the document metadata.</summary>
        public PdfDocumentMetadata Metadata
        {
            get
            {
                ThrowIfDisposed();
                return _metadata;
            }
        }

        private readonly PdfDocumentMetadata _metadata = new PdfDocumentMetadata();

        /// <summary>Gets a read-only view of pages in document order.</summary>
        public ReadOnlyCollection<PdfPage> Pages
        {
            get
            {
                ThrowIfDisposed();
                return _readOnlyPages;
            }
        }

        /// <summary>Gets whether this document has been disposed.</summary>
        public bool IsDisposed => _disposed;

        /// <summary>Adds a Letter-sized page to the end of the document.</summary>
        public PdfPage AddPage() => AddPage(PdfSize.Letter);

        /// <summary>Adds a page with the specified dimensions to the end of the document.</summary>
        public PdfPage AddPage(PdfSize size)
        {
            ThrowIfDisposed();

            ValidatePageSize(size);
            var page = new PdfPage(size);
            _pages.Add(page);
            return page;
        }

        /// <summary>Inserts a page at the specified zero-based position.</summary>
        public PdfPage InsertPage(int index, PdfSize size)
        {
            ThrowIfDisposed();

            ValidatePageSize(size);

            if (index < 0 || index > _pages.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            var page = new PdfPage(size);
            _pages.Insert(index, page);
            return page;
        }

        /// <summary>Removes a page that belongs to this document.</summary>
        /// <returns><see langword="true"/> if the page was removed; otherwise, <see langword="false"/>.</returns>
        public bool RemovePage(PdfPage page)
        {
            ThrowIfDisposed();

            if (page == null)
            {
                throw new ArgumentNullException(nameof(page));
            }

            return _pages.Remove(page);
        }

        /// <summary>Creates a copy of a page and inserts it immediately after the source page.</summary>
        public PdfPage DuplicatePage(PdfPage page)
        {
            ThrowIfDisposed();

            if (page == null)
            {
                throw new ArgumentNullException(nameof(page));
            }

            var index = _pages.IndexOf(page);
            if (index < 0)
            {
                throw new ArgumentException("The page does not belong to this document.", nameof(page));
            }

            var duplicate = page.Clone();
            _pages.Insert(index + 1, duplicate);
            return duplicate;
        }

        /// <summary>Moves a page from one zero-based position to another.</summary>
        public void MovePage(int oldIndex, int newIndex)
        {
            ThrowIfDisposed();

            if (oldIndex < 0 || oldIndex >= _pages.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(oldIndex));
            }

            if (newIndex < 0 || newIndex >= _pages.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(newIndex));
            }

            if (oldIndex == newIndex)
            {
                return;
            }

            var page = _pages[oldIndex];
            _pages.RemoveAt(oldIndex);
            _pages.Insert(newIndex, page);
        }

        /// <summary>Creates a deep in-memory copy with new document and page identities.</summary>
        public PdfDocument Clone()
        {
            ThrowIfDisposed();

            var clone = new PdfDocument();
            CopyMetadata(Metadata, clone.Metadata);

            foreach (var page in _pages)
            {
                clone._pages.Add(page.Clone());
            }

            return clone;
        }

        /// <summary>
        /// Releases resources owned by this document. Disposal is idempotent.
        /// The current model owns no external streams, handles, images, or font resources.
        /// </summary>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _pages.Clear();
            _disposed = true;
        }

        private static void ValidatePageSize(PdfSize size)
        {
            if (!size.IsValid)
            {
                throw new ArgumentException("The page size must contain finite positive dimensions.", nameof(size));
            }
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(PdfDocument));
            }
        }

        private static void CopyMetadata(PdfDocumentMetadata source, PdfDocumentMetadata destination)
        {
            destination.Title = source.Title;
            destination.Author = source.Author;
            destination.Subject = source.Subject;
            destination.Keywords = source.Keywords;
            destination.Creator = source.Creator;
            destination.Producer = source.Producer;
            destination.CreationDate = source.CreationDate;
            destination.ModificationDate = source.ModificationDate;
        }
    }
}

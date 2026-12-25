#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

using System;

namespace Krypton.PDF.Engine
{
    /// <summary>
    /// Represents the descriptive metadata commonly associated with a PDF document.
    /// String values default to an empty string and never return null.
    /// </summary>
    public sealed class PdfDocumentMetadata
    {
        private string _title = string.Empty;
        private string _author = string.Empty;
        private string _subject = string.Empty;
        private string _keywords = string.Empty;
        private string _creator = string.Empty;
        private string _producer = string.Empty;

        /// <summary>Gets or sets the document title.</summary>
        public string Title
        {
            get => _title;
            set => _title = value ?? string.Empty;
        }

        /// <summary>Gets or sets the document author.</summary>
        public string Author
        {
            get => _author;
            set => _author = value ?? string.Empty;
        }

        /// <summary>Gets or sets the document subject.</summary>
        public string Subject
        {
            get => _subject;
            set => _subject = value ?? string.Empty;
        }

        /// <summary>Gets or sets the document keywords.</summary>
        public string Keywords
        {
            get => _keywords;
            set => _keywords = value ?? string.Empty;
        }

        /// <summary>Gets or sets the application that created the original document.</summary>
        public string Creator
        {
            get => _creator;
            set => _creator = value ?? string.Empty;
        }

        /// <summary>Gets or sets the application that produced the PDF file.</summary>
        public string Producer
        {
            get => _producer;
            set => _producer = value ?? string.Empty;
        }

        /// <summary>Gets or sets the optional creation timestamp.</summary>
        public DateTimeOffset? CreationDate { get; set; }

        /// <summary>Gets or sets the optional last-modified timestamp.</summary>
        public DateTimeOffset? ModificationDate { get; set; }

        internal PdfDocumentMetadata Clone()
        {
            return new PdfDocumentMetadata
            {
                Title = Title,
                Author = Author,
                Subject = Subject,
                Keywords = Keywords,
                Creator = Creator,
                Producer = Producer,
                CreationDate = CreationDate,
                ModificationDate = ModificationDate
            };
        }
    }
}

using System;

namespace Krypton.PDF
{
    /// <summary>Specifies a page rotation in clockwise quarter turns.</summary>
    public enum PdfPageRotation
    {
        /// <summary>No rotation.</summary>
        Rotate0 = 0,
        /// <summary>Rotate clockwise by 90 degrees.</summary>
        Rotate90 = 90,
        /// <summary>Rotate clockwise by 180 degrees.</summary>
        Rotate180 = 180,
        /// <summary>Rotate clockwise by 270 degrees.</summary>
        Rotate270 = 270
    }

    /// <summary>
    /// Represents one page in a <see cref="PdfDocument"/>.
    /// Geometry is expressed in PDF points using the unrotated page coordinate system.
    /// </summary>
    public sealed class PdfPage
    {
        private PdfRectangle _mediaBox;
        private PdfRectangle _cropBox;
        private PdfPageRotation _rotation;

        internal PdfPage(PdfSize size)
        {
            Id = Guid.NewGuid();
            _mediaBox = new PdfRectangle(0d, 0d, size.Width, size.Height);
            _cropBox = _mediaBox;
            _rotation = PdfPageRotation.Rotate0;
        }

        /// <summary>Gets the stable identity of this in-memory page instance.</summary>
        public Guid Id { get; }

        /// <summary>
        /// Gets or sets the physical page boundary. The crop box must remain within this box.
        /// </summary>
        public PdfRectangle MediaBox
        {
            get => _mediaBox;
            set
            {
                if (!value.IsValid)
                {
                    throw new ArgumentException("The media box must be a valid finite rectangle with positive dimensions.", nameof(value));
                }

                if (!value.Contains(_cropBox))
                {
                    throw new ArgumentException("The media box must contain the crop box.", nameof(value));
                }

                _mediaBox = value;
            }
        }

        /// <summary>
        /// Gets or sets the visible page boundary. It must be fully contained by the media box.
        /// </summary>
        public PdfRectangle CropBox
        {
            get => _cropBox;
            set
            {
                if (!value.IsValid)
                {
                    throw new ArgumentException("The crop box must be a valid finite rectangle with positive dimensions.", nameof(value));
                }

                if (!_mediaBox.Contains(value))
                {
                    throw new ArgumentException("The crop box must be fully contained by the media box.", nameof(value));
                }

                _cropBox = value;
            }
        }

        /// <summary>Gets or sets the clockwise page rotation.</summary>
        public PdfPageRotation Rotation
        {
            get => _rotation;
            set
            {
                if (!Enum.IsDefined(typeof(PdfPageRotation), value))
                {
                    throw new ArgumentOutOfRangeException(nameof(value), value, "The page rotation must be 0, 90, 180, or 270 degrees.");
                }

                _rotation = value;
            }
        }

        internal PdfPage Clone()
        {
            var clone = new PdfPage(new PdfSize(_mediaBox.Width, _mediaBox.Height))
            {
                _mediaBox = _mediaBox,
                _cropBox = _cropBox,
                _rotation = _rotation
            };

            return clone;
        }
    }
}
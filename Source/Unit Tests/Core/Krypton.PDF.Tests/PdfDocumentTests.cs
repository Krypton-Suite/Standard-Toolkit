using System;
using System.Linq;
using Krypton.PDF;
using NUnit.Framework;

namespace Krypton.PDF.Tests
{
    [TestFixture]
    public class PdfDocumentTests
    {
        [Test]
        public void NewDocument_HasNoPagesAndDefaultMetadata()
        {
            using (var document = new PdfDocument())
            {
                Assert.That(document.Pages, Is.Empty);
                Assert.That(document.Metadata.Title, Is.Empty);
                Assert.That(document.Id, Is.Not.EqualTo(Guid.Empty));
                Assert.That(document.IsDisposed, Is.False);
            }
        }

        [Test]
        public void AddInsertMoveAndRemove_KeepPageOrder()
        {
            using (var document = new PdfDocument())
            {
                var first = document.AddPage();
                var second = document.AddPage(new PdfSize(300d, 400d));
                var inserted = document.InsertPage(1, PdfSize.A4);

                Assert.That(document.Pages[0], Is.SameAs(first));
                Assert.That(document.Pages[1], Is.SameAs(inserted));
                Assert.That(document.Pages[2], Is.SameAs(second));

                document.MovePage(2, 0);
                Assert.That(document.Pages[0], Is.SameAs(second));

                Assert.That(document.RemovePage(inserted), Is.True);
                Assert.That(document.RemovePage(inserted), Is.False);
                Assert.That(document.Pages.Count, Is.EqualTo(2));
            }
        }

        [Test]
        public void PageCollection_IsReadOnly()
        {
            using (var document = new PdfDocument())
            {
                document.AddPage();
                Assert.That(document.Pages.IsReadOnly, Is.True);
            }
        }

        [Test]
        public void PageGeometry_EnforcesCropBoxWithinMediaBox()
        {
            using (var document = new PdfDocument())
            {
                var page = document.AddPage(new PdfSize(612d, 792d));
                page.CropBox = new PdfRectangle(10d, 10d, 500d, 700d);

                Assert.Throws<ArgumentException>(() => page.CropBox = new PdfRectangle(0d, 0d, 700d, 700d));
                Assert.Throws<ArgumentException>(() => page.MediaBox = new PdfRectangle(0d, 0d, 100d, 100d));
            }
        }

        [Test]
        public void PageRotation_OnlyAcceptsQuarterTurns()
        {
            using (var document = new PdfDocument())
            {
                var page = document.AddPage();
                page.Rotation = PdfPageRotation.Rotate270;

                Assert.That(page.Rotation, Is.EqualTo(PdfPageRotation.Rotate270));
                Assert.Throws<ArgumentOutOfRangeException>(() => page.Rotation = (PdfPageRotation)45);
            }
        }

        [Test]
        public void Clone_CopiesMetadataAndPageGeometryWithNewIdentities()
        {
            using (var original = new PdfDocument())
            {
                original.Metadata.Title = "Krypton PDF";
                original.Metadata.Author = "Krypton Suite";
                original.Metadata.CreationDate = new DateTime(2026, 12, 24, 10, 30, 0, DateTimeKind.Utc);
                var page = original.AddPage(new PdfSize(400d, 600d));
                page.CropBox = new PdfRectangle(5d, 6d, 300d, 500d);
                page.Rotation = PdfPageRotation.Rotate90;

                using (var clone = original.Clone())
                {
                    Assert.That(clone.Id, Is.Not.EqualTo(original.Id));
                    Assert.That(clone.Metadata.Title, Is.EqualTo(original.Metadata.Title));
                    Assert.That(clone.Metadata.Author, Is.EqualTo(original.Metadata.Author));
                    Assert.That(clone.Metadata.CreationDate, Is.EqualTo(original.Metadata.CreationDate));
                    Assert.That(clone.Pages.Count, Is.EqualTo(1));
                    Assert.That(clone.Pages[0].Id, Is.Not.EqualTo(page.Id));
                    Assert.That(clone.Pages[0].CropBox, Is.EqualTo(page.CropBox));
                    Assert.That(clone.Pages[0].Rotation, Is.EqualTo(page.Rotation));
                }
            }
        }

        [Test]
        public void Metadata_NullStringsAreNormalisedToEmpty()
        {
            using (var document = new PdfDocument())
            {
                document.Metadata.Title = null;
                Assert.That(document.Metadata.Title, Is.Empty);
            }
        }

        [Test]
        public void Dispose_IsIdempotentAndPreventsFurtherDocumentOperations()
        {
            var document = new PdfDocument();
            document.AddPage();

            document.Dispose();
            document.Dispose();

            Assert.That(document.IsDisposed, Is.True);
            Assert.Throws<ObjectDisposedException>(() => document.AddPage());
            Assert.Throws<ObjectDisposedException>(() => document.Pages.ToArray());
            Assert.Throws<ObjectDisposedException>(() => { var ignored = document.Metadata; });
        }

        [Test]
        public void InsertAndMove_RejectInvalidIndices()
        {
            using (var document = new PdfDocument())
            {
                Assert.Throws<ArgumentOutOfRangeException>(() => document.InsertPage(-1, PdfSize.Letter));
                Assert.Throws<ArgumentOutOfRangeException>(() => document.MovePage(0, 0));
                document.AddPage();
                Assert.Throws<ArgumentOutOfRangeException>(() => document.MovePage(0, 1));
            }
        }

        [Test]
        public void RemovePage_RejectsNull()
        {
            using (var document = new PdfDocument())
            {
                Assert.Throws<ArgumentNullException>(() => document.RemovePage(null));
            }
        }
    }
}
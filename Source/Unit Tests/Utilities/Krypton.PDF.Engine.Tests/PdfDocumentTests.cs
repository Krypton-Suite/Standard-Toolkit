using System;
using System.Collections.Generic;
using System.Linq;

using Krypton.PDF.Engine;

using NUnit.Framework;

namespace Krypton.PDF.Engine.Tests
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
        public void DuplicatePage_InsertsIndependentCopyAfterSource()
        {
            using (var document = new PdfDocument())
            {
                var first = document.AddPage(new PdfSize(400d, 600d));
                first.Rotation = PdfPageRotation.Rotate90;

                var duplicate = document.DuplicatePage(first);

                Assert.That(document.Pages.Count, Is.EqualTo(2));
                Assert.That(document.Pages[0], Is.SameAs(first));
                Assert.That(document.Pages[1], Is.SameAs(duplicate));
                Assert.That(duplicate.Id, Is.Not.EqualTo(first.Id));
                Assert.That(duplicate.Rotation, Is.EqualTo(first.Rotation));

                duplicate.Rotation = PdfPageRotation.Rotate180;
                Assert.That(first.Rotation, Is.EqualTo(PdfPageRotation.Rotate90));
            }
        }

        [Test]
        public void DuplicatePage_RejectsPageFromAnotherDocument()
        {
            using (var first = new PdfDocument())
            using (var second = new PdfDocument())
            {
                var page = first.AddPage();
                Assert.Throws<ArgumentException>(() => second.DuplicatePage(page));
            }
        }

        [Test]
        public void PageCollection_IsReadOnly()
        {
            using (var document = new PdfDocument())
            {
                document.AddPage();
                Assert.That(((IList<PdfPage>)document.Pages).IsReadOnly, Is.True);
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
                Assert.Throws<ArgumentException>(() => page.CropBox = default(PdfRectangle));
                Assert.Throws<ArgumentException>(() => page.MediaBox = default(PdfRectangle));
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
                original.Metadata.CreationDate = new DateTimeOffset(2026, 12, 24, 10, 30, 0, TimeSpan.Zero);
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
            Assert.Throws<ObjectDisposedException>(() => { GC.KeepAlive(document.Metadata); });
        }

        [Test]
        public void AddAndInsert_RejectDefaultInvalidPageSize()
        {
            using (var document = new PdfDocument())
            {
                var addException = Assert.Throws<ArgumentException>(() => document.AddPage(default(PdfSize)));
                Assert.That(addException.ParamName, Is.EqualTo("size"));

                var insertException = Assert.Throws<ArgumentException>(() => document.InsertPage(0, default(PdfSize)));
                Assert.That(insertException.ParamName, Is.EqualTo("size"));
                Assert.That(document.Pages, Is.Empty);
            }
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
        public void Diagnostics_ExposeStableCodeSeverityAndMessage()
        {
            var diagnostic = new PdfDiagnostic("PDF0001", "Unsupported content.", PdfDiagnosticSeverity.Warning);

            Assert.That(diagnostic.Code, Is.EqualTo("PDF0001"));
            Assert.That(diagnostic.Message, Is.EqualTo("Unsupported content."));
            Assert.That(diagnostic.Severity, Is.EqualTo(PdfDiagnosticSeverity.Warning));
            Assert.Throws<ArgumentException>(() => new PdfDiagnostic(" ", "Message", PdfDiagnosticSeverity.Error));
            Assert.Throws<ArgumentOutOfRangeException>(() => new PdfDiagnostic("PDF0002", "Message", (PdfDiagnosticSeverity)99));
        }

        [Test]
        public void PdfExceptions_PreserveTypedContextAndDiagnostics()
        {
            var diagnostic = new PdfDiagnostic("PDF0003", "Invalid page box.", PdfDiagnosticSeverity.Error);
            var validation = new PdfValidationException("Document validation failed.", new[] { diagnostic });
            var unsupported = new PdfUnsupportedFeatureException("Encryption", "Encrypted documents are not supported.");
            var limit = new PdfLimitExceededException("MaxPages", 100, "Page limit exceeded.");

            Assert.That(validation.Diagnostics.Count, Is.EqualTo(1));
            Assert.That(validation.Diagnostics[0], Is.SameAs(diagnostic));
            Assert.That(unsupported.FeatureName, Is.EqualTo("Encryption"));
            Assert.That(limit.LimitName, Is.EqualTo("MaxPages"));
            Assert.That(limit.LimitValue, Is.EqualTo(100));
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
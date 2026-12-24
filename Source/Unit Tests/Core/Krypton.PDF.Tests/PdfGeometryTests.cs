using System;
using Krypton.PDF;
using NUnit.Framework;

namespace Krypton.PDF.Tests
{
    [TestFixture]
    public class PdfGeometryTests
    {
        [Test]
        public void PdfSize_RejectsNonPositiveAndNonFiniteDimensions()
        {
            Assert.That(default(PdfSize).IsValid, Is.False);
            Assert.Throws<ArgumentOutOfRangeException>(() => new PdfSize(0d, 10d));
            Assert.Throws<ArgumentOutOfRangeException>(() => new PdfSize(10d, -1d));
            Assert.Throws<ArgumentOutOfRangeException>(() => new PdfSize(double.NaN, 10d));
            Assert.Throws<ArgumentOutOfRangeException>(() => new PdfSize(10d, double.PositiveInfinity));
        }

        [Test]
        public void PdfSize_ProvidesStandardPageSizes()
        {
            Assert.That(PdfSize.Letter.Width, Is.EqualTo(612d));
            Assert.That(PdfSize.Letter.Height, Is.EqualTo(792d));
            Assert.That(PdfSize.A4.Width, Is.EqualTo(595.275590551d));
            Assert.That(PdfSize.A4.Height, Is.EqualTo(841.88976378d));
        }

        [Test]
        public void PdfPoint_RejectsNonFiniteCoordinates()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new PdfPoint(double.NaN, 1d));
            Assert.Throws<ArgumentOutOfRangeException>(() => new PdfPoint(1d, double.NegativeInfinity));
        }

        [Test]
        public void PdfRectangle_ValidatesDimensionsAndContains()
        {
            var outer = new PdfRectangle(0d, 0d, 612d, 792d);
            var inner = new PdfRectangle(10d, 20d, 100d, 200d);

            Assert.That(outer.Contains(inner), Is.True);
            Assert.That(inner.Contains(outer), Is.False);
            Assert.That(default(PdfRectangle).IsValid, Is.False);
            Assert.That(outer.Contains(default(PdfRectangle)), Is.False);
            Assert.Throws<ArgumentOutOfRangeException>(() => new PdfRectangle(0d, 0d, 0d, 10d));
            Assert.Throws<ArgumentOutOfRangeException>(() => new PdfRectangle(0d, 0d, 10d, double.NaN));
        }

        [Test]
        public void GeometryTypes_ImplementValueEquality()
        {
            Assert.That(new PdfSize(10d, 20d), Is.EqualTo(new PdfSize(10d, 20d)));
            Assert.That(new PdfPoint(1d, 2d), Is.EqualTo(new PdfPoint(1d, 2d)));
            Assert.That(new PdfRectangle(1d, 2d, 3d, 4d), Is.EqualTo(new PdfRectangle(1d, 2d, 3d, 4d)));
        }
    }
}
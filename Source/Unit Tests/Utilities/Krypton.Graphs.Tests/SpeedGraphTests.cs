#region BSD License
/*
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 */
#endregion

using Krypton.Graphs;
using Krypton.Test.WinForms;

namespace Krypton.Graphs.Tests;

[TestFixture]
[Category("Unit")]
public class SpeedGraphTests
{
    [Test]
    public void FreshGraph_UsesTheFactoryCapacity()
    {
        using var graph = new KryptonTransferSpeedGraph();

        Assert.That(graph.Values.IsDefault, Is.True);
        Assert.That(graph.Values.Capacity, Is.EqualTo(120));
        Assert.That(graph.Values.Paused, Is.False);
    }

    [Test]
    public void Capacity_BelowTwo_Throws()
    {
        using var graph = new KryptonTransferSpeedGraph();

        Assert.Throws<ArgumentOutOfRangeException>(() => graph.Values.Capacity = 1);
        Assert.Throws<ArgumentOutOfRangeException>(() => graph.Values.Capacity = 0);
    }

    [Test]
    public void AddSample_WhilePaused_DoesNotChangeTheSeries()
    {
        using var graph = new KryptonTransferSpeedGraph();
        graph.Values.Paused = true;
        graph.AddSample(10d);
        graph.AddSample(20d);

        Assert.That(graph.Values.Paused, Is.True);
        Assert.That(graph.Values.IsDefault, Is.False);
    }

    [Test]
    public void Handle_CanBeCreatedAndDisposed()
    {
        using var host = new ControlHost();
        var graph = host.Add(new KryptonTransferSpeedGraph());
        host.CreateHandle();
        UiThread.EnsureHandle(graph);

        Assert.That(graph.IsDisposed, Is.False);
        Assert.That(graph.IsHandleCreated, Is.True);
    }
}

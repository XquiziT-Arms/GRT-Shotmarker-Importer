using GrtPluginKit.Grt;
using Xunit;

namespace ShotMarker.Core.Tests;

public class SiblingPruneTests
{
    [Fact]
    public void PruningDeletesOnlyNamesItWroteItself()
    {
        string dir = Directory.CreateTempSubdirectory().FullName;
        try
        {
            string load = Path.Combine(dir, "MyLoad.grtload");
            GrtLoadDoc.CreateMinimal("284 Shehane", load).Save(load);

            string[] renamed =
            {
                "MyLoad_shotmarker_best_group.grtload",
                "MyLoad_shotmarker_20260101_120000 keep.grtload",
                "MyLoad_shotmarker_20260101_120000_keep.grtload",
                "MyLoad_shotmarker_20260101.grtload",
            };
            string[] snapshots =
            {
                "MyLoad_shotmarker_20260102_120000.grtload",
                "MyLoad_shotmarker_20260103_120000.grtload",
                "MyLoad_shotmarker_20260104_120000.grtload",
            };
            var written = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            foreach (string name in renamed.Concat(snapshots))
            {
                File.Copy(load, Path.Combine(dir, name));
                File.SetLastWriteTimeUtc(Path.Combine(dir, name), written = written.AddHours(1));
            }

            string outPath = GrtLoadDoc.Load(load).SaveSibling("shotmarker", "shotmarker");

            Assert.All(renamed, n => Assert.True(File.Exists(Path.Combine(dir, n)), n));
            // The new file and the two newest earlier ones stay; the oldest goes.
            Assert.True(File.Exists(outPath));
            Assert.False(File.Exists(Path.Combine(dir, snapshots[0])));
            Assert.True(File.Exists(Path.Combine(dir, snapshots[1])));
            Assert.True(File.Exists(Path.Combine(dir, snapshots[2])));
        }
        finally { Directory.Delete(dir, recursive: true); }
    }
}

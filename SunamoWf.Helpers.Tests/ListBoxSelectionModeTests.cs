namespace SunamoWf.Helpers.Tests;

/// <summary>
/// Tests of the selection mode handling of LBH_WF.
/// </summary>
public class ListBoxSelectionModeTests
{
    /// <summary>
    /// The selection mode stays unless one is passed.
    /// </summary>
    [Fact]
    public void SelectionModeChangesOnlyOnRequest()
    {
        using var listBox = new System.Windows.Forms.ListBox();
        _ = new SunamoWf.LBH_WF(listBox);
        Assert.Equal(System.Windows.Forms.SelectionMode.One, listBox.SelectionMode);

        _ = new SunamoWf.LBH_WF(listBox, System.Windows.Forms.SelectionMode.MultiExtended);
        Assert.Equal(System.Windows.Forms.SelectionMode.MultiExtended, listBox.SelectionMode);
    }
}

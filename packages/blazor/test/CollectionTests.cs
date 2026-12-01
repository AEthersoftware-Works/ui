using UiSdk.Core.Foundation.Forms;
using UiSdk.Core.Foundation.Selection;
using UiSdk.Core.Foundation.Toast;
using Xunit;

namespace UiSdk.Core.Tests;

public class CollectionTests
{
    [Fact]
    public void Number_input_steps_and_rejects_disabled()
    {
        var input = new NumberInputControl();
        input.Configure(false, null, 1, 0, 5, 1, true, false, null);

        Assert.False(input.StepBy(1));
        Assert.Equal(1, input.GetValue());
    }

    [Fact]
    public void Pagination_inserts_a_gap()
    {
        var pages = new PaginationControl();
        pages.Configure(false, null, 5, 10, null);

        Assert.Contains(null, pages.Pages());
        Assert.Equal(5, pages.GetPage());
    }

    [Fact]
    public void Listbox_arrow_selects_the_next_item()
    {
        var list = new ListboxControl();
        list.Configure(false, null, [], false, false, null);
        list.Register("a", false);
        list.Register("b", false);
        list.Press("a");

        list.Move(1);

        Assert.Equal(new[] { "b" }, list.GetValue());
    }

    [Fact]
    public void Toast_dismisses_by_id()
    {
        var store = new ToastStore();
        var item = store.Add("Saved");

        Assert.True(store.Dismiss(item.Id));
        Assert.Empty(store.Items);
    }

    [Fact]
    public void Otp_writes_one_slot()
    {
        var otp = new OtpControl();
        otp.Configure("", 4);

        Assert.Equal("7", otp.SetAt(0, '7'));
    }
}

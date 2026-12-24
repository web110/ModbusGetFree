using System.Windows.Forms;
namespace RTUDesk
{
    public partial class MainWindow
    {
        TestCenterWindow testCenterForm;
        void TestCenter()
        {
            if (testCenterForm == null || testCenterForm.IsDisposed)
                testCenterForm = new TestCenterWindow(this);
            ShowToolWindow(testCenterForm);
        }
    }
}

using System.Configuration;
using System.Data;
// using System.Windows; // 모호성 회피 위해 직접 전체 한정 사용

namespace Clipper
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : System.Windows.Application // System.Windows.Forms.Application 과 모호성 제거
    {
    }
}

using RFIDAssetManagment.ViewModels;
using System.ComponentModel;
using Xamarin.Forms;

namespace RFIDAssetManagment.Views
{
    public partial class ItemDetailPage : ContentPage
    {
        public ItemDetailPage()
        {
            InitializeComponent();
            BindingContext = new ItemDetailViewModel();
        }
    }
}
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Maui.Data;
using ShopList.Maui.Models;

namespace ShopList.Maui.ViewModel
{
    public partial class EditItemViewModel : 
      ObservableObject, IQueryAttributable
    {
        [ObservableProperty]
        private ShopListItem _item;

        public Func<ShopListItem, Task> RefreshParentAction { get; set; }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("Item", out var item))
            {
                Item = (ShopListItem)item;
            }
            if (query.TryGetValue("RefreshParentAction", out var refreshParetAction))
            {
                RefreshParentAction = (Func<ShopListItem, Task>)refreshParetAction;
            }
            query.Clear();
        }


        [RelayCommand]
        public async Task SaveAsync()
        {
            await AppSqliteDatabase.AddAsync(Item);
            await RefreshParentAction(Item);
            
            await Shell.Current.GoToAsync("..");

        }
    }
}
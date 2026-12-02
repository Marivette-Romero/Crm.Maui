using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Crm.Maui.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Crm.Maui.ViewsModels
{
    public partial class CustomerEditViewModel: CustomerDetailViewModel /*ObservableObject, IQueryAttributable */
    {
        [ObservableProperty]
        private bool _isNewItem;

        [ObservableProperty]
        private string _customerEditTitle;

        //[ObservableProperty]
        //private Customer _cust;

        //protected Func<Customer,Task> ParentRefreshAction {  get; set; }

        public override void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query != null)
            {
                //if (query.TryGetValue("Item", out var CurrentCustomer))
                //{
                //    Cust = (Customer)CurrentCustomer;
                //}
                //if (query.TryGetValue("ParameterRefreshAction",out object? parentRefreshAction))
                //{
                //    ParentRefreshAction = (Func<Customer, Task>)parentRefreshAction;
                //}

                if (query.TryGetValue("IsNewItem", out object? isNew))
                {
                    IsNewItem = (bool)isNew;
                    CustomerEditTitle = IsNewItem ? "Nuevo Contacto:" : "Editar Contacto";

                }
                base.ApplyQueryAttributes(query);
                query.Clear();
            }
        }

        [RelayCommand]
        public async Task SaveAsync()
        {
            //Guardar en la bd a nuevo cliente
            using CrmDbContext dbContext= new CrmDbContext();
            
//Actualización 01/12/2026: Creamos un if para reutilizar la patalla para un nuevo cliente o editar uno existente.
            if (IsNewItem)
            {
                await dbContext.Customers.AddAsync(Customer);
            }
            else
            {
                dbContext.Customers.Attach(Customer);
                dbContext.Entry(Customer).State = EntityState.Modified;
            }
            await dbContext.SaveChangesAsync();//Insert/Update

            /*Agregamos/Actualizamos el nuevo cliente a la colección Customers de la pantalla padre invocando 
             * a ParentRefreshAction*/
            await ParentRefreshAction(Customer);

            //regresar a la pantalla padre
            await Shell.Current.GoToAsync("..");
        }
    }
}

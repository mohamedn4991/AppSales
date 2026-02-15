using AppSales.Models;
using AppSales.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace AppSales.ViewModels
{
    public class MainCustomerViewModels: ObservableObject
    {
        private readonly CustomerServices _CustomerServices;
        public ObservableCollection<Customer> Customers { get; } = new();



        public MainCustomerViewModels()
        {
            _CustomerServices = new CustomerServices();
            _= LoadAllCustomer();

        }

        public async Task LoadAllCustomer()
        {
            var Customer = await _CustomerServices.GetCustomersAsync();
            Customers.Clear();
            foreach (var itme in Customer)
            {
                Customers.Add(itme);
            }
        }
    }
}

using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;


namespace AppSales.Models
{
    public partial class Customer:ObservableValidator
    {

        public int Id { get; set; }

        // ===== Name =====

        [ObservableProperty]
        [Required(ErrorMessage = "الاسم مطلوب")]
        [MinLength(3, ErrorMessage = "الاسم قصير")]
        private string name;

        // ===== Phone =====

        [ObservableProperty]
        [Required(ErrorMessage = "رقم الهاتف مطلوب")]
        [MinLength(10, ErrorMessage = "رقم الهاتف قصير")]
        private string phone;

        [ObservableProperty]
        private string address;

        [ObservableProperty]
        private string? notes;


        partial void OnNameChanged(string value)
        {
           ValidateProperty(value,nameof(Name)) ;
        }
        partial void OnPhoneChanged(string value)
        {
            ValidateProperty(value, nameof(Phone));
        }
    
       

    }
}

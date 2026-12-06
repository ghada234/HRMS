using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Helper
{
    public class Enums
    {
        public enum BadgeType
        {
            Team_Player = 1,
            Creative = 2,
            Expert = 3,
            Strategist = 4,
            Cooperative = 5,
        }

 

        public enum SignInStatus
        {
            Regular = 1,
            Casual = 2,
            Meeting = 3,
        }

        public enum SignOutStatus
        {
            Regular = 1,
            Casual = 2,
            Meeting = 3,
        }

        public enum LeaveDuration
        {
            FullDay = 1,
            HalfDay = 2,
            Hourly = 3,
        }
        public enum CalenderType
        {
            WorkingDay = 1,
            WeekEnd = 2,
            Vacation = 3,
        }
        public enum AssignmentPriorty
        {
            Low = 1,
            Medium = 2,
            High = 3,
            Critical = 4,
        }

        public enum ContractType
        {
            Contractual = 1,
            probationary = 2,
            Permenant = 3,
        }

        public enum ExitType
        {
            Resignation = 1,
            Retirement = 2,
            End_of_Contract = 3,
            End_of_Project = 4,
            Dismissal = 5,
            Layoff = 6,
            Termination_by_Mutual_Agreement = 7,
            End_of_Temporary_Appointment = 8,
            Death = 9,
            Abadonment = 10,
            //Forced_Resignation = 11,
        }
        public enum CurruncyType
        {
            Pound = 1,
            Dollar = 2,
        }
 
        public enum HRModule
        {
            // Payroll
            Salary = 1,
            Commission = 2,
            Loan = 3,
            Deduction = 4,
            Bouns = 5,
            //Timesheet
            Calender = 6,
            Attendance = 7,
            Phase = 8,
            Project = 9,

        }
        public enum Month
        {
            January = 1,
            February = 2,
            March = 3,
            April = 4,
            May = 5,
            June = 6,
            July = 7,
            August = 8,
            September = 9,
            October = 10,
            November = 11,
            December = 12,
        }
        public enum PaidStatus
        {
            Paid = 1,
            New = 2,
        }
        public enum WalletTransaction_Type
        {
            Plus = 1,
            Minus = 2,
        }
        public enum Admin_Commission_Type
        {
            Seller_Company = 1,
            Shipping_Company = 2,
        }
        public enum WalletType
        {
            Seller = 1,
            Shipping = 2,
            Customer = 3,
            User = 4,
        }
        public enum GL_IS_FOR
        {
            Supplier = 1,
            Customer = 2,
            Vendor = 3,
            Other = 4,
            OutletEG = 5,
            Shipping = 6,
        }
        public enum PromoCodesTypes
        {
            Total = 1,
            Categories = 2,
            Products = 3,
        }
        public enum RequsetStatus
        {
            New = 1,// New
            Deliverd = 2,//to customer
            Closed = 3,// Closed
            Canceled = 4,//Customer Cancel
            Shipped = 5,//From Seller
        }
        public enum SubscribtionType
        {
            Monthley = 1,
            Quarterly = 3,
            BiAnnual = 6,
            Annual = 12,
        }
        public enum ReturnsStatus
        {
            New = 1,// New
            Returned = 2,//to Seller
            Closed = 3,//Closed
            Canceled = 4,//Customer Cancel
            Shipped = 5,//From Customer
        }
        public enum ShippingStatus
        {
            New = 1,//just created
            Deliverd = 2,//to customer
            Closed = 3,
            Canceled = 4,//Customer Cancel
            Shipped = 5,//from seller
        }
        public enum StockStatus
        {
            New = 1,
            InStock = 2,
            OutOfStock = 3,
        }
        public enum UserLogsType
        {
            Create = 3,
            Edit = 5,
            Login = 6,
            Activations = 7,
            Delivred = 8,
            Closed = 9,
            Canceled = 10,
            isPublish = 11,
            isAvailable = 12,
            isFeatured = 13,
            isTopSales = 14,
            isNewArrival = 15,
            Shipped = 16,
        }
        public enum UserLogstables
        {
            Backups = 1,
            Careers = 2,
            Category = 3,
            Customer = 4,
            DynamicTexts = 5,
            FAQ = 6,
            Invoices = 7,
            Newsletter = 8,
            Packages = 9,
            Permissions = 10,
            Products = 11,
            PromoCodes = 12,
            Users = 13,
            Sellers = 14,
            ShippingCompanies = 15,
            ShippingCompanies_category = 15,
            AssignInvoiceToShippingCompanies = 16,
            Package_Invoice = 17,

        }
        public enum ProductStatus
        {
            New = 1,
            //Used = 2,
        }
        public enum PackageStatus
        {
            New = 1,
            Done = 2,
        }
        public enum OrderStatus
        {
            New = 1,
            Deliverd = 2,
            Closed = 3,
            Canceled = 4,
            Shipped = 5,

        }

        public enum Gender
        {



            Male = 1,

            Female = 2,


        }
        public enum MartialStatus
        {


            Single = 1,

            Married = 2,


            Divorced = 3,

            Separated = 4,

            In_A_Relationship = 5,

            Engaged = 6,


        }
        public enum PaymentType
        {
            Cash_On_Delivery = 1,
            Credit = 2,
            PayPal = 3,
            Etisalat_Cash = 4,
            Vodafone_Cash = 5,
            Orange_Cash = 6,
            WePay = 7,
            Bank_Transfeer = 8,
            Fawry = 9,
            AlAhlyPhoneCash = 10,
            OutletEG_Wallet = 11,
        }
        public enum PaymentStatus
        {
            Not_Paid = 1,
            Pending = 2,
            Paid = 3,
        }
        public enum SellerType
        {
            Wholesaler = 1,
            Retailer = 2,
            Factory = 3,
        }
 
        public static bool Has(System.Enum type, int value)
        {
            try
            {
                return (((int)(object)type & (int)(object)value) == (int)(object)value);
            }
            catch
            {
                return false;
            }
        }
        public static bool Is(System.Enum type, int value)
        {
            try
            {
                return (int)(object)type == (int)(object)value;
            }
            catch
            {
                return false;
            }
        }
        public static IDictionary<int, string> Load<TEnum>() where TEnum : struct
        {
            var enumerationType = typeof(TEnum);
            if (!enumerationType.IsEnum)
                throw new ArgumentException("Enumeration type is expected.");
            var dictionary = new Dictionary<int, string>();
            foreach (int value in Enum.GetValues(enumerationType))
            {
                var name = Enum.GetName(enumerationType, value);
                dictionary.Add(value, name);
            }
            return dictionary;
        }

    }

}

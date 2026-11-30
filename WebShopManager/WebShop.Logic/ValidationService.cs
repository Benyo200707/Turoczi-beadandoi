
using System;
using System.Globalization;
using System.IO;
using WebShop.DTO;

namespace WebShop.Logic
{
    public class ValidationService
    {
       
        public void ValidateFile(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException(
                    "Nem található a CSV fájl: " + path
                );
            }
        }

      
        public void ValidateFields(string[] data, int expectedFields, int row)
        {
            if (data.Length != expectedFields)
            {
                throw new Exception(
                    $"A(z) {row}. sorban nem megfelelő az oszlopok száma."
                );
            }

            for (int i = 0; i < data.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(data[i]))
                {
                    throw new Exception(
                        $"A(z) {row}. sorban hiányzó kötelező mező található. Oszlop: {i + 1}"
                    );
                }
            }
        }

       
        public DateTime ValidateDate(string value, int row)
        {
            if (!DateTime.TryParseExact(
                value,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime date))
            {
                throw new Exception(
                    $"Hibás dátumformátum a(z) {row}. sorban: {value}"
                );
            }

            return date;
        }

        
        public int ValidateInteger(string value, int row, string field)
        {
            if (!int.TryParse(value, out int number))
            {
                throw new Exception(
                    $"Nem megfelelő numerikus érték a(z) {row}. sorban: {field}"
                );
            }

            return number;
        }

     
        public decimal ValidateDecimal(string value, int row, string field)
        {
            if (!decimal.TryParse(
                value,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out decimal number))
            {
                throw new Exception(
                    $"Nem megfelelő numerikus érték a(z) {row}. sorban: {field}"
                );
            }

            return number;
        }

      
        public void ValidateQuantity(int quantity, int row)
        {
            if (quantity <= 0)
            {
                throw new Exception(
                    $"A mennyiség nem lehet nulla vagy negatív! Sor: {row}"
                );
            }
        }

       
        public void ValidatePrice(decimal price, int row)
        {
            if (price < 0)
            {
                throw new Exception(
                    $"Az ár nem lehet negatív! Sor: {row}"
                );
            }
        }

        public void ValidateProduct(Product product, string code, int row)
        {
            if (product == null)
            {
                throw new Exception(
                    $"Ismeretlen ProductCode a(z) {row}. sorban: {code}"
                );
            }
        }

      
        public void ValidateOrderDate(
            DateTime existingDate,
            DateTime newDate,
            string orderNumber,
            int row)
        {
            if (existingDate != newDate)
            {
                throw new Exception(
                    $"A(z) {orderNumber} rendeléshez eltérő dátum tartozik! Sor: {row}"
                );
            }
        }
    }
}

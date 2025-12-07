using System.Collections.ObjectModel;

namespace ProductManagerMauiApp
{

    public abstract class Product
    {
        public string? Name { get; set; }
        public decimal Price { get; set; }
        public string? Country { get; set; }
        public string? Description { get; set; }

        public abstract string Type { get; }
        public abstract string Details { get; }

        public string FullDescription =>
            $"Ціна: {Price} грн; Країна: {Country}; Опис: {Description}; {Details}";
    }

    public class Food : Product
    {
        public int ShelfLifeDays { get; set; }
        public int Quantity { get; set; }
        public string? Unit { get; set; }

        public override string Type => "Їжа";

        public override string Details =>
            $"Кількість: {Quantity} {Unit}; Термін придатності: {ShelfLifeDays} днів";
    }

    public class Book : Product
    {
        public int Pages { get; set; }
        public string? Publisher { get; set; }
        public string? Authors { get; set; }

        public override string Type => "Книга";

        public override string Details =>
            $"Сторінок: {Pages}; Видавництво: {Publisher}; Автори: {Authors}";
    }

    public partial class MainPage : ContentPage
    {
        public ObservableCollection<Product> Products { get; set; } = new ObservableCollection<Product>();

        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;

            Products.Add(new Food
            {
                Name = "Яблука",
                Price = 35,
                Country = "Україна",
                Description = "Свіжі червоні яблука",
                Quantity = 10,
                Unit = "кг",
                ShelfLifeDays = 14
            });

            Products.Add(new Book
            {
                Name = "Гаррі Поттер",
                Price = 299,
                Country = "Велика Британія",
                Description = "Фентезі роман",
                Pages = 450,
                Publisher = "Bloomsbury",
                Authors = "J.K. Rowling"
            });


            TypePicker.SelectedIndexChanged += (s, e) =>
            {
                string? value = TypePicker.SelectedItem?.ToString();

                FoodStack.IsVisible = value == "Їжа";
                BookStack.IsVisible = value == "Книга";
            };
        }

        private void AddProduct_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameEntry.Text)
                || string.IsNullOrWhiteSpace(TypePicker.SelectedItem?.ToString()))
                return;

            if (TypePicker.SelectedItem.ToString() == "Їжа")
            {
                if (!int.TryParse(QuantityEntry.Text, out int quantity)) return;
                if (!int.TryParse(ShelfLifeEntry.Text, out int shelf)) return;

                Products.Add(new Food
                {
                    Name = NameEntry.Text,
                    Price = decimal.TryParse(PriceEntry.Text, out var p) ? p : 0,
                    Country = CountryEntry.Text,
                    Description = DescriptionEntry.Text,
                    Quantity = quantity,
                    Unit = UnitEntry.Text,
                    ShelfLifeDays = shelf
                });
            }
            else
            {
                if (!int.TryParse(PagesEntry.Text, out int pages)) return;

                Products.Add(new Book
                {
                    Name = NameEntry.Text,
                    Price = decimal.TryParse(PriceEntry.Text, out var p) ? p : 0,
                    Country = CountryEntry.Text,
                    Description = DescriptionEntry.Text,
                    Pages = pages,
                    Publisher = PublisherEntry.Text,
                    Authors = AuthorsEntry.Text
                });
            }

            // Очищення
            NameEntry.Text = PriceEntry.Text = CountryEntry.Text = DescriptionEntry.Text = "";
            QuantityEntry.Text = UnitEntry.Text = ShelfLifeEntry.Text = "";
            PagesEntry.Text = PublisherEntry.Text = AuthorsEntry.Text = "";
            TypePicker.SelectedIndex = -1;
            FoodStack.IsVisible = false;
            BookStack.IsVisible = false;
        }

        private void RemoveProduct_Clicked(object sender, EventArgs e)
        {
            if (Products.Count > 0)
                Products.RemoveAt(Products.Count - 1);
        }

    }
}

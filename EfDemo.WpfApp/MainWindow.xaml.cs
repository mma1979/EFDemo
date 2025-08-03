using EfDemo.DataAcces;
using EfDemo.DataAcces.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace EfDemo.WpfApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private AppDbContext _context;
        private City _selectedCity;
        public MainWindow()
        {
            InitializeComponent();

            ServiceCollection services = new ServiceCollection();
            services.AddDbContext<EfDemo.DataAcces.AppDbContext>();

            var serviceProvider = services.BuildServiceProvider();
            _context = serviceProvider.GetRequiredService<AppDbContext>();

            LoadData();

        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            var searchText = searchTextBox.Text;
            if(string.IsNullOrWhiteSpace(searchText))
            {
                return;
            }
            else
            {
                var filteredCities = _context.Cities
                    .Where(c => c.Name.Contains(searchText))
                    .ToList();
                grid.ItemsSource = filteredCities;
            }
        }

        private void insertButton_Click(object sender, RoutedEventArgs e)
        {
            var lastId = _context.Cities.Max(c => c.Id);    

            var city = new City
            {
                Id = lastId+1,
                Name = newCityTextBox.Text
            };

            _context.Cities.Add(city);

            _context.SaveChanges();

            LoadData();
        }

        private void LoadData()
        {
            List<City> cities = _context.Cities.ToList();
            grid.ItemsSource = cities;
        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            var city = _context.Cities.FirstOrDefault(c => c.Id == _selectedCity.Id);

            if(city is null)
            {
                return;
            }

            city.Name = updateCityTextBox.Text;

            _context.SaveChanges();

            LoadData();
        }

        
        private void grid_CurrentCellChanged(object sender, EventArgs e)
        {
            var grid = sender as DataGrid;
            var currentItem = grid.SelectedItem as City;

            _selectedCity = currentItem;

            updateCityTextBox.Text = _selectedCity?.Name;
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var city = _context.Cities.FirstOrDefault(c => c.Id == _selectedCity.Id);
            if (city is null)
            {
                return;
            }

            _context.Cities.Remove(city);

            _context.SaveChanges();

            LoadData();
        }

        private void DeleteButton_Click_1(object sender, RoutedEventArgs e)
        {

        }

        private void SHowCustomersButton_Click(object sender, RoutedEventArgs e)
        {
            var customers = _context.Customers
                .Include(e=>e.Orders)
                .ToList();

            var customerOrders = customers.SelectMany(e => e.Orders);

            var orders = _context.Orders
                .Include(e => e.Customer)
                .ToList();
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Configuration;
using System.Windows;
using System.Data.SqlClient;
using System.Data;


namespace WPF_ZooMacDean
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        SqlConnection sqlConnection;
        public MainWindow()
        {
            InitializeComponent();

            string connectionString = ConfigurationManager.ConnectionStrings["WPF_ZooMacDean.Properties.Settings.DeanDBConnectionString"].ConnectionString;

            sqlConnection = new SqlConnection(connectionString);

            ViewZoos();
            ViewAnimals();
        }

        private void ViewZoos()
        {


            try
            {
                string qquery = "select * from Zoo";
                SqlDataAdapter sqlSomeDataAdapter = new SqlDataAdapter(qquery, sqlConnection);

                using (sqlSomeDataAdapter)
                {
                    DataTable aZooTable = new DataTable();

                    sqlSomeDataAdapter.Fill(aZooTable);
                    zoolistbox.DisplayMemberPath = "Location";
                    zoolistbox.SelectedValuePath = "Id";
                    zoolistbox.ItemsSource = aZooTable.DefaultView;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }


        }




        private void ViewAssociatedAnimals()
        {


            try
            {
                string qquery = "select * from Animal a inner join ZooAnimal " +
                    "za on a.Id = za.AnimalId where za.ZooID = @ZooID";

                SqlCommand someSqlCommand = new SqlCommand(qquery, sqlConnection);
                SqlDataAdapter sqlSomeDataAdapter = new SqlDataAdapter(someSqlCommand);

                using (sqlSomeDataAdapter)
                {
                    someSqlCommand.Parameters.AddWithValue("@ZooID", zoolistbox.SelectedValue);


                    DataTable theAnimalTable = new DataTable();

                    sqlSomeDataAdapter.Fill(theAnimalTable);
                    animalsListBox.DisplayMemberPath = "Name";
                    animalsListBox.SelectedValuePath = "Id";
                    animalsListBox.ItemsSource = theAnimalTable.DefaultView;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }


        }

        private void ViewAnimals()
        {


            try
            {
                string qquery = "select * from Animal";
                SqlDataAdapter sqlSomeDataAdapter = new SqlDataAdapter(qquery, sqlConnection);

                using (sqlSomeDataAdapter)
                {
                    DataTable theAnimals = new DataTable();

                    sqlSomeDataAdapter.Fill(theAnimals);
                    animal_list.DisplayMemberPath = "Name";
                    animal_list.SelectedValuePath = "Id";
                    animal_list.ItemsSource = theAnimals.DefaultView;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }


        }



        private void zoolistbox1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //show_the_selected_Zoo_in_TBox();
            if (zoolistbox.SelectedValue != null)
            {
                ViewAssociatedAnimals();
                show_the_selected_Zoo_in_TBox();
            }
        }

        private void deleteZoo_click(object sender, RoutedEventArgs e)
        {

            try 
            {
                string querry = "delete from Zoo where id = @ZooId";
                SqlCommand sqlCommandd = new SqlCommand(querry, sqlConnection);
                sqlConnection.Open();
                sqlCommandd.Parameters.AddWithValue("ZooId", zoolistbox.SelectedValue);
                sqlCommandd.ExecuteScalar();
                
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                sqlConnection.Close();
                ViewZoos();
            }
            
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Add_an_Animal_derr(object sender, RoutedEventArgs e)
        {

        }

        private void Add_Zoo_derr(object sender, RoutedEventArgs e)
        {
            try
            {
                string querry = "insert into Zoo values (@Location)";
                SqlCommand sqlCommandd = new SqlCommand(querry, sqlConnection);
                sqlConnection.Open();
                sqlCommandd.Parameters.AddWithValue("Location", MyTBox.Text);
                sqlCommandd.ExecuteScalar();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                sqlConnection.Close();
                ViewZoos();
            }
        }

        private void Add_ani_to_zo_click(object sender, RoutedEventArgs e)
        {
            //MessageBox.Show("Add_ani_to_zo_click clicked");

            try
            {
                string querry = "insert into ZooAnimal values (@ZooId, @AnimalId)";
                SqlCommand sqlCommandd = new SqlCommand(querry, sqlConnection);
                sqlConnection.Open();
                sqlCommandd.Parameters.AddWithValue("ZooId", zoolistbox.SelectedValue);
                sqlCommandd.Parameters.AddWithValue("AnimalId", animal_list.SelectedValue);
                sqlCommandd.ExecuteScalar();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                sqlConnection.Close();

                
                ViewAssociatedAnimals();


            }
        }

        private void delete_Animal_From_Zoo_click(object sender, RoutedEventArgs e)
        {
            //MessageBox.Show("delete_Animal_From_Zoo_click was pressed");

            if (zoolistbox.SelectedValue == null)
            {
                MessageBox.Show("Pick a zoo first 🙂");
                return;
            }

            if (animalsListBox.SelectedValue == null)
            {
                MessageBox.Show("Pick an associated animal to remove 🙂");
                return;
            }
            try
            {
                string querry = "DELETE FROM ZooAnimal WHERE ZooId = @ZooId AND AnimalId = @AnimalId";
                SqlCommand sqlCommandd = new SqlCommand(querry, sqlConnection);
                sqlConnection.Open();
                sqlCommandd.Parameters.AddWithValue("ZooId", zoolistbox.SelectedValue);
                sqlCommandd.Parameters.AddWithValue("AnimalId", animalsListBox.SelectedValue);
                sqlCommandd.ExecuteScalar();




            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                sqlConnection.Close();
                ViewAssociatedAnimals();
            }





        }




        private void Add_Animal_derr(object sender, RoutedEventArgs e)
        {

            MessageBox.Show("Add_Animal_derr clicked");


            try
            {
                string querry = "insert into Animal values (@Animal)";
                SqlCommand sqlCommandd = new SqlCommand(querry, sqlConnection);
                sqlConnection.Open();
                sqlCommandd.Parameters.AddWithValue("Animal", MyTBox.Text);
                sqlCommandd.ExecuteScalar();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                sqlConnection.Close();
                ViewAnimals();
            }
        }

        private void show_the_selected_Zoo_in_TBox()
        {
            try
            {
                string qquery = "select location from Zoo where ID = @SomeID";

                SqlCommand sqlCommandd = new SqlCommand(qquery, sqlConnection);
                SqlDataAdapter SqlDataAdapterrr = new SqlDataAdapter(sqlCommandd);

                using (SqlDataAdapterrr)
                {
                    sqlCommandd.Parameters.AddWithValue("SomeID", zoolistbox.SelectedValue);


                    DataTable zooDTable = new DataTable();

                    SqlDataAdapterrr.Fill(zooDTable);

                    MyTBox.Text = zooDTable.Rows[0]["Location"].ToString();


                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void show_the_selected_Animal_in_TBox()
        {
            try
            {
                string qquery = "select Name from Animal where ID = @AnimalID";

                SqlCommand sqlCommandd = new SqlCommand(qquery, sqlConnection);
                SqlDataAdapter SqlDataAdapterrr = new SqlDataAdapter(sqlCommandd);

                using (SqlDataAdapterrr)
                {
                    sqlCommandd.Parameters.AddWithValue("AnimalID", animal_list.SelectedValue);


                    DataTable someTable = new DataTable();

                    SqlDataAdapterrr.Fill(someTable);

                    MyTBox.Text = someTable.Rows[0]["Name"].ToString();


                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void animalsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //try
            //{
            //    string qquery = "select Name from Animal where ID = @AnimalID";

            //    SqlCommand sqlCommandd = new SqlCommand(qquery, sqlConnection);
            //    SqlDataAdapter SqlDataAdapterrr = new SqlDataAdapter(sqlCommandd);

            //    using (SqlDataAdapterrr)
            //    {
            //        sqlCommandd.Parameters.AddWithValue("AnimalID", animalsListBox.SelectedValue);


            //        DataTable someTable = new DataTable();

            //        SqlDataAdapterrr.Fill(someTable);

            //        MyTBox.Text = someTable.Rows[0]["Name"].ToString();


            //    }

            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //}
        }

        private void all_adnimals_Lbox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (animal_list.SelectedValue != null)
            {
                show_the_selected_Animal_in_TBox();
            }
        }


        private void UpdateThe_Zoo_Click(object sender, RoutedEventArgs e)
        {

            //MessageBox.Show("Add_Animal_derr clicked");


            try
            {
                string querry = "Update Zoo Set Location = @Location where Id = @Id" ;
                SqlCommand sqlCommandd = new SqlCommand(querry, sqlConnection);
                sqlConnection.Open();
                sqlCommandd.Parameters.AddWithValue("Location", MyTBox.Text);
                sqlCommandd.Parameters.AddWithValue("Id", zoolistbox.SelectedValue);
                sqlCommandd.ExecuteScalar();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                sqlConnection.Close();
                ViewZoos();
            }
        }



        private void Update_Animal_Click(object sender, RoutedEventArgs e)
        {

            //MessageBox.Show("Add_Animal_derr clicked");


            try
            {
                string querry = "Update Animal Set Name = @Name where Id = @Id";
                SqlCommand sqlCommandd = new SqlCommand(querry, sqlConnection);
                sqlConnection.Open();
                sqlCommandd.Parameters.AddWithValue("Name", MyTBox.Text);
                sqlCommandd.Parameters.AddWithValue("Id", animal_list.SelectedValue);
                sqlCommandd.ExecuteScalar();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                sqlConnection.Close();
                ViewAnimals();
            }
        }
                
    }



}

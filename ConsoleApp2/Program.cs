/*
    author: khaled yasser mehriz
    date:   26-2-2026
    project: Depi small project using c#

    /// do not forget to rate this project :)
 */

using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Security.Cryptography.X509Certificates;

namespace ConsoleApp2
{
    public class Program
    {
        ClinicService myClinicService = new ClinicService();
        public void ShowMainMenu()
        {
            Console.WriteLine("\t\t\t\t\t     ======================");
            Console.WriteLine("\t\t\t\t\t\tMain Menu Screen");
            Console.WriteLine("\t\t\t\t\t     ======================");


            Console.WriteLine("\n\t\t\t\t\t      Chose Operation: ");
            Console.WriteLine("\t\t\t\t\t      [1] Add Patient");
            Console.WriteLine("\t\t\t\t\t      [2] List Patients");
            Console.WriteLine("\t\t\t\t\t      [3] Search Patient");
            Console.WriteLine("\t\t\t\t\t      [4] Create Appointment");
            Console.WriteLine("\t\t\t\t\t      [5] View Patient Appointments");
            Console.WriteLine("\t\t\t\t\t      [6] Update Appointment Status");
            Console.WriteLine("\t\t\t\t\t      [7] Exit");

        }
       
       public void AddPatientScreen()
        {
            Console.WriteLine("\t\t\t\t\t     ============================");
            Console.WriteLine("\t\t\t\t\t\tAdd New Patient Screen");
            Console.WriteLine("\t\t\t\t\t     ============================");

            myClinicService.AddPatient();
        }

        public void ListPatientsScreen()
        {
            Console.WriteLine("\t\t\t\t\t     ==========================");
            Console.WriteLine("\t\t\t\t\t\tList Patients Screen");
            Console.WriteLine("\t\t\t\t\t     ==========================");

            myClinicService.ListPatients();
        }
        public void CreateAppointmentScreen()
        {
            Console.WriteLine("\t\t\t\t\t     =====================================");
            Console.WriteLine("\t\t\t\t\t\tCreating New Appointment Screen");
            Console.WriteLine("\t\t\t\t\t     =====================================");

            myClinicService.CreateAppointment();
        }
        public void ViewAppointmentScreen()
        {
            Console.WriteLine("\t\t\t\t\t     =======================================");
            Console.WriteLine("\t\t\t\t\t\tView Patients Appointments Screen");
            Console.WriteLine("\t\t\t\t\t     =======================================");

            myClinicService.ViewPatientAppointments();
        }
        public void SearchPatientScreen()
        {
            Console.WriteLine("\t\t\t\t\t     ============================");
            Console.WriteLine("\t\t\t\t\t\tSearch Patients Screen");
            Console.WriteLine("\t\t\t\t\t     ============================");

            Patient p1 = myClinicService.SearchPatient();
            if (p1.Id == 0)
            {
                Console.WriteLine("\nNot Found");
            }
            else
            {
                Console.WriteLine("\nPatient Found!");
                Console.WriteLine("==========================");
                Console.WriteLine("Name : " + p1.GetFullName());
                Console.WriteLine("Id : " + p1.Id);
                Console.WriteLine("Phone : " + p1.phone);
                Console.WriteLine("Age : " + p1.age);
                Console.WriteLine("==========================");
            }
        }
        
        public void UpdateAppointmentStatusScreen()
        {
            Console.WriteLine("\t\t\t\t\t     =======================================");
            Console.WriteLine("\t\t\t\t\t\tUpdate Appointment Status Screen");
            Console.WriteLine("\t\t\t\t\t     =======================================");

            myClinicService.UpdateAppointmentStatus();
        }
        
        public void ResetScreen()
        {
            Console.Clear();
        }
        public void EndProgram()
        {
            Console.Clear();
            Console.WriteLine("\nProgram Ends :)");
        }

        public void Start()
        {
            ResetScreen();
            ShowMainMenu();
            char ChooseAgain = 'N';
            do
            {
                ResetScreen();
                ShowMainMenu();
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        {
                            ResetScreen();
                            AddPatientScreen();
                            break;
                        }
                    case 2:
                        {
                            ResetScreen();
                            ListPatientsScreen();
                            break;
                        }
                    case 3:
                        {
                            ResetScreen();
                            SearchPatientScreen();
                            break;
                        }
                    case 4:
                        {
                            ResetScreen();
                            CreateAppointmentScreen();
                            break;
                        }
                    case 5:
                        {
                            ResetScreen();
                            ViewAppointmentScreen();
                            break;
                        }
                    case 6:
                        {
                            ResetScreen();
                            UpdateAppointmentStatusScreen();
                            break;
                        }
                    case 7: 
                        {
                            EndProgram();
                            break;
                        }
                }
                Console.WriteLine("\nif you want to go to main menu press [y] Otherwise press [n]...");
                ChooseAgain = char.Parse(Console.ReadLine());

            } while (ChooseAgain == 'Y' || ChooseAgain == 'y');
        }
        public static void Main(string[] args)
        {
            Program p = new Program();
            p.Start();
        }
    }
}
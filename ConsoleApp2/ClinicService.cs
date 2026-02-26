using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security.Cryptography;

namespace ConsoleApp2
{
    public class ClinicService
    {
        private List<Patient> myPatients = new List<Patient>();
        private List<Appointment> myAppointments = new List<Appointment>();
        private static string ValidatePhoneNotEmpty()
        {
            Console.Write("\nPlease enter patient Phone: ");
            string pPhone = Console.ReadLine();
            while (pPhone == "")
            {
                Console.WriteLine("\nInvalid empty phone , enter it again: ");
                pPhone = Console.ReadLine();
            }
            return pPhone;
        }
        bool isPatientExist(int pId)
        {
            foreach (Patient p in myPatients)
            {
                if (p.Id == pId)
                {
                    return true;
                }
            }
            return false;
        }
      
        public void AddPatient()
        {
            Console.Write("\nPlease enter patient first name: ");
            string pFirstName = Console.ReadLine();

            Console.Write("\nPlease enter patient last name: ");
            string pLastName = Console.ReadLine();

            Console.Write("\nPlease enter patient age: ");
            int pAge = int.Parse(Console.ReadLine());

            string pPhone = ValidatePhoneNotEmpty();

            Patient p1 = new Patient(pFirstName, pLastName, pAge, pPhone);
            myPatients.Add(p1);

            Console.Write("\nPatient added successfully with id : " + p1.Id);
        }
        public void ListPatients()
        {
            int i = 1;
            foreach (Patient p in myPatients)
            {
                Console.WriteLine("\nPatient " + i + " : ");
                Console.WriteLine("==========================");
                Console.WriteLine("Id : " + p.Id);
                Console.WriteLine("Name : " + p.GetFullName());
                Console.WriteLine("Age : " + p.age);
                Console.WriteLine("==========================");
                i++;
            }

        }

        public Patient SearchPatient()
        {
            Console.Write("\nPlease enter patient name: ");
            string name = Console.ReadLine();
            foreach (Patient p in myPatients)
            {
                if (p.firstName == name)
                {
                    return p;
                }
            }
            return new Patient("", "", 0, "",true);
        }

        public void CreateAppointment()
        {
            Console.Write("Please enter patient id : ");
            int pId = int.Parse(Console.ReadLine());
            bool isExist = isPatientExist(pId);
            if (isExist == false)
            {
                Console.Write("Patient with " + pId + " is not exist");
                return;
            }
           
            Console.Write("\nPlease enter appointment date (yy-mm-dd) : ");
            DateTime userDate = DateTime.Parse(Console.ReadLine());
            if(userDate < DateTime.Now.Date) 
            {
                Console.Write("\nInvalid :( , This date is in past");
                return;
            }

            Console.Write("\nPlease enter appointment id : ");
            int appId = int.Parse(Console.ReadLine());

            Console.Write("\nPlease enter doctor name : ");
            string docName = Console.ReadLine();

            Console.Write("\nPlease enter appointment status : ");
            string status = Console.ReadLine();

            Appointment app1 = new Appointment(appId, pId, docName, userDate, status);
            myAppointments.Add(app1);
            Console.Write("\nAppointment created successfully with id : " + app1.appId);
        }
        public void ViewPatientAppointments()
        {
            int i = 1;
            foreach (Appointment app in myAppointments)
            {
                Console.WriteLine("\nPatient Appointment " + i + ":- \n");

                Console.WriteLine("==========================");
                Console.WriteLine("Appointment Id : " + app.appId);
                Console.WriteLine("Appointment Date : " + app.date.Date);
                Console.WriteLine("Patient Id : " + app.patientId);
                Console.WriteLine("Doctor Name : " + app.doctorName);
                Console.WriteLine("Appointment Status : " + app.status);
                Console.WriteLine("==========================");
                i++;
            }
        }
        
        public Appointment GetAppointmentById(int parAppId)
        {
            foreach (Appointment app in myAppointments)
            {
                if (app.appId == parAppId)
                {
                    return app;
                }
            }
            return new Appointment(0, 0, "", DateTime.MinValue, "");
        }
        public void UpdateAppointmentStatus()
        {
            Console.Write("\nPlease Enter Appointment Id : ");
            int appId = int.Parse(Console.ReadLine());

            Appointment app1 = GetAppointmentById(appId);
            if (app1.appId == 0)
            {
                Console.WriteLine("\nThis Appointment does not exist!!");
                return;
            }

            Console.Write("\nPlease Enter updated status: ");
            string updatedStatus = Console.ReadLine();
            app1.status = updatedStatus;
            Console.WriteLine("\nStatus Updated Successfully!!");
        }
    }
}
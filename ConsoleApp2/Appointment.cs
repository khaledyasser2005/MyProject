using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class Appointment
    {
        //properties
        public int appId {  get; set; }
        public int patientId { get; set; }
        public string doctorName { get; set; }
        public DateTime date { get; set; }
        public string status { get; set; }

        public Appointment(int parAppId , int parPatientId, string parDoctorName, DateTime parDate, string parStatus)
        {
            appId = parAppId;
            patientId = parPatientId;
            date = parDate;
            doctorName = parDoctorName;
            status = parStatus;
        }
       

    }
}

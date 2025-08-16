using hospital.model;
using Hospital.dbcontext;
using hospital.services;
using System;

namespace hospital
{
    internal class Program
    {
        public static void ShowMenuDoctors()
        {
            
            Console.WriteLine("\n--- Doctors Menu ---");
            Console.WriteLine("-----------------------");
            Console.WriteLine(" | 1. Add Doctor        |");
            Console.WriteLine("-----------------------");
            Console.WriteLine(" | 2. View Doctors      |");
            Console.WriteLine("-----------------------");
            Console.WriteLine(" | 3. Update Doctor     |");
            Console.WriteLine("-----------------------");
            Console.WriteLine(" | 4. Delete Doctor     |");
            Console.WriteLine("-----------------------");
            Console.WriteLine(" | 5. Back to Main Menu |");
            Console.WriteLine("------------------------");
        }
        public static void ShowMenuPatients()
        {
            Console.WriteLine("\n--- Patients Menu ---");
            Console.WriteLine("------------------------");
            Console.WriteLine("| 1. Add Patient       |");
            Console.WriteLine("------------------------");
            Console.WriteLine("| 2. View Patients     |");
            Console.WriteLine("------------------------");
            Console.WriteLine("| 3. Update Patient    |");
            Console.WriteLine("------------------------");
            Console.WriteLine("| 4. Delete Patient    |");
            Console.WriteLine("------------------------");
            Console.WriteLine("| 5. Back to Main Menu |");
            Console.WriteLine("------------------------");
        }
        public static void ShowMenuCitas()
        {
            Console.WriteLine("\n--- Citas Menu ---");
            Console.WriteLine("-----------------------");
            Console.WriteLine(" | 1. Add Cita         |");
            Console.WriteLine("------------------------");
            Console.WriteLine("| 2. View Citas        |");
            Console.WriteLine("------------------------");
            Console.WriteLine("| 3. Update Cita       |");
            Console.WriteLine("------------------------");
            Console.WriteLine("| 4. Delete Cita       |");
            Console.WriteLine("------------------------");
            Console.WriteLine("| 5. Back to Main Menu |");
            Console.WriteLine("------------------------");
        }
        public static void ShowMenuHistori()
        {
            Console.WriteLine("\n--- Historial Menu ---");
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("| 1. Create Historial             |");
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("| 2. View Historial               |");
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("| 3. View Historial by Date Range |");
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("| 4. View Historial by Patient    |");
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("| 5. Back to Main Menu            |");
            Console.WriteLine("-----------------------------------");
        }
        static void Main(string[] args)
        {
            string mainOption;
            do
            {
                Console.WriteLine("\nWelcome to the Hospital Management System!");
                Console.WriteLine("----------------------------");
                Console.WriteLine("| Please select an option: |");
                Console.WriteLine("----------------------------");
                Console.WriteLine("| 1. Manage Doctors        |");
                Console.WriteLine("----------------------------");
                Console.WriteLine("| 2. Manage Patients       |");
                Console.WriteLine("----------------------------");
                Console.WriteLine("| 3. Manage Citas          |");
                Console.WriteLine("----------------------------");
                Console.WriteLine("| 4. Manage Historial      |");
                Console.WriteLine("----------------------------");
                Console.WriteLine("| 5. Exit                  |");
                Console.WriteLine("----------------------------"); 
                
                mainOption = Console.ReadLine();

                switch (mainOption)
                {
                    case "1": 
                        string doctorOption;
                        do
                        {
                            ShowMenuDoctors();
                            doctorOption = Console.ReadLine();
                            switch (doctorOption)
                            {
                                case "1":
                                    Console.Write("Enter Doctor Name: ");
                                    string name = Console.ReadLine();
                                    Console.Write("Enter Doctor Lastname: ");
                                    string lastname = Console.ReadLine();
                                    Console.Write("Enter Doctor Cellphone: ");
                                    string cellphone = Console.ReadLine();
                                    Console.Write("Enter Doctor Especialidad: ");
                                    string especialidad = Console.ReadLine();
                                    DocServices.AddDoctor(name, lastname, cellphone, especialidad);
                                    break;
                                case "2":
                                    var doctors = DocServices.GetDoctors();
                                    foreach (var doc in doctors)
                                    {
                                        Console.WriteLine($"ID: {doc.ID}, Name: {doc.Name}, Lastname: {doc.Lastname}, Cellphone: {doc.Cellphone}, Especialidad: {doc.Especialidad}");
                                    }
                                    break;
                                case "3":
                                    Console.Write("Enter Doctor ID to update: ");
                                    int idUpdate = int.Parse(Console.ReadLine());
                                    var doctor = DocServices.GetDoctorById(idUpdate);
                                    if (doctor != null)
                                    {
                                        Console.Write("New Name: ");
                                        doctor.Name = Console.ReadLine();
                                        Console.Write("New Lastname: ");
                                        doctor.Lastname = Console.ReadLine();
                                        Console.Write("New Cellphone: ");
                                        doctor.Cellphone = Console.ReadLine();
                                        Console.Write("New Especialidad: ");
                                        doctor.Especialidad = Console.ReadLine();
                                        DocServices.UpdateDoctor(doctor);
                                    }
                                    else Console.WriteLine("Doctor not found.");
                                    break;
                                case "4":
                                    Console.Write("Enter Doctor ID to delete: ");
                                    int idDelete = int.Parse(Console.ReadLine());
                                    DocServices.DeleteDoctor(idDelete);
                                    break;
                            }
                        } while (doctorOption != "5");
                        break;
                    case "2": 
                        string patientOption;
                        do
                        {
                            ShowMenuPatients();
                            patientOption = Console.ReadLine();
                            switch (patientOption)
                            {
                                case "1":
                                    Console.Write("Enter Patient Name: ");
                                    string pname = Console.ReadLine();
                                    Console.Write("Enter Patient Lastname: ");
                                    string plastname = Console.ReadLine();
                                    Console.Write("Enter Patient Cellphone: ");
                                    string pcell = Console.ReadLine();
                                    pacientesCervices.AddPaciente(pname, plastname, pcell);
                                    break;
                                case "2":
                                    var patients = pacientesCervices.GetPacientes();
                                    foreach (var p in patients)
                                    {
                                        Console.WriteLine($"|ID: {p.ID}|, Name: {p.Name}|, Lastname: {p.Lastname}, Cellphone|: {p.Cellphone}|");
                                    }
                                    break;
                                case "3":
                                    Console.Write("Enter Patient ID to update: ");
                                    int pid = int.Parse(Console.ReadLine());
                                    var patient = pacientesCervices.GetPacienteById(pid);
                                    if (patient != null)
                                    {
                                        Console.Write("New Name: ");
                                        patient.Name = Console.ReadLine();
                                        Console.Write("New Lastname: ");
                                        patient.Lastname = Console.ReadLine();
                                        Console.Write("New Cellphone: ");
                                        patient.Cellphone = Console.ReadLine();
                                        pacientesCervices.UpdatePaciente(patient);
                                    }
                                    else Console.WriteLine("Patient not found.");
                                    break;
                                case "4":
                                    Console.Write("Enter Patient ID to delete: ");
                                    int pidDel = int.Parse(Console.ReadLine());
                                    pacientesCervices.DeletePaciente(pidDel);
                                    break;
                            }
                        } while (patientOption != "5");
                        break;
                    case "3":
                        string citaOption;
                        do
                        {
                            ShowMenuCitas();
                            citaOption = Console.ReadLine();
                            switch (citaOption)
                            {
                                case "1":
                                    Console.Write("Enter Paciente ID: ");
                                    int pacienteId = int.Parse(Console.ReadLine());
                                    Console.Write("Enter Doctor ID: ");
                                    int doctorId = int.Parse(Console.ReadLine());
                                    Console.Write("Enter Date (yyyy-MM-dd ): ");
                                    DateTime date = DateTime.Parse(Console.ReadLine());
                                    CitasServices.AddCita(pacienteId, doctorId, date);
                                    break;
                                case "2":
                                    var citas = CitasServices.GetCitas();
                                    foreach (var c in citas)
                                    {
                                        Console.WriteLine($"|ID: {c.ID}|, PacienteID: {c.PacienteID} |, DoctorID: {c.DoctorID}|, Date: {c.Date}|");
                                    }
                                    break;
                                case "3":
                                    Console.Write("Enter Cita ID to update: ");
                                    int citaId = int.Parse(Console.ReadLine());
                                    var cita = CitasServices.GetCitaById(citaId);
                                    if (cita != null)
                                    {
                                        Console.Write("New Paciente ID: ");
                                        cita.PacienteID = int.Parse(Console.ReadLine());
                                        Console.Write("New Doctor ID: ");
                                        cita.DoctorID = int.Parse(Console.ReadLine());
                                        Console.Write("New Date (yyyy-MM-dd HH:mm): ");
                                        cita.Date = DateTime.Parse(Console.ReadLine());
                                        CitasServices.UpdateCita(cita);
                                    }
                                    else Console.WriteLine("Cita not found.");
                                    break;
                                case "4":
                                    Console.Write("Enter Cita ID to delete: ");
                                    int cidDel = int.Parse(Console.ReadLine());
                                    CitasServices.DeleteCita(cidDel);
                                    break;
                            }
                        } while (citaOption != "5");
                        break;
                    case "4": 
                        string histOption;
                        do
                        {
                            ShowMenuHistori();
                            histOption = Console.ReadLine();

                            switch (histOption)
                            {
                                case "1": 
                                    Console.Write("Enter Doctor ID: ");
                                    int doctorIdH = int.Parse(Console.ReadLine());
                                    Console.Write("Enter Patient ID: ");
                                    int pacienteIdH = int.Parse(Console.ReadLine());
                                    Console.Write("Enter Diagnosis Details: ");
                                    string detalles = Console.ReadLine();

                                    HistorialService.CrearHistorial(doctorIdH, pacienteIdH, detalles);
                                    break;

                                case "2": 
                                    var historiales = HistorialService.ObtenerHistorial();
                                    
                                    break;

                                case "3": 
                                    Console.Write("Enter start date (yyyy-MM-dd): ");
                                    DateTime start = DateTime.Parse(Console.ReadLine());
                                    
                                    var historialPorFecha = HistorialService.ObtenerHistorial();
                                   
                                    break;
                                case "4":
                                    Console.WriteLine("Filter Historial by Patient ID");

                                    Console.Write("Enter Patient ID to filter: ");
                                    int pacienteIdFilter = int.Parse(Console.ReadLine());
                                    var historialPorPaciente = HistorialService.ObtenerHistorialPorPaciente(pacienteIdFilter);                                   
                                    break;
                            }
                        } while (histOption != "5");
                        break;

                    case "5":
                        Console.WriteLine("Exiting system...");
                        break;

                    default:
                        Console.WriteLine("Invalid option. Try again.");
                        break;
                }
            } while (mainOption != "5");
        }
    }
}

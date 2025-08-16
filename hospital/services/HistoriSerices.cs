using System;
using System.Collections.Generic;
using System.Linq;
using Hospital.dbcontext;
using hospital.model;
using Microsoft.EntityFrameworkCore;

namespace hospital.services
{
    public class HistorialService
    {
        public static List<Historial> ObtenerHistorial()
        {
            using var db = new ClinicaContext();

            var historial = db.Historiales
                              .OrderByDescending(h => h.Date)
                              .ToList();

            var doctores = db.Doctores
                             .Where(d => historial.Select(h => h.DoctorID).Contains(d.ID))
                             .ToList();

            var pacientes = db.Pacientes
                              .Where(p => historial.Select(h => h.PacienteID).Contains(p.ID))
                              .ToList();         
            foreach (var h in historial)
            {
                var doctor = doctores.FirstOrDefault(d => d.ID == h.DoctorID);
                var paciente = pacientes.FirstOrDefault(p => p.ID == h.PacienteID);

                string nombreDoctor = doctor != null ? doctor.Name : "Desconocido";
                string nombrePaciente = paciente != null ? paciente.Name : "Desconocido";

                Console.WriteLine($"|HistorialID: {h.ID}|, Fecha: {h.Date}|, Doctor: {nombreDoctor}|, Paciente: {nombrePaciente}|, CitaID: {h.CitaID}|, Detalles: {h.Detalles}|");
            }

            return historial;
        }

        public static List<Historial> ObtenerHistorialPorPaciente(int pacienteId)
        {
            using var db = new ClinicaContext();

            
            var historial = db.Historiales
                              .Where(h => h.PacienteID == pacienteId)
                              .OrderByDescending(h => h.Date)
                              .ToList();

            
            var doctores = db.Doctores
                             .Where(d => historial.Select(h => h.DoctorID).Contains(d.ID))
                             .ToList();

            
            foreach (var h in historial)
            {
                var doctor = doctores.FirstOrDefault(d => d.ID == h.DoctorID);
                string nombreDoctor = doctor != null ? doctor.Name : "Desconocido";

                Console.WriteLine($"|ID: {h.ID}|, CitaID: {h.CitaID}|, Doctor: {nombreDoctor}|, PacienteID: {h.PacienteID}|, Fecha: {h.Date}|, Detalles: {h.Detalles}|");
            }

            return historial;
        }


        public static List<Historial> ObtenerHistorial(DateTime start, DateTime end)
        {
            using var db = new ClinicaContext();

            var s = start.Date;
            var e = end.Date;

            return db.Historiales
                .Include(h => h.DoctorID)
                .Include(h => h.PacienteID)
                .Where(h => h.Date.Date >= s && h.Date.Date <= e)
                .OrderByDescending(h => h.Date)
                .ToList();
        }

        public static void CrearHistorial(int doctorId, int pacienteId, string detalles)
        {
            using var db = new ClinicaContext();

            
            var ultimaCita = db.Citas
                .Where(c => c.DoctorID == doctorId && c.PacienteID == pacienteId)
                .OrderByDescending(c => c.Date)
                .FirstOrDefault();

            if (ultimaCita == null)
            {
                Console.WriteLine("No hay citas registradas para este paciente con ese doctor.");
                return;
            }

            var historial = new Historial
            {
                DoctorID = doctorId,
                PacienteID = pacienteId,
                CitaID = ultimaCita.ID,
                Date = DateTime.Now,
                Detalles = detalles
            };

            db.Historiales.Add(historial);
            db.SaveChanges();

            Console.WriteLine(" Historial creado correctamente con la última cita del paciente.");
        }
    }
}

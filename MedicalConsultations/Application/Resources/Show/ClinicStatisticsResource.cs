namespace wirachain_backend.MedicalConsultations.Application.Resources.Show;

public class DiagnosisCountResource
{
    public string Diagnosis { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class ClinicStatisticsResource
{
    // Average attendances per day in the last 30 days and in the 30 days before.
    public double AverageDailyAttendanceLastMonth { get; set; }
    public double AverageDailyAttendancePreviousMonth { get; set; }
    // Percentage change between both periods (null when there is no previous data).
    public double? AttendanceGrowthPercentage { get; set; }
    // Patients whose first consultation in the clinic happened in the current month.
    public int NewPatientsThisMonth { get; set; }
    // Most frequent diagnoses in the clinic.
    public IList<DiagnosisCountResource> TopDiagnoses { get; set; } = new List<DiagnosisCountResource>();
    // Consultations done in the current month.
    public int ConsultationsThisMonth { get; set; }
    // Average number of consultations per patient.
    public double AverageVisitsPerPatient { get; set; }
}

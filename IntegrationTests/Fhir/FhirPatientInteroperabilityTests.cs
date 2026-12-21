using System.Text;
using Hl7.Fhir.Model;
using Hl7.Fhir.Serialization;
using Microsoft.Extensions.Options;
using wirachain_backend.Shared.Domain.Enumerations;
using wirachain_backend.Shared.Integration.Fhir.Adapters;
using wirachain_backend.Shared.Integration.Fhir.Service;
using wirachain_backend.Shared.Integration.Fhir.Settings;
using Xunit;
using DomainPatient = wirachain_backend.Patients.Domain.Models.Patient;
using FhirPatient = Hl7.Fhir.Model.Patient;
using Task = System.Threading.Tasks.Task;

namespace wirachain_backend.IntegrationTests.Fhir;

/// <summary>
/// Integration between the WiraChain FHIR adapter/service and an external HL7 FHIR R4 server.
/// A patient is published through <see cref="FhirPatientService"/>, read back by a standard FHIR
/// search on its identity document, and validated with the server's $validate operation.
/// </summary>
[Trait("Category", "Integration")]
public class FhirPatientInteroperabilityTests
{
    private static readonly string FhirBaseUrl =
        Environment.GetEnvironmentVariable("FHIR_BASE_URL") ?? "http://localhost:8090/fhir";

    private readonly HttpClient _httpClient = new();
    private readonly FhirJsonParser _parser = new();
    private readonly FhirJsonSerializer _serializer = new();

    private static DomainPatient BuildPatient(string documentNumber) => new()
    {
        Id = Guid.NewGuid(),
        FirstName = "Lucía",
        LastName = "Quispe Mamani",
        Gender = Gender.Female,
        DateOfBirth = new DateTime(1994, 3, 17),
        Phone = "+51 987 654 321",
        Email = $"lucia.{documentNumber}@example.pe",
        DocumentNumber = documentNumber
    };

    private FhirPatientService CreateService() =>
        new(Options.Create(new FhirSettings { BaseUrl = FhirBaseUrl }), _serializer, _httpClient, _parser);

    private async Task<FhirPatient?> SearchByDocumentAsync(string documentNumber)
    {
        var url = $"{FhirBaseUrl}/Patient?identifier=" +
                  Uri.EscapeDataString($"{FhirPatientAdapter.DocumentNumberSystem}|{documentNumber}");
        var bundle = _parser.Parse<Bundle>(await _httpClient.GetStringAsync(url));
        return bundle.Entry.Count == 1 ? (FhirPatient)bundle.Entry[0].Resource : null;
    }

    [Fact]
    public async Task PublishedPatient_IsRetrievableByDocument_WithoutDataLoss()
    {
        var documentNumber = Random.Shared.Next(60000000, 69999999).ToString();
        var source = BuildPatient(documentNumber);

        await CreateService().CreateAsync(source.ToFhirPatient());
        var received = await SearchByDocumentAsync(documentNumber);

        Assert.NotNull(received);
        Assert.Equal(source.FirstName, received!.Name[0].Given.Single());
        Assert.Equal(source.LastName, received.Name[0].Family);
        Assert.Equal(AdministrativeGender.Female, received.Gender);
        Assert.Equal("1994-03-17", received.BirthDate);
        Assert.Equal(source.Phone, received.Telecom.Single(t => t.System == ContactPoint.ContactPointSystem.Phone).Value);
        Assert.Equal(source.Email, received.Telecom.Single(t => t.System == ContactPoint.ContactPointSystem.Email).Value);
        Assert.Equal(source.Id.ToString(),
            received.Identifier.Single(i => i.System == "http://wirachain.org/patients").Value);
    }

    [Fact]
    public async Task PublishedPatient_IsConformantWithFhirR4BasePatientProfile()
    {
        var documentNumber = Random.Shared.Next(60000000, 69999999).ToString();
        await CreateService().CreateAsync(BuildPatient(documentNumber).ToFhirPatient());
        var received = await SearchByDocumentAsync(documentNumber);
        Assert.NotNull(received);

        var content = new StringContent(await _serializer.SerializeToStringAsync(received!), Encoding.UTF8,
            "application/fhir+json");
        var response = await _httpClient.PostAsync($"{FhirBaseUrl}/Patient/$validate", content);
        var outcome = _parser.Parse<OperationOutcome>(await response.Content.ReadAsStringAsync());

        var errors = outcome.Issue.Where(i => i.Severity is OperationOutcome.IssueSeverity.Error
            or OperationOutcome.IssueSeverity.Fatal).ToList();
        Assert.True(errors.Count == 0, string.Join("; ", errors.Select(e => e.Diagnostics)));
    }
}

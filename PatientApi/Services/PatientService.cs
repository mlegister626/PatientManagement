using PatientApi.Dtos;
using PatientApi.Entities;
using PatientApi.Repositories;
using PatientApi.Exceptions;
namespace PatientApi.Services
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _patientRepository;
        private readonly IFacilityRepository _facilityRepository;
        public PatientService(IPatientRepository patientRepository, IFacilityRepository facilityRepository)
        {
            _patientRepository = patientRepository;
            _facilityRepository = facilityRepository;
        }

        public async Task<IEnumerable<PatientDto>> GetAllPatientsAsync()
        {
            var patients = await _patientRepository.GetAllAsync();
            return patients is null ? throw new NotFoundException("No patients found.") : patients.Select(MapToDto);
        }

        public async Task<PatientDto?> GetPatientByIdAsync(int patientId)
        {
            var patient = await _patientRepository.GetByIdAsync(patientId);
            return patient is null ? throw new NotFoundException($"Patient with ID {patientId} not found.") : MapToDto(patient);
        }

        public async Task<PatientDto> CreatePatientAsync(CreatePatientDto dto)
        {
            await checkFacilityExistsAsync(dto.FacilityId);

            var entity = new Patient
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                DOB = dto.DOB,
                FacilityId = dto.FacilityId
            };

            var created = await _patientRepository.AddAsync(entity);
            return MapToDto(created);
        }

        public async Task<bool> UpdatePatientAsync(int patientId, UpdatePatientDto dto)
        {
            var patient = await _patientRepository.GetByIdAsync(patientId);

            if (patient is null)
            {
                throw new NotFoundException($"Patient with ID {patientId} not found.");
            }

            await checkFacilityExistsAsync(dto.FacilityId);

            var entity = new Patient
            {
                PatientId = patientId,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                DOB = dto.DOB,
                FacilityId = dto.FacilityId
            };

            return await _patientRepository.UpdateAsync(entity);
        }

        public async Task<bool> DeletePatientAsync(int patientId)
        {
            var patient = await _patientRepository.GetByIdAsync(patientId);
            if (patient is null)
            {
                throw new NotFoundException($"Patient with ID {patientId} not found.");
            }
            return await _patientRepository.DeleteAsync(patientId);
        }

        private static PatientDto MapToDto(Patient patient)
        {
            return new PatientDto
            {
                PatientId = patient.PatientId,
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                DOB = patient.DOB,
                FacilityId = patient.FacilityId
            };
        }

        private async Task<bool> checkFacilityExistsAsync(int facilityId)
        {
            if (await _facilityRepository.ExistsAsync(facilityId) == false)
            {
                throw new NotFoundException($"Facility with ID {facilityId} not found");
            }
            return true;
        }
    }
}

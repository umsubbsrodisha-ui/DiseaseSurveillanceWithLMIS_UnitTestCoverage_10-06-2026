

//One caution: because your Notification table has a unique index on CaseRecordId + Type, 
//SendFacilityNotification and then SendNotification may conflict if both insert NewCase. 
//If you get duplicate-key error, we’ll adjust service to reuse existing notification instead of inserting twice.
using MediatR;
using Surveillance.Application.DTOs;
using Surveillance.Application.Features.Dashboard.Notifications;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Application.Interfaces.Services;
using Surveillance.Domain.Entities;
using Surveillance.Domain.Enums;
using System.Text.RegularExpressions;


namespace Surveillance.Application.Features.Cases.Commands
{
    public class CreateCaseHandler : IRequestHandler<CreateCaseCommand, int>
    {


        
        private readonly IRepository _repository;
        private readonly INotificationService _notificationService;
        private readonly IMediator _mediator;
        private readonly IGeocodingService _geocodingService;
        private readonly IWardBoundaryService _wardBoundaryService;
        public CreateCaseHandler(
            IRepository repository,
            INotificationService notificationService,
            IMediator mediator,
            IGeocodingService geocodingService, 
            IWardBoundaryService wardBoundaryService)
        {
            
           
            _repository = repository;   
            _notificationService = notificationService;
            _mediator = mediator;
            _geocodingService = geocodingService;
            _wardBoundaryService = wardBoundaryService;
        }

        public async Task<int> Handle(
            CreateCaseCommand request,
            CancellationToken cancellationToken)
        {
            ValidateRequest(request);

            var disease = await _repository.GetDiseaseByIdAsync(
                request.DiseaseId);

            if (disease == null)
                throw new Exception("Selected disease was not found.");

            request.DiseaseName = disease.Name;

            //          Console.WriteLine($"GEOCODING ADDRESS: {request.AddressOfPatient}");

            //          var geoSearchAddress =
            //$"{request.Locality}, {request.City}, {request.District}, {request.State}, India";





            //          Console.WriteLine($"GEOCODING SEARCH ADDRESS: {geoSearchAddress}");

            //          var geoResult = await _geocodingService.GeocodeAsync(
            //              geoSearchAddress,
            //              cancellationToken);
            //          Console.WriteLine($"GEOCODING SUCCESS: {geoResult.Success}");
            //          Console.WriteLine($"LAT: {geoResult.Latitude}, LNG: {geoResult.Longitude}");
            //          Console.WriteLine($"ERROR: {geoResult.ErrorMessage}");


           // Console.WriteLine($"GEOCODING ADDRESS: {request.AddressOfPatient}");

            GeocodingResultDto geoResult = new();
            WardDetectionResultDto wardResult = new();

            var addressAttempts = new[]
            {
    $"{request.Locality}, {request.City}, {request.State}, India",
    $"{request.Locality}, {request.City}, India",
    $"{request.City}, {request.State}, India",
    $"{request.Pincode}, India"
};


          



            foreach (var address in addressAttempts)
            {
               // Console.WriteLine($"GEOCODING TRY: {address}");

                geoResult = await _geocodingService.GeocodeAsync(
                    address,
                    cancellationToken);

                if (geoResult.Success)
                {
                    Console.WriteLine($"GEOCODING FOUND: {address}");
                    break;
                }
            }



            //Console.WriteLine($"GEOCODING SUCCESS: {geoResult.Success}");
            //Console.WriteLine($"LAT: {geoResult.Latitude}, LNG: {geoResult.Longitude}");
            //Console.WriteLine($"ERROR: {geoResult.ErrorMessage}");

            if (geoResult.Success)
            {
                 wardResult =
                    await _wardBoundaryService.DetectWardAsync(
                        geoResult.Latitude!.Value,
                        geoResult.Longitude!.Value,
                        cancellationToken);

                if (wardResult.Success)
                {
                    // using geocoding ward service no matter what is entered by user ..we are entering proper ward value
                    //from geocoding service no matter what the  user input be.. because user can enter wrong ward value
                    //and that can create problem in future for analysis and outbreak detection
                    request.Ward = wardResult.WardNo;

                    Console.WriteLine(
                        $"AUTO WARD DETECTED: {wardResult.WardNo}");
                }
            }


            if (!geoResult.Success)
            {
                // Optional: log later
                //continue saving the case
            }

            var caseRecord = new CaseRecord
            {
                PatientName = request.PatientName.Trim(),
                Phone = request.Phone.Trim(),

                DiseaseId = disease.Id,
                DiseaseName = disease.Name,

                Latitude = geoResult.Success ? geoResult.Latitude : null,
                Longitude = geoResult.Success ? geoResult.Longitude : null,

                DateOfBirth = request.DateOfBirth.HasValue
    ? DateTime.SpecifyKind(request.DateOfBirth.Value.Date, DateTimeKind.Utc)
    : null,


                AddressOfPatient = ReplaceWardInAddress(request.AddressOfPatient,request.Ward),

                OnsetDate = DateTime.SpecifyKind(
                    request.OnsetDate,
                    DateTimeKind.Utc),

                DateReported = DateTime.SpecifyKind(
                    request.DateReported,
                    DateTimeKind.Utc),

                CreatedDate = DateTime.UtcNow,

                IsCommunicable = disease.IsNotifiable,

                Status = CaseStatus.Suspected,

                FacilityId = request.FacilityId,

                UserId = request.UserId,

                Gender = request.Gender.Trim(),

                HouseNoOrStreet = request.HouseNoOrStreet.Trim(),
                Locality = request.Locality.Trim(),
                Ward = wardResult.WardNo ,
                City = request.City.Trim(),
                District = request.District.Trim(),
                State = request.State.Trim(),
                Pincode = request.Pincode.Trim(),

                //Latitude = request.Latitude,
                //Longitude = request.Longitude,
            }; 

            await _repository.AddCaseAsync(
                caseRecord,
                request.SymptomIds,
                request.SampleTypeIds,
                request.LabTestIds);

            if (caseRecord.IsCommunicable)
            {
                await _notificationService.SendFacilityNotification(
                    caseRecord.Id,
                    caseRecord.FacilityId,
                    NotificationType.NewCase,
                    "LT",
                    "MB",
                    "MO");

                await _notificationService.SendNotification(
                    caseRecord.Id,
                    NotificationType.NewCase);
            }

            await _mediator.Publish(
                new DashboardDataRefreshed(),
                cancellationToken);

            return caseRecord.Id;
        }


        private static string ReplaceWardInAddress(
    string address,
    string? correctedWard)
        {
            if (string.IsNullOrWhiteSpace(address))
                return string.Empty;

            if (string.IsNullOrWhiteSpace(correctedWard))
                return address.Trim();

            var cleanedAddress = Regex.Replace(
                address,
                @"Ward\s*\d+",
                $"Ward {correctedWard}",
                RegexOptions.IgnoreCase);

            if (!Regex.IsMatch(
                    cleanedAddress,
                    @"Ward\s*\d+",
                    RegexOptions.IgnoreCase))
            {
                cleanedAddress = $"{cleanedAddress.Trim()}, Ward {correctedWard}";
            }

            return cleanedAddress.Trim();
        }

        private static void ValidateRequest(CreateCaseCommand request)
        {
            if (string.IsNullOrWhiteSpace(request.PatientName))
                throw new Exception("Patient name is required.");

            if (request.PatientName.Length > 100)
                throw new Exception("Patient name cannot exceed 100 characters.");

            if (string.IsNullOrWhiteSpace(request.Phone))
                throw new Exception("Phone number is required.");

            if (!Regex.IsMatch(request.Phone, @"^[6-9]\d{9}$"))
                throw new Exception("Enter a valid 10-digit mobile number.");

            if (request.DateOfBirth == null)
                throw new Exception("Date of birth is required.");

            if (request.DateOfBirth.Value.Date > DateTime.Today)
                throw new Exception("Date of birth cannot be in the future.");

        

            if (request.DiseaseId <= 0)
                throw new Exception("Please select a disease.");

            if (string.IsNullOrWhiteSpace(request.AddressOfPatient))
                throw new Exception("Patient address is required.");

            if (request.AddressOfPatient.Length > 300)
                throw new Exception("Address cannot exceed 300 characters.");

            if (request.OnsetDate.Date > DateTime.Today)
                throw new Exception("Symptom start date cannot be in the future.");

            if (request.DateReported.Date > DateTime.Today)
                throw new Exception("Date reported cannot be in the future.");

            if (request.OnsetDate.Date > request.DateReported.Date)
                throw new Exception("Symptom start date cannot be after reported date.");

            if (request.FacilityId <= 0)
                throw new Exception("Facility is required.");

            if (string.IsNullOrWhiteSpace(request.UserId))
                throw new Exception("User is required.");

            if (request.SymptomIds == null || !request.SymptomIds.Any())
                throw new Exception("Please select at least one symptom.");

            if (request.SampleTypeIds == null || !request.SampleTypeIds.Any())
                throw new Exception("Please select at least one sample type.");

            if (request.LabTestIds == null || !request.LabTestIds.Any())
                throw new Exception("Please select at least one lab test.");






            if (string.IsNullOrWhiteSpace(request.Gender))
                throw new Exception("Gender is required.");

            if (string.IsNullOrWhiteSpace(request.HouseNoOrStreet))
                throw new Exception("House / Street is required.");

            if (request.HouseNoOrStreet.Length > 150)
                throw new Exception("House / Street cannot exceed 150 characters.");

            if (string.IsNullOrWhiteSpace(request.Locality))
                throw new Exception("Locality is required.");

            if (request.Locality.Length > 100)
                throw new Exception("Locality cannot exceed 100 characters.");

            if (string.IsNullOrWhiteSpace(request.Ward))
                throw new Exception("Ward is required.");

            if (!int.TryParse(request.Ward, out var wardNo))
                throw new Exception("Ward must be a number.");

            if (wardNo < 1 || wardNo > 67)
                throw new Exception("Ward must be between 1 and 67.");

            if (string.IsNullOrWhiteSpace(request.City))
                throw new Exception("City is required.");

            if (request.City.Length > 100)
                throw new Exception("City cannot exceed 100 characters.");

            if (string.IsNullOrWhiteSpace(request.District))
                throw new Exception("District is required.");

            if (request.District.Length > 100)
                throw new Exception("District cannot exceed 100 characters.");

            if (string.IsNullOrWhiteSpace(request.State))
                throw new Exception("State is required.");

            if (request.State.Length > 100)
                throw new Exception("State cannot exceed 100 characters.");

            if (string.IsNullOrWhiteSpace(request.Pincode))
                throw new Exception("Pincode is required.");

            if (!Regex.IsMatch(request.Pincode, @"^\d{6}$"))
                throw new Exception("Enter valid 6-digit pincode.");












        }
    }
}


































//using MediatR;
//using Surveillance.Application.Features.Dashboard.Notifications;
//using Surveillance.Application.Interfaces.Repositories;
//using Surveillance.Application.Interfaces.Services;
//using Surveillance.Domain.Entities;
//using Surveillance.Domain.Enums;

//namespace Surveillance.Application.Features.Cases.Commands
//{
//    public class CreateCaseHandler : IRequestHandler<CreateCaseCommand, int>
//    {
//        private readonly IRepository _repository;
//        private readonly INotificationService _notificationService;
//        private readonly IMediator _mediator;

//        public CreateCaseHandler(
//            IRepository repository,
//            INotificationService notificationService,
//            IMediator mediator)
//        {
//            _repository = repository;
//            _notificationService = notificationService;
//            _mediator = mediator;
//        }

//        public async Task<int> Handle(
//            CreateCaseCommand request,
//            CancellationToken cancellationToken)
//        {
//            var disease = await _repository.GetDiseaseByIdAsync(
//                request.DiseaseId);

//            if (disease == null)
//                throw new Exception("Selected disease was not found.");

//            request.DiseaseName = disease.Name;

//            var caseRecord = new CaseRecord
//            {
//                PatientName = request.PatientName,
//                Phone = request.Phone,

//                DiseaseId = disease.Id,
//                DiseaseName = disease.Name,

//                DateOfBirth = request.DateOfBirth,
//                Age = request.Age,

//                AddressOfPatient = request.AddressOfPatient,

//                OnsetDate = DateTime.SpecifyKind(
//                    request.OnsetDate,
//                    DateTimeKind.Utc),

//                DateReported = DateTime.SpecifyKind(
//                    request.DateReported,
//                    DateTimeKind.Utc),

//                CreatedDate = DateTime.UtcNow,

//                IsCommunicable = disease.IsNotifiable,

//                Status = CaseStatus.Suspected,

//                FacilityId = request.FacilityId,

//                UserId = request.UserId
//            };

//            await _repository.AddCaseAsync(
//                caseRecord,
//                request.SymptomIds,
//                request.SampleTypeIds,
//                request.LabTestIds);

//            if (caseRecord.IsCommunicable)
//            {
//                await _notificationService.SendFacilityNotification(
//                    caseRecord.Id,
//                    caseRecord.FacilityId,
//                    NotificationType.NewCase,
//                    "LT",
//                    "MB",
//                    "MO");

//                await _notificationService.SendNotification(
//                    caseRecord.Id,
//                    NotificationType.NewCase);
//            }

//            await _mediator.Publish(
//                new DashboardDataRefreshed(),
//                cancellationToken);

//            return caseRecord.Id;
//        }
//    }
//}


































//using MediatR;
//using Surveillance.Application.Features.Dashboard.Notifications;
//using Surveillance.Application.Interfaces.Repositories;
//using Surveillance.Application.Interfaces.Services;
//using Surveillance.Domain.Entities;
//using Surveillance.Domain.Enums;

//namespace Surveillance.Application.Features.Cases.Commands
//{
//    public class CreateCaseHandler : IRequestHandler<CreateCaseCommand, int>
//    {
//        private readonly IRepository _repository;
//        private readonly INotificationService _notificationService;
//        private readonly IMediator _mediator;

//        private static readonly List<string> OutbreakDiseases = new()
//        {
//            "Dengue", "Malaria", "Chikungunya", "Zika Virus Disease", "COVID-19",
//            "Influenza (ILI/SARI)", "Tuberculosis", "Measles", "Rubella",
//            "Varicella (Chickenpox)", "Mumps", "Diphtheria",
//            "Pertussis (Whooping Cough)", "Acute Flaccid Paralysis (Polio)",
//            "Meningitis", "AES/JE", "Cholera", "ADD", "Typhoid",
//            "Hepatitis A & E", "Hepatitis B", "Hepatitis C", "Leptospirosis",
//            "Scrub Typhus", "Rabies", "Tetanus", "Plague", "Anthrax",
//            "Brucellosis", "Kala-azar", "Filariasis", "Leprosy", "HIV/AIDS", "HFMD"
//        };

//        public CreateCaseHandler(
//            IRepository repository,
//            INotificationService notificationService,
//            IMediator mediator)
//        {
//            _repository = repository;
//            _notificationService = notificationService;
//            _mediator = mediator;
//        }

//        public async Task<int> Handle(
//            CreateCaseCommand request,
//            CancellationToken cancellationToken)
//        {
//            bool isCommunicable = OutbreakDiseases.Any(d =>
//                d.Equals(request.DiseaseName, StringComparison.OrdinalIgnoreCase));

//            var caseRecord = new CaseRecord
//            {
//                PatientName = request.PatientName,
//                Phone = request.Phone,
//                DiseaseName = request.DiseaseName,
//                AddressOfPatient = request.AddressOfPatient,
//                OnsetDate = DateTime.SpecifyKind(request.OnsetDate, DateTimeKind.Utc),
//                DateReported = DateTime.SpecifyKind(request.DateReported, DateTimeKind.Utc),
//                CreatedDate = DateTime.UtcNow,
//                IsCommunicable = isCommunicable,
//                Status = CaseStatus.Suspected,
//                FacilityId = request.FacilityId,
//                UserId = request.UserId
//            };

//            await _repository.AddCaseAsync(
//                caseRecord,
//                request.SymptomIds,
//                request.SampleTypeIds,
//                request.LabTestIds);

//            if (caseRecord.IsCommunicable)
//            {
//                await _notificationService.SendFacilityNotification(
//                    caseRecord.Id,
//                    caseRecord.FacilityId,
//                    NotificationType.NewCase,
//                    "LT",
//                    "MB",
//                    "MO");

//                await _notificationService.SendNotification(
//                    caseRecord.Id,
//                    NotificationType.NewCase);
//            }

//            await _mediator.Publish(
//                new DashboardDataRefreshed(),
//                cancellationToken);

//            return caseRecord.Id;
//        }
//    }
//}








































//using MediatR;
//using Surveillance.Application.Features.Dashboard.Notifications;
//using Surveillance.Application.Interfaces.Repositories;
//using Surveillance.Application.Interfaces.Services;
//using Surveillance.Domain.Entities;
//using Surveillance.Domain.Enums;

//namespace Surveillance.Application.Features.Cases.Commands
//{





//        public class CreateCaseHandler : IRequestHandler<CreateCaseCommand, int>
//        {
//            private readonly IRepository _repository;
//            private readonly INotificationService _notificationService;
//            private readonly IMediator _mediator;

//            private static readonly List<string> OutbreakDiseases = new()
//        {
//            "Dengue", "Malaria", "Chikungunya", "Zika Virus Disease", "COVID-19",
//            "Influenza (ILI/SARI)", "Tuberculosis", "Measles", "Rubella",
//            "Varicella (Chickenpox)", "Mumps", "Diphtheria",
//            "Pertussis (Whooping Cough)", "Acute Flaccid Paralysis (Polio)",
//            "Meningitis", "AES/JE", "Cholera", "ADD", "Typhoid",
//            "Hepatitis A & E", "Hepatitis B", "Hepatitis C", "Leptospirosis",
//            "Scrub Typhus", "Rabies", "Tetanus", "Plague", "Anthrax",
//            "Brucellosis", "Kala-azar", "Filariasis", "Leprosy", "HIV/AIDS", "HFMD"
//        };

//            public CreateCaseHandler(
//                IRepository repository,
//                INotificationService notificationService,
//                IMediator mediator)
//            {
//                _repository = repository;
//                _notificationService = notificationService;
//                _mediator = mediator;
//            }

//            public async Task<int> Handle(
//                CreateCaseCommand request,
//                CancellationToken cancellationToken)
//            {
//                bool isCommunicable = OutbreakDiseases.Any(d =>
//                    d.Equals(request.DiseaseName, StringComparison.OrdinalIgnoreCase));

//                var caseRecord = new CaseRecord
//                {
//                    PatientName = request.PatientName,
//                    Phone = request.Phone,
//                    DiseaseName = request.DiseaseName,
//                    AddressOfPatient = request.AddressOfPatient,
//                    OnsetDate = DateTime.SpecifyKind(request.OnsetDate, DateTimeKind.Utc),
//                    DateReported = DateTime.SpecifyKind(request.DateReported, DateTimeKind.Utc),
//                    CreatedDate = DateTime.UtcNow,
//                    IsCommunicable = isCommunicable,
//                    Status = CaseStatus.Suspected,
//                    FacilityId = request.FacilityId,
//                    UserId = request.UserId
//                };

//                await _repository.AddCaseAsync(
//                    caseRecord,
//                    request.SymptomIds,
//                    request.SampleTypeIds,
//                    request.LabTestIds);

//                if (caseRecord.IsCommunicable)
//                {

//                await _notificationService.SendFacilityNotification(
//    caseRecord.Id,
//    caseRecord.FacilityId,
//    NotificationType.NewCase,
//    "LT",
//    "MB",
//    "MO");
//                await _notificationService.SendNotification(
//                        caseRecord.Id,
//                        NotificationType.NewCase);
//                }

//                await _mediator.Publish(
//                    new DashboardDataRefreshed(),
//                    cancellationToken);

//                return caseRecord.Id;
//            }
//        }











//public class CreateCaseHandler : IRequestHandler<CreateCaseCommand, int>
//{
//    private readonly IRepository _repository;
//    private readonly INotificationService _notificationService;
//    private readonly IMediator _mediator;

//    private static readonly List<string> OutbreakDiseases = new()
//    {
//        "Dengue","Malaria","Chikungunya","Zika Virus Disease","COVID-19",
//        "Influenza (ILI/SARI)","Tuberculosis","Measles","Rubella",
//        "Varicella (Chickenpox)","Mumps","Diphtheria",
//        "Pertussis (Whooping Cough)","Acute Flaccid Paralysis (Polio)",
//        "Meningitis","AES/JE","Cholera","ADD","Typhoid",
//        "Hepatitis A & E","Hepatitis B","Hepatitis C","Leptospirosis",
//        "Scrub Typhus","Rabies","Tetanus","Plague","Anthrax","Brucellosis",
//        "Kala-azar","Filariasis","Leprosy","HIV/AIDS","HFMD"
//    };

//    public CreateCaseHandler(
//        IRepository repository,
//        INotificationService notificationService,
//        IMediator mediator)
//    {
//        _repository = repository;
//        _notificationService = notificationService;
//        _mediator = mediator;
//    }

//    public async Task<int> Handle(CreateCaseCommand request, CancellationToken cancellationToken)
//    {
//        bool isCommunicable = OutbreakDiseases
//            .Any(d => d.Equals(request.DiseaseName, StringComparison.OrdinalIgnoreCase));

//        var caseRecord = new CaseRecord
//        {
//            PatientName = request.PatientName,
//            Phone = request.Phone,
//            DiseaseName = request.DiseaseName,
//            Symptoms = request.Symptoms,
//            AddressOfPatient = request.AddressOfPatient,
//            OnsetDate = DateTime.SpecifyKind(request.OnsetDate, DateTimeKind.Utc),
//            DateReported = DateTime.SpecifyKind(request.DateReported, DateTimeKind.Utc),
//            CreatedDate = DateTime.UtcNow,
//            IsCommunicable = isCommunicable,
//            Status = CaseStatus.Suspected,
//            FacilityId = request.FacilityId,
//            UserId = request.UserId
//        };

//        await _repository.AddCaseAsync(caseRecord);

//        if (caseRecord.IsCommunicable)
//        {
//            await _notificationService.SendNotification(
//                caseRecord.Id,
//                NotificationType.NewCase);
//        }

//        await _mediator.Publish(new DashboardDataRefreshed(), cancellationToken);

//        return caseRecord.Id;
//    }
//}

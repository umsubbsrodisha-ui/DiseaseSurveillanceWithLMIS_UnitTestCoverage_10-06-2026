using System;
using System.Reflection;
using Xunit;
using Surveillance.Application.Features.Cases.Commands;
using System.Collections.Generic;

namespace Surveillance.Application.Tests
{
    public class CreateCaseHandlerValidationTests
    {
        private static void InvokeValidate(CreateCaseCommand cmd)
        {
            var t = typeof(Surveillance.Application.Features.Cases.Commands.CreateCaseHandler);
            var m = t.GetMethod("ValidateRequest", BindingFlags.NonPublic | BindingFlags.Static);
            if (m == null) throw new Exception("ValidateRequest method not found");
            try
            {
                m.Invoke(null, new object[] { cmd });
            }
            catch (TargetInvocationException tie)
            {
                // rethrow inner for assert
                throw tie.InnerException!;
            }
        }

        private static string InvokeReplaceWard(string address, string? ward)
        {
            var t = typeof(Surveillance.Application.Features.Cases.Commands.CreateCaseHandler);
            var m = t.GetMethod("ReplaceWardInAddress", BindingFlags.NonPublic | BindingFlags.Static);
            if (m == null) throw new Exception("ReplaceWardInAddress method not found");
            var result = m.Invoke(null, new object[] { address, ward });
            return result as string ?? string.Empty;
        }

        private CreateCaseCommand GetBaseCommand()
        {
            return new CreateCaseCommand
            {
                PatientName = "John",
                Phone = "9123456789",
                DateOfBirth = DateTime.Today.AddYears(-20),
                DiseaseId = 1,
                AddressOfPatient = "A",
                OnsetDate = DateTime.Today.AddDays(-1),
                DateReported = DateTime.Today,
                UserId = "u",
                FacilityId = 1,
                SymptomIds = new List<int> { 1 },
                SampleTypeIds = new List<int> { 1 },
                LabTestIds = new List<int> { 1 },
                Gender = "M",
                HouseNoOrStreet = "H",
                Locality = "L",
                Ward = "1",
                City = "C",
                District = "D",
                State = "S",
                Pincode = "123456"
            };
        }

        [Fact]
        public void Validate_Throws_On_InvalidPhone()
        {
            var c = GetBaseCommand();
            c.Phone = "123";
            var ex = Assert.Throws<Exception>(() => InvokeValidate(c));
            Assert.Contains("valid 10-digit", ex.Message);
        }

        [Fact]
        public void Validate_Throws_On_Dob_Null()
        {
            var c = GetBaseCommand();
            c.DateOfBirth = null;
            var ex = Assert.Throws<Exception>(() => InvokeValidate(c));
            Assert.Contains("Date of birth is required", ex.Message);
        }

        [Fact]
        public void Validate_Throws_On_Dob_Future()
        {
            var c = GetBaseCommand();
            c.DateOfBirth = DateTime.Today.AddDays(1);
            var ex = Assert.Throws<Exception>(() => InvokeValidate(c));
            Assert.Contains("Date of birth cannot be in the future", ex.Message);
        }

        [Fact]
        public void Validate_Throws_On_OnsetAfterReported()
        {
            var c = GetBaseCommand();
            c.OnsetDate = DateTime.Today;
            c.DateReported = DateTime.Today.AddDays(-1);
            var ex = Assert.Throws<Exception>(() => InvokeValidate(c));
            Assert.Contains("Symptom start date cannot be after reported date", ex.Message);
        }

        [Fact]
        public void Validate_Throws_On_Ward_NonNumeric()
        {
            var c = GetBaseCommand();
            c.Ward = "X";
            var ex = Assert.Throws<Exception>(() => InvokeValidate(c));
            Assert.Contains("Ward must be a number", ex.Message);
        }

        [Fact]
        public void Validate_Throws_On_Ward_OutOfRange()
        {
            var c = GetBaseCommand();
            c.Ward = "999";
            var ex = Assert.Throws<Exception>(() => InvokeValidate(c));
            Assert.Contains("Ward must be between 1 and 67", ex.Message);
        }

        [Fact]
        public void Validate_Throws_On_MissingSymptom()
        {
            var c = GetBaseCommand();
            c.SymptomIds = new List<int>();
            var ex = Assert.Throws<Exception>(() => InvokeValidate(c));
            Assert.Contains("select at least one symptom", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void ReplaceWard_Returns_Empty_For_NullOrWhitespaceAddress()
        {
            Assert.Equal(string.Empty, InvokeReplaceWard(null!, "5"));
            Assert.Equal(string.Empty, InvokeReplaceWard("   ", "5"));
        }

        [Fact]
        public void ReplaceWard_Leaves_Address_When_Ward_Null()
        {
            var addr = "Block 1, Some street";
            Assert.Equal(addr, InvokeReplaceWard(addr, null));
        }

        [Fact]
        public void ReplaceWard_Replaces_Existing_Ward()
        {
            var addr = "Block 1, Ward 3, Near X";
            var res = InvokeReplaceWard(addr, "10");
            Assert.Contains("Ward 10", res);
            Assert.DoesNotContain("Ward 3", res);
        }

        [Fact]
        public void ReplaceWard_Appends_Ward_When_Not_Present()
        {
            var addr = "House 5, Someplace";
            var res = InvokeReplaceWard(addr, "7");
            Assert.Contains("Ward 7", res);
        }
    }
}
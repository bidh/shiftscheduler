using System;
using System.Text.Json.Serialization;

namespace Planday.Schedule.Models
{
    public class Shift
    {
        [JsonConstructor]
        public Shift(long id, long? employeeId, DateTime start, DateTime end)
        {
            Id = id;
            EmployeeId = employeeId;
            Start = start;
            End = end;
        }

        public Shift() { } 

        public long Id { get; }
        public long? EmployeeId { get; }
        public DateTime Start { get; }
        public DateTime End { get; }
    }    
}


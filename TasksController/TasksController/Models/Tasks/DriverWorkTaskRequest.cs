namespace TasksController.Models.Tasks;

public record DriverWorkTaskRequest(int DriverId, int TypeId, int FacilityFromId, int FacilityToId, DateTime deadlineDate);